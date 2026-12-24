using UnityEngine;

// CHILD of SeaObject: gives the diver a lot of points.
// It implements the IScoreable interface, like Bubble.
// It does not override Move(), so it uses the base version and stays still.
public class Treasure : SeaObject, IScoreable
{
    [SerializeField] private int scoreValue = 30;

    // From IScoreable.
    public int ScoreValue
    {
        get { return scoreValue; }
    }

    protected override void Apply(Diver diver)
    {
        base.Apply(diver);
        diver.AddScore(ScoreValue);
    }

    public override string Describe()
    {
        return "Treasure: +" + scoreValue + " points";
    }
}
