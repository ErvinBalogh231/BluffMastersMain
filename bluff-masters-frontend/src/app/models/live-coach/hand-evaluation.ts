import { Hand } from "../../enums";
import { Card } from "../card";

export interface HandEvaluation {
  handType: Hand;
  rank: number;
  cards: Card[];
  detailedRank: number[]; // For tiebreaker comparison
}
