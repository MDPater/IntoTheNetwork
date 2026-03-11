using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    public MenuItem playItem;
    public MenuItem optionsItem;
    public MenuItem quitItem;
    public MenuItem backItem;

    public GameObject mainMenu;
    public GameObject optionsMenu;

    public TextMeshProUGUI outputText;

    public void StartGame()
    {
        StartCoroutine(StartGameRoutine());
    }

    public void OpenOptions()
    {
        StartCoroutine(OptionsGameRoutine());

    }

    public void CloseOptions()
    {
        outputText.text = "";
        mainMenu.SetActive(true);
        optionsMenu.SetActive(false);

    }

    public void QuitGame()
    {
        StartCoroutine(QuitGameRoutine());
    }
    IEnumerator StartGameRoutine()
    {
        yield return StartCoroutine(TypeText("> Launching game..."));
        SceneManager.LoadScene("Game");
    }

    IEnumerator OptionsGameRoutine()
    {
        yield return StartCoroutine(TypeText("> Opening settings..."));
        optionsMenu.SetActive(true);
        mainMenu.SetActive(false);
    }

    IEnumerator QuitGameRoutine()
    {
        yield return StartCoroutine(TypeText("> Quitting System..."));
        Application.Quit();
        Debug.Log("Game would quit here in editor."); // Only shows in editor
    }

    IEnumerator TypeText(string message)
    {
        outputText.text = "";
        foreach (char c in message)
        {
            outputText.text += c;
            yield return new WaitForSeconds(0.05f); // typing speed
        }
    }
}
