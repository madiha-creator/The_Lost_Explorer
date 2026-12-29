using System.Collections.Generic;

public enum PlayerMove { Kick, Dodge, Power }

// Player ke aakhri 6 moves yaad rakhta hai.
public class MoveTracker
{
    private const int MaxMoves = 6;
    private const int HabitCount = 3;
    private readonly List<PlayerMove> moves = new List<PlayerMove>();

    public void Record(PlayerMove move)
    {
        moves.Add(move);
        if (moves.Count > MaxMoves) moves.RemoveAt(0);
    }

    // Koi move 3 ya zyada baar ho to true. Barabari mein naya move jeetta hai.
    public bool TryGetHabit(out PlayerMove habit)
    {
        habit = PlayerMove.Kick;
        int best = 0;

        for (int i = moves.Count - 1; i >= 0; i--)
        {
            int count = 0;
            foreach (PlayerMove m in moves)
                if (m == moves[i]) count++;

            if (count > best)
            {
                best = count;
                habit = moves[i];
            }
        }
        return best >= HabitCount;
    }

    public void Clear() => moves.Clear();
}