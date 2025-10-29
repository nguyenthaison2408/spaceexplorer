using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [Header("Menu Objects")]
    public GameObject title;
    public GameObject startButton;
    public GameObject instructionButton;
    public GameObject instructionPanel;
    public GameObject quitButton;

    void Start()
    {
        // Ẩn panel hướng dẫn khi game vừa khởi động
        instructionPanel.SetActive(false);

    }

    public void StartGame()
    {
        
            SceneTransitionManager.Instance.LoadScene("Gameplay");
        
    }

    public void BackToMenu()
    {
        // Ẩn panel hướng dẫn
        instructionPanel.SetActive(false);

        // Hiện lại các nút và tiêu đề
        title.SetActive(true);
        startButton.SetActive(true);
        instructionButton.SetActive(true);
        quitButton.SetActive(true);
    }

    public void ShowInstructions()
    {
        // Ẩn các nút và tiêu đề
        title.SetActive(false);
        startButton.SetActive(false);
        instructionButton.SetActive(false);
        quitButton.SetActive(false);

        // Hiện panel hướng dẫn
        instructionPanel.SetActive(true);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game!");
        Application.Quit();
    }
}
