using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Runs the game: moves every sea object, checks win / lose and shows the HUD.
public class GameManager : MonoBehaviour
{
    [SerializeField] private int targetScore = 100;

    private Diver diver;
    private List<SeaObject> seaObjects = new List<SeaObject>();
    private bool isOver;
    private string endMessage = "";

    void Start()
    {
        Time.timeScale = 1f;
        diver = FindFirstObjectByType<Diver>();

        // Put every child (Bubble, Fish, Treasure) into ONE list of the base type.
        seaObjects.AddRange(FindObjectsByType<SeaObject>(FindObjectsSortMode.None));

        // Describe() is abstract: each child gives its own text.
        foreach (SeaObject seaObject in seaObjects)
        {
            Debug.Log(seaObject.Describe());
        }
    }

    void Update()
    {
        if (isOver)
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            return;
        }

        // Call the virtual Move() through the base-type list.
        // Each object runs its own version: fish swim, bubbles rise, treasure stays.
        // Go backwards so we can remove objects that were destroyed.
        for (int i = seaObjects.Count - 1; i >= 0; i--)
        {
            if (seaObjects[i] == null)
            {
                seaObjects.RemoveAt(i);
                continue;
            }
            seaObjects[i].Move(Time.deltaTime);
        }

        if (diver.IsDrowning)
        {
            EndGame("Out of oxygen. You lose!");
        }
        else if (diver.Score >= targetScore)
        {
            EndGame("You collected " + diver.Score + " points. You win!");
        }
    }

    private void EndGame(string message)
    {
        isOver = true;
        endMessage = message;
        Time.timeScale = 0f;
    }

    void OnGUI()
    {
        if (diver == null)
        {
            return;
        }

        GUI.Label(new Rect(10, 10, 300, 25), "Oxygen: " + Mathf.CeilToInt(diver.Oxygen));
        GUI.Label(new Rect(10, 35, 300, 25), "Score: " + diver.Score + " / " + targetScore);

        if (isOver)
        {
            GUI.Label(new Rect(10, 70, 400, 25), endMessage);
            GUI.Label(new Rect(10, 95, 400, 25), "Press R to play again");
        }
    }
}
