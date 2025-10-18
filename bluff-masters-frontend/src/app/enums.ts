export type ActionType = 
'None'
| 'Fold' 
| 'Check' 
| 'Call' 
| 'Raise';

export type Hand =
'Nothing' 
| 'HighCard' 
| 'OnePair' 
| 'TwoPair' 
| 'ThreeOfAKind' 
| 'Straight' 
| 'Flush' 
| 'FullHouse' 
| 'FourOfAKind' 
| 'StraightFlush' 
| 'RoyalFlush';

export type GameStage =
'PreFlop'
| 'Flop'
| 'Turn'
| 'River'
| 'Showdown';

export type Suit =
'CLUBS'
| 'DIAMONDS'
| 'HEARTS'
| 'SPADES';

export type Value = 
'TWO'
| 'THREE'
| 'FOUR'
| 'FIVE'
| 'SIX'
| 'SEVEN'
| 'EIGHT'
| 'NINE'
| 'TEN'
| 'JACK'
| 'QUEEN'
| 'KING'
| 'ACE';
