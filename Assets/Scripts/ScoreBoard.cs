// NORMAL C# CLASS (not a MonoBehaviour): keeps the diver's score.
// Diver creates one with "new" in Start().
public class ScoreBoard
{
    private int points;
    private int maxPoints;

    // Constructor with a parameter.
    public ScoreBoard(int maxPoints)
    {
        this.maxPoints = maxPoints < 0 ? 0 : maxPoints;
        points = 0;
    }

    // PROTECTED VALUE with a guard: never below 0, never above maxPoints.
    public int Points
    {
        get { return points; }
        private set
        {
            if (value < 0)
            {
                value = 0;
            }
            if (value > maxPoints)
            {
                value = maxPoints;
            }
            points = value;
        }
    }

    public int MaxPoints
    {
        get { return maxPoints; }
    }

    public void Add(int amount)
    {
        Points += amount;
    }
}
