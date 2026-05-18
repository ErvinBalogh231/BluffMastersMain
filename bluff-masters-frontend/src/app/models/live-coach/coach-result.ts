import { HandAnalysisRow } from "./hand-analysis-row";
import { Recommendation } from "./recommendation";

export interface CoachResult {
  handAnalysis: HandAnalysisRow[];
  recommendation: Recommendation;
  winningChance: number;
  tieChance: number;
}
