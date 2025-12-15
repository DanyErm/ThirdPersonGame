using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button authorsButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Button returnButton;

    [Header("Views")]
    [SerializeField] private GameObject authorsView;

    void Start()
    {
        playButton.onClick.AddListener(StartLevel1);
        authorsButton.onClick.AddListener(OpenAuthorsView);
        exitButton.onClick.AddListener(ExitGame);
        returnButton.onClick.AddListener(returnToTheMenu);

    }

    private void StartLevel1()
    {
        SceneManager.LoadScene(1);
    }

    private void OpenAuthorsView()
    {
        authorsView.SetActive(true);
    }

    private void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void returnToTheMenu()
    {
        authorsView.SetActive(false);
    }
}