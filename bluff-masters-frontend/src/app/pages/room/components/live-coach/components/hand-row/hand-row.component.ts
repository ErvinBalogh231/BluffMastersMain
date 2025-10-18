import { Component, Input } from '@angular/core';
import { CardComponent } from '../../../card/card.component';
import { Card } from '../../../../../../models/card';
import { Hand } from '../../../../../../enums';
import { StylingUtils } from '../../../../../../utils/color-utils';

@Component({
  selector: 'app-hand-row',
  imports: [CardComponent],
  templateUrl: './hand-row.component.html',
  styleUrl: './hand-row.component.scss'
})
export class HandRowComponent {
  @Input() outs: Card[] = [];
  @Input() handType: string = '';
  @Input() chancePercentage: number = 0;

  private handTypeNames: Record<Hand, string> = {
    'Nothing': 'Nothing',
    'HighCard': 'High Card',
    'OnePair': 'One Pair',
    'TwoPair': 'Two Pair',
    'ThreeOfAKind': 'Three of a Kind',
    'Straight': 'Straight',
    'Flush': 'Flush',
    'FullHouse': 'Full House',
    'FourOfAKind': 'Four of a Kind',
    'StraightFlush': 'Straight Flush',
    'RoyalFlush': 'Royal Flush'
  };

  get displayHandType(): string {
    return this.handTypeNames[this.handType as Hand] || this.handType;
  }

  getPercentageColor(): string {
    return StylingUtils.getPercentageColor(this.chancePercentage);
  }
}
