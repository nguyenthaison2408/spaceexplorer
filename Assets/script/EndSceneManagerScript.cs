using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EndSceneManager : MonoBehaviour
{
    [Header("UI hiển thị điểm cuối")]
    public TextMeshProUGUI finalScoreText;

    void Start()
    {
        // ✅ Lấy điểm đã lưu trong PlayerPrefs
        int finalScore = PlayerPrefs.GetInt("FinalScore", 0);
        finalScoreText.text = "Final Score: " + finalScore;
    }

    public void RestartGame()
    {
        SceneTransitionManager.Instance.LoadScene("Gameplay");
    }

    public void BackToMainMenu()
    {
        SceneTransitionManager.Instance.LoadScene("MainMenu");
    }

}
