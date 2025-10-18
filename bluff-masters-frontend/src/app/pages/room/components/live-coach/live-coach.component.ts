import { Component, Input, Output, EventEmitter, OnChanges, SimpleChanges } from '@angular/core';
import { HandRowComponent } from './components/hand-row/hand-row.component';
import { Card } from '../../../../models/card';
import { HandAnalysisRow } from '../../../../models/live-coach/hand-analysis-row';
import { Recommendation } from '../../../../models/live-coach/recommendation';
import { LiveCoachService } from '../../../../services/live-coach.service';
import { RoomState } from '../../../../models/dto/game-state.dto';
import { StylingUtils } from '../../../../utils/color-utils';

@Component({
  selector: 'app-live-coach',
  imports: [HandRowComponent],
  templateUrl: './live-coach.component.html',
  styleUrl: './live-coach.component.scss'
})
export class LiveCoachComponent implements OnChanges {
  @Input() currentHand: Card[] = [];
  @Input() communityCards: Card[] = [];
  @Input() roomState: RoomState | null = null;
  @Output() close = new EventEmitter<void>();

  possibleHands: HandAnalysisRow[] = [];
  recommendation: Recommendation | null = null;
  winningChance: number = 0;
  tieChance: number = 0;

  constructor(private liveCoachService: LiveCoachService) { }

  ngOnChanges(changes: SimpleChanges): void {
    // Ha változtak a kártyák vagy a roomState, újra elemezzük a helyzetet
    if (changes['currentHand'] || changes['communityCards'] || changes['roomState']) {
      this.analyzeHand();
    }
  }

  async analyzeHand(): Promise<void> {
    if (this.currentHand.length === 0 || !this.roomState) {
      this.possibleHands = [];
      this.recommendation = null;
      this.winningChance = 0;
      this.tieChance = 0;
      return;
    }

    // Elemezzük a jelenlegi helyzetet
    const result = await this.liveCoachService.analyze(
      this.currentHand,
      this.roomState
    );

    this.possibleHands = result.handAnalysis;
    this.recommendation = result.recommendation;
    this.winningChance = result.winningChance;
    this.tieChance = result.tieChance;
  }

  getWinChanceGradient(): string {
    return StylingUtils.getPercentageGradient(this.winningChance);
  }

  getWinChanceColor(): string {
    return StylingUtils.getPercentageColor(this.winningChance);
  }

  closeCoach() {
    this.close.emit();
  }
}
