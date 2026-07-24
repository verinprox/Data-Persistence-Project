using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainUIHandler : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI bestScoreText;
    public void UpdateScoreText(int score)
    {
        scoreText.text =
            $"Score : {score}";
    }


    public void UpdateBestScoreText()
    {
        bestScoreText.text =
            $"BestScore : {GameManager.Instance.BestScorePlayerName} : {GameManager.Instance.BestScore}";
    }
}
