// DATA CLASS: a plain C# object, NOT a MonoBehaviour.
// Bubble scripts create one with "new" to know how much oxygen they give.
public class AirBubble
{
    private string name;
    private float oxygenAmount;

    // Constructor with parameters.
    public AirBubble(string name, float oxygenAmount)
    {
        this.name = name;
        this.oxygenAmount = oxygenAmount < 0f ? 0f : oxygenAmount;
    }

    public string Name
    {
        get { return name; }
    }

    public float OxygenAmount
    {
        get { return oxygenAmount; }
    }
}
