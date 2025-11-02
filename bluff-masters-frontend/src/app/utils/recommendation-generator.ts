import { HandAnalysisRow } from '../models/live-coach/hand-analysis-row';
import { Recommendation } from '../models/live-coach/recommendation';
import { Player } from '../models/player';
import { RoomState } from '../models/dto/room-state.dto';
import { HandEvaluator } from './hand-evaluator';
import { Hand } from '../enums';

/**
 * Utility class for generating poker game recommendations based on hand analysis,
 * winning chances, and current game state.
 */
export class RecommendationGenerator {

    private static readonly HAND_RARITY: { [key: string]: number } = {
        'HighCard': 1,
        'OnePair': 1.28,
        'TwoPair': 3.26,
        'ThreeOfAKind': 19.7,
        'Straight': 20.65,
        'Flush': 32.05,
        'FullHouse': 37.52,
        'FourOfAKind': 594,
        'StraightFlush': 3589.57,
        'RoyalFlush': 30939
    };

    /**
     * Generates a recommendation for the player based on the current game state.
     * 
     * The recommendation takes into consideration:
     * - Pot odds: Risk(bet) / Risk(bet) + Reward(pot + bet)
     * - If the calculated equity is greater than the required winning percentage, 
     *   the player should call the bet, if the difference is great we can raise furthermore
     * - If the calculated equity is less than the required winning percentage, the player should fold
     * 
     * If there is no bet to call:
     * - We suggest to check or make a small bet to build the pot with strong hands
     * - If we are at the end of the stage and have a weak hand, we can suggest to bluff
     * 
     * @param handAnalysis Array of possible hands with their probabilities
     * @param winningChance Estimated winning chance percentage
     * @param tieChance Estimated tie chance percentage
     * @param mePlayer The player for whom we generate the recommendation
     * @param roomState Current room state with all game information
     * @returns Recommendation object with action and reason
     */
    static generateRecommendation(
        handAnalysis: HandAnalysisRow[],
        winningChance: number,
        tieChance: number,
        mePlayer: Player,
        roomState: RoomState
    ): Recommendation {

        const playersPlaying = roomState.playersInRoom.filter((player: Player) => player.isPlaying);
        const mePlayerData = playersPlaying.find((p: Player) => p.username === mePlayer.username);
        const currentHandRank = (handAnalysis.find((h) => h.chancePercentage === 100)?.handType ?? 'HighCard') as Hand;
        const correctedWinningChance = (winningChance + (tieChance / playersPlaying.length)) / 100;

        // Risk is the amount we need to call if we want to stay in game
        const risk = roomState.currentBet - (mePlayerData?.totalBet ?? 0);
        // Possible winning is the pot plus other player bets what exceeds our risk
        const reward = roomState.pot + playersPlaying
            .reduce((sum, p) => sum + Math.max(0, p.totalBet), 0);

        // No recommendation, if the player already completed his action
        if (mePlayerData?.isActionCompleted) {
            return {
                action: 'None',
                reason: 'You have completed your action.'
            };
        }
        // If there is a current bet what we havent called yet, we need to consider pot odds and equity
        else if (reward > 0 && risk !== 0) {
            return this.generateCallOrFoldRecommendation(
                correctedWinningChance,
                risk,
                reward
            );
        }
        // If there is no bet to call, make recommendation (check or bet) based on hand strength, winning chance and pot size
        else {
            return this.generateCheckOrBetRecommendation(
                correctedWinningChance,
                currentHandRank,
                handAnalysis,
                mePlayer,
                roomState
            );
        }
    }

    /**
     * Generates recommendation when there is a bet to call (Call/Raise/Fold decision)
     */
    private static generateCallOrFoldRecommendation(
        correctedWinningChance: number,
        risk: number,
        reward: number
    ): Recommendation {
        const equity = risk / (risk + reward);

        console.log(`Bet difference: ${risk}, Reward: ${reward}, Equity: ${equity}, Corrected winning chance: ${correctedWinningChance}`);

        // Good odds - consider raising
        if (correctedWinningChance > equity + 0.05) {
            const winChanceBet = (correctedWinningChance * reward) / (1 - correctedWinningChance);
            const additionalBet = winChanceBet - risk;

            return {
                action: 'Raise',
                reason: `Good risk/reward ratio! Corrected win chance: ${(correctedWinningChance * 100).toFixed(1)}% exceeds calculated equity: ${(equity * 100).toFixed(1)}%.
        You can still raise by ${additionalBet.toFixed(0)} above call amount (${risk.toFixed(0)}) and stay within equity.`
            };
        }
        // Close to equity - call
        else if (correctedWinningChance > equity - 0.05 && correctedWinningChance < equity + 0.05) {
            return {
                action: 'Call',
                reason: `Close to equity! Corrected win chance: ${(correctedWinningChance * 100).toFixed(1)}% is close to calculated equity: ${(equity * 100).toFixed(1)}%.
        You should call.`
            };
        }
        // Bad odds - fold
        else {
            return {
                action: 'Fold',
                reason: `Bad risk/reward ratio! Corrected win chance: ${(correctedWinningChance * 100).toFixed(1)}% is lower than calculated equity: ${(equity * 100).toFixed(1)}%.`
            };
        }
    }

    /**
     * Generates recommendation when there is no bet to call (Check/Bet decision)
     */
    private static generateCheckOrBetRecommendation(
        correctedWinningChance: number,
        handRank: Hand,
        handAnalysis: HandAnalysisRow[],
        mePlayer: Player,
        roomState: RoomState
    ): Recommendation {

        const handStrengthScore = this.calculateHandStrengthScore(
            correctedWinningChance,
            handRank,
            handAnalysis,
            roomState
        );

        // Strong hand (high winning chance) - bet to build the pot
        if (handStrengthScore > 60) {
            const suggestedBet = Math.min(roomState.pot * 0.5, mePlayer.chips * 0.3);
            return {
                action: 'Bet',
                reason: `Strong hand (${handAnalysis[0].handType}) with ${(correctedWinningChance * 100).toFixed(1)}% win chance. 
        Bet around ${suggestedBet.toFixed(0)} to build the pot.`
            };
        }
        // Medium-strong hand - small bet or check depending on position and pot
        else if (handStrengthScore > 40) {
            if (roomState.pot < roomState.bigBlindBet * 3) {
                // Small pot - check to see more cards cheaply
                return {
                    action: 'Check',
                    reason: `Decent hand (${handAnalysis[0].handType}) with ${(correctedWinningChance * 100).toFixed(1)}% win chance. 
          Small pot - check to see more cards cheaply.`
                };
            } else {
                // Bigger pot - make a small value bet
                const suggestedBet = Math.min(roomState.pot * 0.3, mePlayer.chips * 0.2);
                return {
                    action: 'Bet',
                    reason: `Good hand (${handAnalysis[0].handType}) with ${(correctedWinningChance * 100).toFixed(1)}% win chance. 
          Make a value bet around ${suggestedBet.toFixed(0)}.`
                };
            }
        }
        // Weak hand but late stage - potential bluff
        else if (roomState.currentGameStage === 'River' && correctedWinningChance < 0.3 && roomState.pot > roomState.bigBlindBet * 2) {
            const bluffBet = Math.min(roomState.pot * 0.6, mePlayer.chips * 0.4);
            return {
                action: 'Bet',
                reason: `Weak hand but last chance! Win chance only ${(correctedWinningChance * 100).toFixed(1)}%. 
        Consider a bluff bet around ${bluffBet.toFixed(0)} to try to steal the pot.`
            };
        }
        // Weak hand - check
        else {
            return {
                action: 'Check',
                reason: `Weak hand with ${(correctedWinningChance * 100).toFixed(1)}% win chance. 
        Check to see more cards for free.`
            };
        }
    }

    /**
     * Calculates a comprehensive hand strength score (0-100)
     * Takes into account:
     * - Win chance (main factor)
     * - Hand quality (current best hand rank)
     * - Improvement potential (from the hand analysis data)
     */
    private static calculateHandStrengthScore(
        correctedWinningChance: number,
        handRank: Hand,
        handAnalysis: HandAnalysisRow[],
        roomState: RoomState
    ): number {

        // 1. Base score from win chance (0-50 points)
        const winChanceScore = correctedWinningChance * 50;

        // 2. Hand quality bonus (0-30 points)
        const handQualityScore = this.getHandQualityScore(handRank);

        // 3. Improvement potential (0-20 points) - only if not River
        const improvementScore = roomState.currentGameStage !== 'River'
            ? this.getImprovementPotential(handAnalysis)
            : 0;

        console.log(`Hand strength components - 
            Win chance score: ${winChanceScore.toFixed(0)}, 
            Hand quality score: ${handQualityScore.toFixed(0)}, 
            Improvement score: ${improvementScore.toFixed(0)}`);

        return winChanceScore + handQualityScore + improvementScore;
    }

    /**
     * Returns quality score based on hand rank (0-30)
     */
    private static getHandQualityScore(handRank: Hand): number {

        if (handRank === 'HighCard') {
            return 0;
        }
        // Hand quality score mapping is based on rarity
        const rarity = this.HAND_RARITY[handRank] || 1;

        // Normalize using logarithmic scale (because values vary greatly)
        const minLog = Math.log(this.HAND_RARITY['HighCard']);  // Lowest rarity (High Card)
        const maxLog = Math.log(this.HAND_RARITY['RoyalFlush']);  // Highest rarity (Royal Flush)
        const currentLog = Math.log(rarity);

        // Scale to 0-30 range
        const normalizedScore = ((currentLog - minLog) / (maxLog - minLog)) * 30;
        
        return normalizedScore;
    }

    /**
     * Calculates improvement potential based on drawing possibilities (0-20)
     * Uses the handAnalysis data to see what better hands are possible.
     * Royal Flush improvement = 20 points (maximum)
     */
    private static getImprovementPotential(handAnalysis: HandAnalysisRow[]): number {
        // Calculate weighted improvement score from handAnalysis
        let improvementScore = 0;
        
        const minLog = Math.log(this.HAND_RARITY['HighCard']) * 1000;
        const maxLog = Math.log(this.HAND_RARITY['RoyalFlush']) * 1000;

        for (const analysis of handAnalysis) {
            // Only consider potential hands here (chance < 100%), which have a reasonable minimal chance (chance >= 0.1%)
            if (analysis.chancePercentage !== 100 && analysis.chancePercentage >= 0.1) {
                // Weight by probability (convert percentage to 0-1 range)
                const probability = analysis.chancePercentage * 10;
                const weightedHandRarity = this.HAND_RARITY[analysis.handType] * probability;
                const weightedImprovementLog = Math.log(weightedHandRarity);

                console.log(`Improvement potential - Hand: ${analysis.handType}, 
                    Chance: ${analysis.chancePercentage}%, 
                    Weighted Rarity: ${weightedHandRarity.toFixed(2)}, 
                    Log: ${weightedImprovementLog.toFixed(2)}`);

                // Normalize to 0-20 range (Royal Flush = 20 points)
                const improvementQuality = ((weightedImprovementLog - minLog) / (maxLog - minLog)) * 20;

                improvementScore += improvementQuality * probability;
            }
        }

        return improvementScore;
    }
}
