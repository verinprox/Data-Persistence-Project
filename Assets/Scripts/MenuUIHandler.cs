using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
#if UNITY_EDITOR
using UnityEditor;
#endif
public class MenuUIHandler : MonoBehaviour
{
    public TextMeshProUGUI bestScoreText;
    public TMP_InputField playerNameInputField; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateBestScoreText();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartNew()
    {
        GameManager.Instance.SetPlayerName(
            playerNameInputField.text
        );
        SceneManager.LoadScene(1);
    }

    public void Quit()
    {

#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#endif
        Application.Quit();
    }

    public void UpdateBestScoreText()
    {
        int bestScore = GameManager.Instance.BestScore;
        string bestScorePlayerName = GameManager.Instance.BestScorePlayerName;
        bestScoreText.text = $"BestScore : {bestScorePlayerName} : {bestScore}";
    }
}
