import { Suit, Value } from "../enums";
import { Card } from "../models/card";
import { HandEvaluation } from "../models/live-coach/hand-evaluation";

/**
 * HandEvaluator is used to evaluate hands from a given set of cards.
 * It is similar to the one that is implemented at the server side.
 * Used for probability calculations in LiveCoachService.
 * All methods are static - no need to instantiate.
 */
export class HandEvaluator {

    private static readonly VALUE_ORDER: Value[] = [
        'TWO', 'THREE', 'FOUR', 'FIVE', 'SIX', 'SEVEN', 'EIGHT',
        'NINE', 'TEN', 'JACK', 'QUEEN', 'KING', 'ACE'
    ];

    private static readonly SUITS: Suit[] = ['CLUBS', 'DIAMONDS', 'HEARTS', 'SPADES'];

    private static readonly HAND_RANKS: { [key: string]: number } = {
        'HighCard': 1,
        'OnePair': 2,
        'TwoPair': 3,
        'ThreeOfAKind': 4,
        'Straight': 5,
        'Flush': 6,
        'FullHouse': 7,
        'FourOfAKind': 8,
        'StraightFlush': 9,
        'RoyalFlush': 10
    };

    private constructor() { }

    public static getBestHand(cards: Card[]): HandEvaluation {
        if (cards.length < 5) {
            return { handType: 'HighCard', rank: 0, cards: cards, detailedRank: [0] };
        }

        // There can be 6 or 7 card from which we want to find value hands
        const combinations = HandEvaluator.getCombinations(cards, 5);
        let bestHand: HandEvaluation = { handType: 'HighCard', rank: 0, cards: [], detailedRank: [0] };
        for (const combo of combinations) {
            const evaluation = HandEvaluator.evaluateHand(combo);
            if (evaluation.rank > bestHand.rank) {
                bestHand = evaluation;
            } else if (evaluation.rank === bestHand.rank) {
                // If same rank, compare detailed ranks
                if (HandEvaluator.compareDetailedRanks(evaluation.detailedRank, bestHand.detailedRank) > 0) {
                    bestHand = evaluation;
                }
            }
        }

        return bestHand;
    }

    // Get the best hand from the given 5 cards
    private static evaluateHand(cards: Card[]): HandEvaluation {
        const sortedCards = HandEvaluator.sortCardsByValue(cards);

        if (HandEvaluator.isRoyalFlush(sortedCards)) {
            return { handType: 'RoyalFlush', rank: 10, cards: sortedCards, detailedRank: [14] }; // Ace high
        }
        if (HandEvaluator.isStraightFlush(sortedCards)) {
            return { handType: 'StraightFlush', rank: 9, cards: sortedCards, detailedRank: HandEvaluator.getStraightHighCard(sortedCards) };
        }
        if (HandEvaluator.isFourOfAKind(sortedCards)) {
            return { handType: 'FourOfAKind', rank: 8, cards: sortedCards, detailedRank: HandEvaluator.getFourOfAKindRank(sortedCards) };
        }
        if (HandEvaluator.isFullHouse(sortedCards)) {
            return { handType: 'FullHouse', rank: 7, cards: sortedCards, detailedRank: HandEvaluator.getFullHouseRank(sortedCards) };
        }
        if (HandEvaluator.isFlush(sortedCards)) {
            return { handType: 'Flush', rank: 6, cards: sortedCards, detailedRank: HandEvaluator.getHighCardRanks(sortedCards) };
        }
        if (HandEvaluator.isStraight(sortedCards)) {
            return { handType: 'Straight', rank: 5, cards: sortedCards, detailedRank: HandEvaluator.getStraightHighCard(sortedCards) };
        }
        if (HandEvaluator.isThreeOfAKind(sortedCards)) {
            return { handType: 'ThreeOfAKind', rank: 4, cards: sortedCards, detailedRank: HandEvaluator.getThreeOfAKindRank(sortedCards) };
        }
        if (HandEvaluator.isTwoPair(sortedCards)) {
            return { handType: 'TwoPair', rank: 3, cards: sortedCards, detailedRank: HandEvaluator.getTwoPairRank(sortedCards) };
        }
        if (HandEvaluator.isOnePair(sortedCards)) {
            return { handType: 'OnePair', rank: 2, cards: sortedCards, detailedRank: HandEvaluator.getOnePairRank(sortedCards) };
        }

        return { handType: 'HighCard', rank: 1, cards: sortedCards, detailedRank: HandEvaluator.getHighCardRanks(sortedCards) };
    }

    private static isRoyalFlush(cards: Card[]): boolean {
        if (!HandEvaluator.isFlush(cards) || !HandEvaluator.isStraight(cards)) return false;
        const values = cards.map(c => c.value);
        return values.includes('ACE') && values.includes('KING');
    }

    private static isStraightFlush(cards: Card[]): boolean {
        return HandEvaluator.isFlush(cards) && HandEvaluator.isStraight(cards);
    }

    private static isFourOfAKind(cards: Card[]): boolean {
        const valueCounts = HandEvaluator.getValueCounts(cards);
        return Object.values(valueCounts).includes(4);
    }

    private static isFullHouse(cards: Card[]): boolean {
        const valueCounts = HandEvaluator.getValueCounts(cards);
        const counts = Object.values(valueCounts).sort((a, b) => b - a);
        return counts[0] === 3 && counts[1] === 2;
    }

    private static isFlush(cards: Card[]): boolean {
        const suit = cards[0].suit;
        return cards.every(card => card.suit === suit);
    }

    private static isStraight(cards: Card[]): boolean {
        const values = cards.map(c => HandEvaluator.getValueIndex(c.value)).sort((a, b) => a - b);

        // Normal straight check
        for (let i = 0; i < values.length - 1; i++) {
            if (values[i + 1] !== values[i] + 1) {
                // Special case: A-2-3-4-5 (wheel)
                if (!(values[0] === 0 && values[1] === 1 && values[2] === 2 &&
                    values[3] === 3 && values[4] === 12)) {
                    return false;
                }
            }
        }
        return true;
    }

    private static isThreeOfAKind(cards: Card[]): boolean {
        const valueCounts = HandEvaluator.getValueCounts(cards);
        return Object.values(valueCounts).includes(3);
    }

    private static isTwoPair(cards: Card[]): boolean {
        const valueCounts = HandEvaluator.getValueCounts(cards);
        const pairs = Object.values(valueCounts).filter(count => count === 2);
        return pairs.length === 2;
    }

    private static isOnePair(cards: Card[]): boolean {
        const valueCounts = HandEvaluator.getValueCounts(cards);
        return Object.values(valueCounts).includes(2);
    }

    // ========== Utility methods ==========

    private static getValueCounts(cards: Card[]): { [key: string]: number } {
        const counts: { [key: string]: number } = {};
        for (const card of cards) {
            counts[card.value] = (counts[card.value] || 0) + 1;
        }
        return counts;
    }

    public static getValueIndex(value: Value): number {
        return HandEvaluator.VALUE_ORDER.indexOf(value);
    }

    private static sortCardsByValue(cards: Card[]): Card[] {
        return [...cards].sort((a, b) =>
            HandEvaluator.getValueIndex(b.value) - HandEvaluator.getValueIndex(a.value)
        );
    }

    private static getCombinations(arr: Card[], size: number): Card[][] {
        if (size > arr.length) return [];
        if (size === arr.length) return [arr];
        if (size === 1) return arr.map(card => [card]);

        const combos: Card[][] = [];
        for (let i = 0; i < arr.length - size + 1; i++) {
            const head = arr[i];
            const tailCombos = HandEvaluator.getCombinations(arr.slice(i + 1), size - 1);
            for (const tail of tailCombos) {
                combos.push([head, ...tail]);
            }
        }
        return combos;
    }

    public static getHandRank(handType: string): number {
        return HandEvaluator.HAND_RANKS[handType] || 0;
    }

    // ==================== Tie breaker comparisons ====================

    /**
     * Compares two hands with the same rank to determine the winner.
     * Returns: positive if hand1 > hand2, negative if hand1 < hand2, 0 if tie
     */
    public static compareHands(hand1: HandEvaluation, hand2: HandEvaluation): number {
        if (hand1.rank !== hand2.rank) {
            return hand1.rank - hand2.rank;
        }
        return HandEvaluator.compareDetailedRanks(hand1.detailedRank, hand2.detailedRank);
    }

    // Returns: positive if rank1 > rank2, negative if rank1 < rank2, 0 if tie
    private static compareDetailedRanks(rank1: number[], rank2: number[]): number {
        for (let i = 0; i < Math.max(rank1.length, rank2.length); i++) {
            const val1 = rank1[i] || 0;
            const val2 = rank2[i] || 0;
            if (val1 !== val2) {
                return val1 - val2;
            }
        }
        return 0; // Perfect tie
    }

    // Get the high card value for straights (handles wheel: A-2-3-4-5)
    private static getStraightHighCard(cards: Card[]): number[] {
        const values = cards.map(c => HandEvaluator.getValueIndex(c.value)).sort((a, b) => b - a);
        // Check for wheel (A-2-3-4-5)
        if (values[0] === 12 && values[4] === 0) { // ACE and TWO
            return [3]; // 5-high straight (FIVE has index 3)
        }
        return [values[0]]; // Highest card
    }

    // Four of a kind: [quad value, kicker]
    private static getFourOfAKindRank(cards: Card[]): number[] {
        const valueCounts = HandEvaluator.getValueCounts(cards);
        let quadValue = 0;
        let kicker = 0;

        for (const [value, count] of Object.entries(valueCounts)) {
            if (count === 4) {
                quadValue = HandEvaluator.getValueIndex(value as Value);
            } else {
                kicker = HandEvaluator.getValueIndex(value as Value);
            }
        }

        return [quadValue, kicker];
    }

    // Full house: [three value, pair value]
    private static getFullHouseRank(cards: Card[]): number[] {
        const valueCounts = HandEvaluator.getValueCounts(cards);
        let threeValue = 0;
        let pairValue = 0;

        for (const [value, count] of Object.entries(valueCounts)) {
            if (count === 3) {
                threeValue = HandEvaluator.getValueIndex(value as Value);
            } else if (count === 2) {
                pairValue = HandEvaluator.getValueIndex(value as Value);
            }
        }

        return [threeValue, pairValue];
    }

    // Three of a kind: [three value, kicker1, kicker2]
    private static getThreeOfAKindRank(cards: Card[]): number[] {
        const valueCounts = HandEvaluator.getValueCounts(cards);
        let threeValue = 0;
        const kickers: number[] = [];

        for (const [value, count] of Object.entries(valueCounts)) {
            if (count === 3) {
                threeValue = HandEvaluator.getValueIndex(value as Value);
            } else {
                kickers.push(HandEvaluator.getValueIndex(value as Value));
            }
        }

        kickers.sort((a, b) => b - a); // Sort kickers descending
        return [threeValue, ...kickers];
    }

    // Two pair: [higher pair, lower pair, kicker]
    private static getTwoPairRank(cards: Card[]): number[] {
        const valueCounts = HandEvaluator.getValueCounts(cards);
        const pairs: number[] = [];
        let kicker = 0;

        for (const [value, count] of Object.entries(valueCounts)) {
            if (count === 2) {
                pairs.push(HandEvaluator.getValueIndex(value as Value));
            } else {
                kicker = HandEvaluator.getValueIndex(value as Value);
            }
        }

        pairs.sort((a, b) => b - a); // Sort pairs descending
        return [...pairs, kicker];
    }

    // One pair: [pair value, kicker1, kicker2, kicker3]
    private static getOnePairRank(cards: Card[]): number[] {
        const valueCounts = HandEvaluator.getValueCounts(cards);
        let pairValue = 0;
        const kickers: number[] = [];

        for (const [value, count] of Object.entries(valueCounts)) {
            if (count === 2) {
                pairValue = HandEvaluator.getValueIndex(value as Value);
            } else {
                kickers.push(HandEvaluator.getValueIndex(value as Value));
            }
        }

        kickers.sort((a, b) => b - a); // Sort kickers descending
        return [pairValue, ...kickers];
    }

    // High card / Flush: [card1, card2, card3, card4, card5] (all 5 cards in descending order)
    private static getHighCardRanks(cards: Card[]): number[] {
        return cards.map(c => HandEvaluator.getValueIndex(c.value));
    }
}