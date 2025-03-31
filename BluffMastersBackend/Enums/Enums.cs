namespace BluffMasters.Enums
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
        Finished
    }

    public enum ActionType
    {
        Fold,
        Check,
        Call,
        Raise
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
