using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI gameOverStatement;
    [SerializeField] Color winColor,loseColor;
    private const string winStr = "YOU WIN",loseStr = "YOU LOSE";

    void Start()
    {
        Hide();
        GameManager.instance.OnGameWin += HandleDisplay;
    }
    void Show()
    {
        gameObject.SetActive(true);
    }
    void Hide()
    {
        gameObject.SetActive(false);
    }
    void HandleDisplay(object sender,GameManager.GameWinEvent e)
    {
        bool isWon = e.winnerType == GameManager.instance.GetPlayerType();
        Show();
        if (isWon)
        {
            gameOverStatement.text = winStr;
            gameOverStatement.color = winColor;
        }
        else
        {
            gameOverStatement.text = loseStr;
            gameOverStatement.color = loseColor;
        }
    }
}
