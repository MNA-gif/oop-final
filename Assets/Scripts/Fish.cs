using UnityEngine;

// CHILD of SeaObject: DECREASES the diver's oxygen.
public class Fish : SeaObject
{
    [SerializeField] private float swimSpeed = 1.5f;
    [SerializeField] private float swimRange = 2f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    protected override void Apply(Diver diver)
    {
        base.Apply(diver);
        diver.TakeDamage(amount);
    }

    // Fish swim left and right around their start position.
    public override void Move(float deltaTime)
    {
        float offset = Mathf.Sin(Time.time * swimSpeed) * swimRange;
        transform.position = startPosition + Vector3.right * offset;
    }

    public override string Describe()
    {
        return "Fish: -" + amount + " oxygen";
    }
}
