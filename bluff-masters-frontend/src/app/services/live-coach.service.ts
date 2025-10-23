import { Injectable } from '@angular/core';
import { Card } from '../models/card';
import { HandAnalysisRow } from '../models/live-coach/hand-analysis-row';
import { Recommendation } from '../models/live-coach/recommendation';
import { CoachResult } from '../models/live-coach/coach-result';
import { Suit, Value, GameStage, Hand } from '../enums';
import { RoomState } from '../models/dto/room-state.dto';
import { DeckManager } from '../utils/deck-manager';
import { HandEvaluator } from '../utils/hand-evaluator';
import { FileReader } from '../utils/file-reader';
import { HandEvaluation } from '../models/live-coach/hand-evaluation';
import { Player } from '../models/player';

@Injectable({
  providedIn: 'root'
})
export class LiveCoachService {

  private deckManager: DeckManager;
  private preFlopData: Map<string, Map<string, number>> | null = null;
  private dataLoadingPromise: Promise<void>;

  constructor() {
    this.deckManager = new DeckManager();
    this.dataLoadingPromise = this.loadData();
  }

  private async loadData(): Promise<void> {
    this.preFlopData = await FileReader.loadPreFlopData();
  }

  private async ensureDataLoaded(): Promise<void> {
    if (!this.preFlopData) {
      await this.dataLoadingPromise;
    }
  }

  /**
   * From the current game state, analyzes the probabilities of the player's possible hands
   * and also tries to estimate the chances of winning, using Monte Carlo simulation
   * based on these provides recommendations about the player's ideal actions.
   * @param playerHand Player's own cards (2 pcs)
   * @param roomState Community cards (0-5 pcs)
   * @returns CoachResult object (view model)
   */
  async analyze(mePlayer: Player, roomState: RoomState): Promise<CoachResult> {

    // Ensure pre-flop data is loaded before analyzing
    await this.ensureDataLoaded();

    // Lehetséges jövőbeli kezek valószínűségeinek számítása
    const handAnalysis = this.getPossibleHandsProbabilities(mePlayer.cards, roomState);

    // Winning chance with Monte Carlo
    const { winningChance, tieChance } = this.estimateWinningChance(mePlayer.cards, roomState);

    // Ajánlás generálása a jelenlegi helyzet alapján
    const recommendation = this.generateRecommendation(handAnalysis, winningChance, tieChance, mePlayer, roomState);

    return { handAnalysis, recommendation, winningChance, tieChance };
  }

  // ====================== HAND PROBABILITY CALCULATION ======================

  private getPossibleHandsProbabilities(mePlayerHand: Card[], roomState: RoomState): HandAnalysisRow[] {
    const handsList: HandAnalysisRow[] = [];
    /**
      * In pre-flop there is too much complexity to calculate deterministic probabilities on the fly,
      * Data is read from pre-calculated CSV file.
      */
    if (roomState.currentGameStage === 'PreFlop') {
      return this.getPreFlopProbabilities(mePlayerHand);
    }

    /**
      * If turn or river we can calculate:
      * First count the possible outs for each hand type in any given combination of turn/river cards,
      * We can also count the total number of combinations, how remaining cards can be selected from the deck
      * From these we can calculate the probabilities: 
      * Probability (%) = (Number of combinations that resulted a given hand / Total number of combinations) * 100
      */
    const communityCards = roomState.cardsOnDeck;
    const allKnownCards = [...mePlayerHand, ...communityCards];
    const remainingDeck = this.deckManager.getComplementCards(allKnownCards);
    const currentBestHand = HandEvaluator.getBestHand(allKnownCards);
    let outs: Map<Hand, { outs: Card[], count: number }> = new Map();

    // Lets put the current best hand (if at least we have a pair) at position first with 100% chance
    if (currentBestHand.rank > 1) {
      handsList.push(...this.getCurrentHandOnly(currentBestHand));
    }

    if (roomState.currentGameStage === 'Flop') {
      // For Flop: 2 cards remaining (Turn + River)
      outs = this.calculateFlopOuts(allKnownCards, remainingDeck, currentBestHand);
      const combinationCount = this.getCombinationCount(remainingDeck.length, 2);
      handsList.push(...this.convertOutsToProbabilities(outs, combinationCount));
      return handsList;

    } else if (roomState.currentGameStage === 'Turn') {
      // For Turn: 1 card remaining (River)
      outs = this.calculateTurnOuts(allKnownCards, remainingDeck, currentBestHand);
      const combinationCount = this.getCombinationCount(remainingDeck.length, 1);
      handsList.push(...this.convertOutsToProbabilities(outs, combinationCount));
      return handsList;

    } else if (roomState.currentGameStage === 'River') {
      // River: no more cards, return current hand
      return this.getCurrentHandOnly(currentBestHand);

    } else {
      return [];
    }
  }

  private getPreFlopProbabilities(mePlayerHand: Card[]): HandAnalysisRow[] {
    // Data is guaranteed to be loaded by ensureDataLoaded() in analyze()
    if (!this.preFlopData) {
      console.error('Pre-flop data still not loaded - this should not happen');
      return [];
    }

    // We determine the string representation of the player's hand (e.g., "AKs", "AKo", "77")
    const handString = this.getHandString(mePlayerHand);

    // We look up the corresponding row in the Map (starting hand equivalence class)
    const handProbabilities = this.preFlopData.get(handString);

    if (!handProbabilities) {
      console.error(`Hand ${handString} not found in pre-flop data`);
      return [];
    }

    // We generate the result from the Map
    const result: HandAnalysisRow[] = [];

    handProbabilities.forEach((probability, handType) => {
      result.push({
        handType: handType,
        outs: [],
        chancePercentage: probability,
      });
    });

    return result.sort((a, b) =>
      b.chancePercentage - a.chancePercentage
    );
  }

  private getHandString(mePlayerHand: Card[]): string {
    if (mePlayerHand.length !== 2) {
      return '';
    }

    const card1 = mePlayerHand[0];
    const card2 = mePlayerHand[1];

    // Comparing the values (higher first)
    const value1Rank = HandEvaluator.getValueIndex(card1.value);
    const value2Rank = HandEvaluator.getValueIndex(card2.value);

    let higherValue: Value;
    let lowerValue: Value;

    if (value1Rank > value2Rank) {
      higherValue = card1.value;
      lowerValue = card2.value;
    } else {
      higherValue = card2.value;
      lowerValue = card1.value;
    }

    // In case of pocket pair (e.g., "AA", "KK")
    if (card1.value === card2.value) {
      return this.getValueSymbol(higherValue) + this.getValueSymbol(lowerValue);
    }

    // Suited or offsuit
    const isSuited = card1.suit === card2.suit;
    const suffix = isSuited ? 's' : 'o';

    return this.getValueSymbol(higherValue) + this.getValueSymbol(lowerValue) + suffix;
  }

  // Returns the symbol corresponding to the Value (e.g., ACE -> "A", TEN -> "T")
  private getValueSymbol(value: Value): string {
    const symbols: Record<Value, string> = {
      'TWO': '2',
      'THREE': '3',
      'FOUR': '4',
      'FIVE': '5',
      'SIX': '6',
      'SEVEN': '7',
      'EIGHT': '8',
      'NINE': '9',
      'TEN': 'T',
      'JACK': 'J',
      'QUEEN': 'Q',
      'KING': 'K',
      'ACE': 'A'
    };
    return symbols[value];
  }
  
  // Calculates outs for Flop stage (2 cards remaining: Turn + River)
  private calculateFlopOuts(
    allKnownCards: Card[], 
    remainingDeck: Card[],
    currentBestHand: any
  ): Map<Hand, { outs: Card[], count: number } > {
    const outsData = new Map<Hand, { outs: Card[], count: number }>();

    // Try all combinations of 2 cards (Turn + River)
    for (let i = 0; i < remainingDeck.length; i++) {
      for (let j = i + 1; j < remainingDeck.length; j++) {
        const turnCard = remainingDeck[i];
        const riverCard = remainingDeck[j];
        
        // Create hypothetical final hand
        const hypotheticalSeven = [...allKnownCards, turnCard, riverCard];
        const bestHipotethicalHand = HandEvaluator.getBestHand(hypotheticalSeven);

        if (bestHipotethicalHand.rank > currentBestHand.rank) {
          const handType = bestHipotethicalHand.handType;
          const existing = outsData.get(handType);
          
          if (existing) {
            // Increment count
            existing.count++;
            // Add outs if not already present
            existing.outs.push(turnCard, riverCard);
          } else {
            // Initialize new entry
            outsData.set(handType, {
              outs: [turnCard, riverCard],
              count: 1
            });
          }
        }
      }
    }

    this.removeDuplicateOuts(outsData);

    return outsData;
  }

  //Calculates outs for Turn stage (1 card remaining: River)
  private calculateTurnOuts(
    allKnownCards: Card[], 
    remainingDeck: Card[],
    currentBestHand: any
  ): Map<Hand, { outs: Card[], count: number }> {
    const outsData = new Map<Hand, { outs: Card[], count: number }>();

    // Try each remaining card as the River
    for (const riverCard of remainingDeck) {
      // Create hypothetical final hand
      const hypotheticalSeven = [...allKnownCards, riverCard];
      const bestHipotethicalHand = HandEvaluator.getBestHand(hypotheticalSeven);
      
      // Check if this improves the hand
      if (bestHipotethicalHand.rank > currentBestHand.rank) {
        const handType = bestHipotethicalHand.handType;
        const existing = outsData.get(handType);
        
        if (existing) {
          // Increment count
          existing.count++;
          // Add outs
          existing.outs.push(riverCard);
        } else {
          // Initialize new entry
          outsData.set(handType, {
            outs: [riverCard],
            count: 1
          });
        }
      }
    }

    this.removeDuplicateOuts(outsData);

    return outsData;
  }

  // Removes duplicate cards from the outs Map
  private removeDuplicateOuts(outs: Map<Hand, { outs: Card[], count: number }>): void {
    outs.forEach((data, handType) => {
      const uniqueCards = data.outs.filter((card, index, self) =>
        index === self.findIndex(c =>
          c.suit === card.suit && c.value === card.value
        )
      );
      outs.set(handType, { outs: uniqueCards, count: uniqueCards.length });
    });
  }

  // Returns only the current hand (for River stage)
  private getCurrentHandOnly(currentBestHand: HandEvaluation): HandAnalysisRow[] {
    return [{
      handType: currentBestHand.handType,
      outs: currentBestHand.cards,
      chancePercentage: 100
    }];
  }

  // Converts outs to probability percentages
  // This function generates the view model for hand analysis row component
  private convertOutsToProbabilities(
    outs: Map<Hand, { outs: Card[], count: number }>, 
    combinationCount: number,
  ): HandAnalysisRow[] {
    const result: HandAnalysisRow[] = [];

    outs.forEach((outsData, handType) => {
      if (outsData.count > 0) {
        const probability = (outsData.count / combinationCount) * 100;

        result.push({
          handType: handType,
          outs: outsData.outs,
          chancePercentage: probability
        });
      }
    });

    // Sort by probability in descending order
    return result.sort((a, b) => b.chancePercentage - a.chancePercentage);
  }

  // Calculates the number of combinations C(n, k) = n! / (k! * (n-k)!)
  private getCombinationCount(n: number, k: number): number {
    if (k > n) return 0;
    if (k === 0 || k === n) return 1;
    
    // Optimize by using the smaller of k and (n-k)
    k = Math.min(k, n - k);
    
    let result = 1;
    for (let i = 0; i < k; i++) {
      result *= (n - i);
      result /= (i + 1);
    }
    
    return Math.round(result);
  }

  // ====================== WINNING CHANCE ESTIMATION ======================

  private estimateWinningChance(mePlayerHand: Card[], roomState: RoomState): { winningChance: number, tieChance: number } {
    const simulations = 1000; // Number of Monte Carlo simulations
    const activePlayers = roomState.playersInRoom.filter((player: Player) => player.isPlaying).length;
    
    if (activePlayers <= 1) {
      return { winningChance: 100, tieChance: 0 }; // If only you are playing, you win
    }

    // Prepare simulation parameters
    const communityCards = roomState.cardsOnDeck;
    const missingCommunityCardsCount = 5 - communityCards.length;
    
    let wins = 0;
    let ties = 0;

    for (let sim = 0; sim < simulations; sim++) {
      
      // Initialize deck for this simulation
      this.deckManager.resetDeck();
      this.deckManager.shuffleDeck();
      this.deckManager.removeCards([...mePlayerHand, ...communityCards]);

      // Deal missing community cards
      const simulatedCommunityCards = [...communityCards, ...this.deckManager.drawCards(missingCommunityCardsCount)];
      
      // Get my best hand
      const myFullHand = [...mePlayerHand, ...simulatedCommunityCards];
      const myBestHand = HandEvaluator.getBestHand(myFullHand);
      
      // Deal cards to opponents and evaluate their hands
      let bestOpponentRank = 0;
      let bestOpponentHand: HandEvaluation | null = null;
      
      for (let opponent = 1; opponent < activePlayers; opponent++) {
        const opponentCards = this.deckManager.drawCards(2);
        
        const opponentFullHand = [...opponentCards, ...simulatedCommunityCards];
        const opponentBestHand = HandEvaluator.getBestHand(opponentFullHand);
        
        if (!bestOpponentHand || opponentBestHand.rank > bestOpponentHand.rank) {
          bestOpponentHand = opponentBestHand;
          bestOpponentRank = opponentBestHand.rank;
        } else if (opponentBestHand.rank === bestOpponentHand.rank) {
          // Same rank, compare detailed
          const comparison = HandEvaluator.compareHands(opponentBestHand, bestOpponentHand);
          if (comparison > 0) {
            bestOpponentHand = opponentBestHand;
            bestOpponentRank = opponentBestHand.rank;
          }
        }
      }
      
      // Compare results using detailed comparison
      if (!bestOpponentHand) {
        wins++;
      } else {
        const comparison = HandEvaluator.compareHands(myBestHand, bestOpponentHand);
        if (comparison > 0) {
          wins++;
        } else if (comparison === 0) {
          ties++;
        }
      }
    }
    console.log('Wins: ' + wins + ' Ties: ' + ties);
    
    // Calculate win and tie percentages separately
    const winningChance = (wins / simulations) * 100;
    const tieChance = (ties / simulations) * 100;
    
    return { winningChance, tieChance };
  }

  // ====================== GENERATE RECOMMENDATION ======================

  /**
    * The recommendation takes into consideration the current pot:
    * - We calculate pot odds:  Risk(bet) / Risk(bet) + Reward(pot + bet)
    * -	If the calculated equity is greater than the required winning percentage, the player should call the bet, if the difference is great we can bet furthermore
    * -	If the calculated equity is less than the required winning percentage, the player should fold
    * 
    * If there is no pot to win:
    * - We can suggest to check or make a small bet to build the pot with strong hands
    * - If we are at the end of the stage and have a weak hand, we can suggest to bluff to try to steal the pot
    */
  private generateRecommendation(
    handAnalysis: HandAnalysisRow[], 
    winningChance: number,
    tieChance: number,
    mePlayer: Player,
    roomState: RoomState
  ): Recommendation {

    const playersPlaying = roomState.playersInRoom.filter((player: Player) => player.isPlaying);
    const mePlayerData = playersPlaying.find((p: Player) => p.username === mePlayer.username);
    const handRank = handAnalysis.length > 0 ? HandEvaluator.getHandRank(handAnalysis[0].handType) : 1;
    const correctedWinningChance = winningChance + (tieChance / playersPlaying.length);

    // If there is a current bet, we need to consider pot odds and equity
    if (
      roomState.currentBet > 0 
      && (mePlayerData?.currentBet ?? 0 < roomState.currentBet)
      && roomState.pot > 0
    ) {
      const equity = roomState.currentBet / (roomState.pot + roomState.currentBet);

      if (correctedWinningChance > equity + 5) {
        const winChanceBet = (correctedWinningChance*roomState.pot) / (1 - correctedWinningChance/100);
        const additionalBet = winChanceBet - roomState.currentBet;
        return {
          action: 'Raise',
          reason: `Very good risk/reward ratio! Win chance: ${correctedWinningChance.toFixed(0)}% exceeds calculated equity: ${equity * 100}%.
          You should raise by ${additionalBet.toFixed(0)}.`
        };
      } else if (correctedWinningChance > equity - 5 && correctedWinningChance < equity + 5) {
        return {
          action: 'Call',
          reason: `Close to equity! Win chance: ${correctedWinningChance.toFixed(0)}% is close to calculated equity: ${equity * 100}%.
          You should call the bet.`
        };
      } else {
        return {
          action: 'Fold',
          reason: `Bad odds! Win chance: ${correctedWinningChance.toFixed(0)}% is lower than calculated equity: ${equity * 100}%.`
        };
      }
    // No pot to win 
    } else if (roomState.pot === 0) {
      if (handRank >= 5) {
        return {
          action: 'Bet',
          reason: `Strong hand! Win chance: ${correctedWinningChance.toFixed(0)}%. Build the pot.`
        };
      } else if (handRank >= 3) {
        return {
          action: 'Check',
          reason: `Decent hand. Win chance: ${correctedWinningChance.toFixed(0)}%. See the next card.`
        };
      } else {
        return {
          action: 'Fold',
          reason: `Weak hand. Win chance: ${correctedWinningChance.toFixed(0)}%. Save your chips.`
        };
      }
    }
    
    return {
      action: 'Fold',
      reason: `Weak position. Win chance: ${correctedWinningChance.toFixed(0)}%. Save your chips.`
    };
  }
}

