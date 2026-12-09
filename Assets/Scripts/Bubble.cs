using UnityEngine;

// INCREASES the diver's oxygen when the diver touches it.
public class Bubble : MonoBehaviour
{
    [SerializeField] private string bubbleName = "Air Bubble";
    [SerializeField] private float oxygenAmount = 15f;

    private AirBubble data;

    void Awake()
    {
        // Create the data object with "new" from the Inspector values.
        data = new AirBubble(bubbleName, oxygenAmount);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Diver diver = other.GetComponent<Diver>();
        if (diver == null)
        {
            return;
        }

        diver.Refill(data.OxygenAmount);
        Destroy(gameObject);
    }
}
