using BluffMasters.Domain.Entities;

namespace BluffMasters.Domain.Utils
{
    /// <summary>
    /// Compares two hands with the same rank to determine the winner.
    /// Returns: positive if hand1 > hand2, negative if hand1 < hand2, 0 if tie
    /// </summary>
    public class HandEvaluationComparer : IComparer<HandEvaluation>
    {
        public int Compare(HandEvaluation? x, HandEvaluation? y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;

            return CompareDetailedRanks(x.DetailedRank, y.DetailedRank);
        }

        public static int CompareDetailedRanks(List<int> rank1, List<int> rank2)
        {
            int maxLength = Math.Max(rank1.Count, rank2.Count);
            for (int i = 0; i < maxLength; i++)
            {
                int val1 = i < rank1.Count ? rank1[i] : 0;
                int val2 = i < rank2.Count ? rank2[i] : 0;
                if (val1 != val2)
                    return val1 - val2;
            }
            return 0; // Perfect tie
        }

    }
}
