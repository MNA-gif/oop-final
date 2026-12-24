using UnityEngine;
using UnityEngine.InputSystem;

// MAIN CHARACTER: the diver the player moves with the keyboard.
// It owns the protected value: Oxygen. The score is kept by a ScoreBoard object.
public class Diver : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float maxOxygen = 100f;
    [SerializeField] private float startOxygen = 100f;
    [SerializeField] private float oxygenLossPerSecond = 2f;
    [SerializeField] private int maxScore = 9999;

    private float oxygen;

    // The score is kept by a separate normal C# class (ScoreBoard).
    private ScoreBoard scoreBoard;

    // PROTECTED VALUE. Only this class can change it.
    // The setter keeps it between 0 and maxOxygen (the guard).
    public float Oxygen
    {
        get { return oxygen; }
        private set
        {
            if (value < 0f)
            {
                value = 0f;
            }
            if (value > maxOxygen)
            {
                value = maxOxygen;
            }
            oxygen = value;
        }
    }

    // CALCULATED PROPERTY (get only). It is computed from Oxygen, never set directly.
    public bool IsDrowning
    {
        get { return oxygen <= 0f; }
    }

    // Read-only view of the score for other classes (GameManager shows it).
    public int Score
    {
        get { return scoreBoard.Points; }
    }

    void Start()
    {
        Oxygen = startOxygen;
        scoreBoard = new ScoreBoard(maxScore);
    }

    void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        // Read the keyboard (arrows or WASD) and move in the X/Y plane (side view, Z stays fixed).
        Vector2 direction = Vector2.zero;
        if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
        {
            direction.x -= 1f;
        }
        if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
        {
            direction.x += 1f;
        }
        if (Keyboard.current.upArrowKey.isPressed || Keyboard.current.wKey.isPressed)
        {
            direction.y += 1f;
        }
        if (Keyboard.current.downArrowKey.isPressed || Keyboard.current.sKey.isPressed)
        {
            direction.y -= 1f;
        }

        transform.Translate(direction * moveSpeed * Time.deltaTime);

        // Oxygen slowly runs out over time.
        Oxygen -= oxygenLossPerSecond * Time.deltaTime;
    }

    // Called by air bubbles (increases oxygen).
    public void Refill(float amount)
    {
        Oxygen += amount;
    }

    // Called by fish (decreases oxygen).
    public void TakeDamage(float amount)
    {
        Oxygen -= amount;
    }

    // Called by IScoreable objects (Bubble, Treasure).
    // The parameter type is the INTERFACE, so Diver does not need to know
    // which class gave the points. Anything that is IScoreable works.
    public void AddScore(IScoreable item)
    {
        scoreBoard.Add(item.ScoreValue);
    }
}
