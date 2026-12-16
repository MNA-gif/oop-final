// CHILD of SeaObject: DECREASES the diver's oxygen.
public class Fish : SeaObject
{
    protected override void Apply(Diver diver)
    {
        base.Apply(diver);
        diver.TakeDamage(amount);
    }
}
