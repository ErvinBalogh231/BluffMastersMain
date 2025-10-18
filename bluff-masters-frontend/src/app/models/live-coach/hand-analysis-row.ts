import { Card } from "../card";

export interface HandAnalysisRow {
  handType: string;
  outs: Card[];
  chancePercentage: number;
}
