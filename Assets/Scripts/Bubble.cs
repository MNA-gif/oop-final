using UnityEngine;

// CHILD of SeaObject: INCREASES the diver's oxygen and gives a few points.
// It also implements the IScoreable interface.
public class Bubble : SeaObject, IScoreable
{
    [SerializeField] private string bubbleName = "Air Bubble";
    [SerializeField] private int scoreValue = 5;
    [SerializeField] private float riseSpeed = 0.5f;
    [SerializeField] private float topY = 5f;
    [SerializeField] private float bottomY = -5f;

    private AirBubble data;

    // From IScoreable.
    public int ScoreValue
    {
        get { return scoreValue; }
    }

    void Awake()
    {
        // Create the data object with "new" from the Inspector values.
        // "amount" comes from the base class (protected).
        data = new AirBubble(bubbleName, amount);
    }

    protected override void Apply(Diver diver)
    {
        base.Apply(diver);
        diver.Refill(data.OxygenAmount);
        diver.AddScore(ScoreValue);
    }

    // Bubbles rise. When one reaches the top, it starts again at the bottom.
    public override void Move(float deltaTime)
    {
        transform.Translate(Vector3.up * riseSpeed * deltaTime);
        if (transform.position.y > topY)
        {
            Vector3 position = transform.position;
            position.y = bottomY;
            transform.position = position;
        }
    }

    public override string Describe()
    {
        return data.Name + ": +" + data.OxygenAmount + " oxygen, +" + scoreValue + " points";
    }
}
