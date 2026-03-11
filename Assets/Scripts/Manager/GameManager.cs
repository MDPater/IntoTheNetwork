using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum GameState
    {
        Playing,
        Paused,
        GameOver,
        GameWon
    }

    public GameState CurrentState { get; private set; }

    [Header("Core Systems")]
    public ProgressionManager progressionManager;
    public CommandRegistry commandRegistry;
    public FileSystemManager fileSystemManager;


    private void Awake()
    {

        // Auto-grab components on same GameObject if not assigned
        if (progressionManager == null)
            progressionManager = GetComponent<ProgressionManager>();

        if (commandRegistry == null)
            commandRegistry = GetComponent<CommandRegistry>();

        if (fileSystemManager == null)
            fileSystemManager = GetComponent<FileSystemManager>();
    }

    void Start()
    {
        SetState(GameState.Playing);
        progressionManager.InitializeGame();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void SetState(GameState newState)
    {
        CurrentState = newState;

        switch (newState)
        {
            case GameState.Playing:
                Time.timeScale = 1f;
                break;

            case GameState.Paused:
                Time.timeScale = 0f;
                break;

            case GameState.GameOver:
                Time.timeScale = 0f;
                Debug.Log("Game Over");
                break;

            case GameState.GameWon:
                Time.timeScale = 0f;
                Debug.Log("Game Won");
                break;
        }
    }

    public void TriggerGameOver()
    {
        SetState(GameState.GameOver);
    }

    public void TriggerGameWon()
    {
        SetState(GameState.GameWon);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
