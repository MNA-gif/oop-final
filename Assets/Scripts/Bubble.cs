using UnityEngine;

// CHILD of SeaObject: INCREASES the diver's oxygen.
public class Bubble : SeaObject
{
    [SerializeField] private string bubbleName = "Air Bubble";

    private AirBubble data;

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
    }
}
