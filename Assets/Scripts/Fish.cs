using UnityEngine;

// DECREASES the diver's oxygen when the diver touches it.
public class Fish : MonoBehaviour
{
    [SerializeField] private float damage = 20f;

    void OnTriggerEnter2D(Collider2D other)
    {
        Diver diver = other.GetComponent<Diver>();
        if (diver == null)
        {
            return;
        }

        diver.TakeDamage(damage);
        Destroy(gameObject);
    }
}
