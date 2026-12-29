using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour
{
    private enum RaceState { Menu, Countdown, Racing, Paused, Finished }

    public GameObject pauseMenuPanel, countdownPanel, mainMenuPanel;
    public TMP_Text countdownText, winnerText;
    private RaceState state;
    private MainMenu menu;
    public static bool Racing { get; private set; }

    private void Awake()
    {
        menu = FindObjectOfType<MainMenu>();
        SetState(RaceState.Menu);
    }

    private void SetState(RaceState next)
    {
        state = next;
        Racing = state == RaceState.Racing;
        Time.timeScale = Racing ? 1f : 0f;
        AudioListener.pause = !Racing;
        mainMenuPanel.SetActive(state == RaceState.Menu);
        if (menu != null) menu.optionsPanel.SetActive(false);
        countdownPanel.SetActive(state == RaceState.Countdown);
        pauseMenuPanel.SetActive(state == RaceState.Paused || state == RaceState.Finished);
        winnerText.gameObject.SetActive(state == RaceState.Finished);
        if (state == RaceState.Finished)
        {
            winnerText.transform.SetAsLastSibling();
            winnerText.raycastTarget = false;
        }
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.P)) return;
        if (state == RaceState.Racing) PauseGame();
        else if (state == RaceState.Paused) ResumeGame();
    }

    public void StartGame()
    {
        if (state != RaceState.Menu || !mainMenuPanel.activeInHierarchy) return;
        SetState(RaceState.Countdown);
        StartCoroutine(Countdown());
    }

    private IEnumerator Countdown()
    {
        for (int i = 3; i >= 0; i--)
        {
            countdownText.text = i == 0 ? "START!" : i.ToString();
            yield return new WaitForSecondsRealtime(1f);
        }
        SetState(RaceState.Racing);
    }

    public void PauseGame()
    {
        if (Racing) SetState(RaceState.Paused);
    }

    public void ResumeGame()
    {
        if (state == RaceState.Paused) SetState(RaceState.Racing);
    }

    public void RaceFinished(GameObject winner)
    {
        if (!Racing) return;
        winnerText.text = winner.name + " megnyerte a versenyt!";
        SetState(RaceState.Finished);
    }

    public void RestartRace()
    {
        if (state != RaceState.Finished && state != RaceState.Paused) return;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Racing = false;
        Time.timeScale = 0f;
        AudioListener.pause = true;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnDestroy()
    {
        Racing = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }
}
