using UnityEngine;

// ABSTRACT BASE CLASS for every object in the sea that affects the diver.
// "abstract" means you cannot put a plain SeaObject in the scene, only its children.
// The touch code is written ONCE here. Children only say what happens.
public abstract class SeaObject : MonoBehaviour
{
    // protected: the children can use it, other classes cannot.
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

    // VIRTUAL: GameManager calls this every frame through a List<SeaObject>.
    // By default an object does not move. Children override it to move.
    public virtual void Move(float deltaTime)
    {
    }

    // ABSTRACT: no body here. Every child MUST write its own version.
    public abstract string Describe();
}
