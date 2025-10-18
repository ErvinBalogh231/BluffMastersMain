import { ActionType } from "../../enums";

export interface Recommendation {
  action: ActionType;
  reason: string;
  recommendedBetSize?: number;
}
