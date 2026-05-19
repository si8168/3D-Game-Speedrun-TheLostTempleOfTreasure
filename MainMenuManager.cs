using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI Reference Panels")]
    public GameObject startScreenPanel;

    void Start()
    {
        // Force the mouse cursor to show up so the player can click the button
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Pause time or freeze game inputs at launch if desired
        Time.timeScale = 0f; 
    }

    public void StartGame()
    {
        // 1. Hide the entire start panel screen overlay
        if (startScreenPanel != null)
        {
            startScreenPanel.SetActive(false);
        }

        // 2. Unpause the game world clock so everything updates smoothly
        Time.timeScale = 1f;

        // 3. Optional: Lock or hide cursor if your player controller uses mouse look
        // Cursor.lockState = CursorLockMode.Locked;
        // Cursor.visible = false;

        Debug.Log("Story read. Game started successfully!");
    }
}