using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public GameObject mainMenuPanel, optionsPanel;
    public GameManager gameManager;

    private void Start()
    {
        foreach (Button button in FindObjectsOfType<Button>(true))
        {
            if (!button.TryGetComponent<Mybutton>(out _)) button.gameObject.AddComponent<Mybutton>();
        }
    }

    public void OpenOptions()
    {
        mainMenuPanel.SetActive(false);
        optionsPanel.SetActive(true);
    }

    public void CloseOptions()
    {
        optionsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void ExitGame() => gameManager.QuitGame();
}
