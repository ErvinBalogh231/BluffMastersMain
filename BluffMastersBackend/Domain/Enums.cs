namespace BluffMasters.Domain
{
    public enum Hand
    {
        Nothing,
        HighCard,
        OnePair,
        TwoPair,
        ThreeOfAKind,
        Straight,
        Flush,
        FullHouse,
        FourOfAKind,
        StraightFlush,
        RoyalFlush
    }

    public enum GameStage
    {
        PreFlop,
        Flop,
        Turn,
        River,
        Showdown,
        RoundEnd
    }

    public enum ActionType
    {
        None,
        Fold,
        Check,
        Call,
        Raise,
        Bet
    }

    public enum Suit
    {
        CLUBS,
        DIAMONDS,
        HEARTS,
        SPADES
    }

    public enum Value
    {
        TWO = 2,
        THREE,
        FOUR,
        FIVE,
        SIX,
        SEVEN,
        EIGHT,
        NINE,
        TEN,
        JACK,
        QUEEN,
        KING,
        ACE
    }
}
