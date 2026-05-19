using UnityEngine;
using TMPro; // This helps us talk to the UI text elements on screen

public class GameManager : MonoBehaviour
{
    // This 'Instance' part is the Singleton Design Pattern. 
    // it makes this script easy to find for other scripts.
    public static GameManager Instance;

    [Header("UI Elements")]
    // [SerializeField] forces Unity to show this box in the Inspector even if things are buggy
    [SerializeField] public TextMeshProUGUI timerText; 
    // Slot for the Pause Menu Panel
    [SerializeField] public GameObject pauseMenu; 
    
    // NEW SLOTS: Added to fulfill the endgame screen requirement
    [SerializeField] public GameObject finishMenuPanel;
    [SerializeField] public TextMeshProUGUI endScreenTitleText;
    [SerializeField] public TextMeshProUGUI endScreenStatsText;

    [Header("Game Stats")]
    public float timeRemaining = 60f;
    public int lives = 3; // Kept at 3 to remain perfectly consistent across your project code!
    public bool isGameActive = true;

    // This runs the moment the game starts
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Update()
    {
        // Check for Escape key to Pause/Unpause
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }

        if (isGameActive)
        {
            // Requirement: Timer logic
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                
                // Update the visual timer on the screen
                if (timerText != null)
                {
                    timerText.text = "TIME: " + Mathf.Ceil(timeRemaining).ToString();
                }
            }
            else
            {
                timeRemaining = 0;
                isGameActive = false;
                if (timerText != null) timerText.text = "TIME: 0";
                
                Debug.Log("Time is up!");
                TriggerGameOver("TIME'S UP!"); // Automatically opens the game over screen
            }
        }
    }

    // Logic to freeze the game and show the menu
    public void TogglePause()
    {
        if (pauseMenu == null) return;

        // Toggle the menu on/off
        bool isPaused = !pauseMenu.activeSelf;
        pauseMenu.SetActive(isPaused);

        // Freeze time when paused (0), resume when unpaused (1)
        Time.timeScale = isPaused ? 0f : 1f;
        
        Debug.Log(isPaused ? "Game Paused" : "Game Resumed");
    }

    // This function can be called by obstacles to take away a life
    public void LoseLife()
    {
        // Safety check to keep lives from going into negative numbers
        if (isGameActive && lives > 0)
        {
            lives--;
            Debug.Log("Lives left: " + lives);
            
            if (lives <= 0)
            {
                lives = 0;
                isGameActive = false;
                Debug.Log("Game Over!");
                TriggerGameOver("GAME OVER"); // Automatically triggers the Game Over panel state
            }
        }
    }

    // This function is called by the FinishLine script to win the game
    public void CompleteGame()
    {
        if (isGameActive)
        {
            isGameActive = false;
            Time.timeScale = 0f; // Freeze the game scene logic on win
            Debug.Log("Race Finished! Game Complete.");
            
            // NEW: Fulfill the Congratulations and Tracking Records requirement
            if (finishMenuPanel != null) finishMenuPanel.SetActive(true);
            
            if (endScreenTitleText != null) 
                endScreenTitleText.text = "CONGRATULATIONS!";
                
            if (endScreenStatsText != null) 
                endScreenStatsText.text = "You escaped the ruins!\nLives Remaining: " + lives;
        }
    }

    // NEW: Central helper method to handle zero lives or time out states beautifully
    private void TriggerGameOver(string displayTitle)
    {
        Time.timeScale = 0f; // Freeze background gameplay
        if (finishMenuPanel != null) finishMenuPanel.SetActive(true);

        if (endScreenTitleText != null) 
            endScreenTitleText.text = displayTitle;

        if (endScreenStatsText != null) 
            endScreenStatsText.text = "The ancient traps claimed victory.\nTry again!";
    }

    // NEW: Hook this method directly to your Pause Menu's "QUIT" button
    public void QuitGame()
    {
        Debug.Log("Application closed successfully via Menu.");
        Application.Quit();
    }

    public void RestartGame()
    {
        Debug.Log("Restarting level...");
        Time.timeScale = 1f; // UNFREEZE time so the player can run!
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}