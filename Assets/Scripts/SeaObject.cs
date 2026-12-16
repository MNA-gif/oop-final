using UnityEngine;

// BASE CLASS for every object in the sea that affects the diver.
// The touch code is written ONCE here. Children only say what happens.
public class SeaObject : MonoBehaviour
{
    // protected: the children (Bubble, Fish) can use it, other classes cannot.
    [SerializeField] protected float amount = 10f;

    // Shared touch code: find the diver, apply the effect, remove this object.
    void OnTriggerEnter(Collider other)
    {
        Diver diver = other.GetComponent<Diver>();
        if (diver == null)
        {
            return;
        }

        Apply(diver);
        Destroy(gameObject);
    }

    // VIRTUAL: children override this to decide what happens to the diver.
    protected virtual void Apply(Diver diver)
    {
        Debug.Log(gameObject.name + " touched the diver");
    }
}
