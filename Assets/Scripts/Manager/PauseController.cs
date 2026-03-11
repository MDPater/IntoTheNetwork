using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseController : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject keybindPanel;
    public GameObject crosshair;

    private GameManager gameManager;

    private PlayerInputActions playerInput;
    private InputAction escapeAction;

    private void Awake()
    {
        gameManager = GetComponent<GameManager>();

        playerInput = new PlayerInputActions();
        escapeAction = playerInput.Player.Escape;
    }

    private void OnEnable()
    {
        escapeAction.performed += OnEscapePressed;
        playerInput.Enable();
    }

    private void OnDisable()
    {
        escapeAction.performed -= OnEscapePressed;
        playerInput.Disable();
    }

    private void OnEscapePressed(InputAction.CallbackContext context)
    {
        TogglePause();
    }

    public void TogglePause()
    {
        if (gameManager.CurrentState == GameManager.GameState.Playing)
        {
            gameManager.SetState(GameManager.GameState.Paused);
            pausePanel.SetActive(true);
            crosshair.SetActive(false);
            keybindPanel.SetActive(false);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (gameManager.CurrentState == GameManager.GameState.Paused)
        {
            ResumeGame();
        }
    }

    public void ResumeGame()
    {

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        gameManager.SetState(GameManager.GameState.Playing);
        pausePanel.SetActive(false);
        keybindPanel.SetActive(true);
        crosshair.SetActive(true);
    }

    public void QuitToMenu()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene("Menu");
    }
}
