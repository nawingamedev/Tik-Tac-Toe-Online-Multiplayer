using System;
using UnityEngine;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private GameObject crossYouTextGO;
    [SerializeField] private GameObject circleYouTextGO;
    [SerializeField] private GameObject crossArrowGO;
    [SerializeField] private GameObject circleArrowGO;

    void Awake()
    {
        crossArrowGO.SetActive(false);
        circleArrowGO.SetActive(false);
        circleYouTextGO.SetActive(false);
        crossYouTextGO.SetActive(false);
    }

    void Start()
    {
        GameManager.instance.OnGameStart += OnGameStart;
        GameManager.instance.OnCurrentPlayerChange += OnPlayerChange;
    }
    void OnGameStart(object sender,EventArgs e)
    {
        GameManager.playerType playerType = GameManager.instance.GetPlayerType();
        if(playerType == GameManager.playerType.cross)
        {
            crossYouTextGO.SetActive(true);
            circleYouTextGO.SetActive(false);
        }
        else if (playerType == GameManager.playerType.circle)
        {
            circleYouTextGO.SetActive(true);
            crossYouTextGO.SetActive(false);
        }
    }
    void OnPlayerChange(object sender,EventArgs e)
    {
        GameManager.playerType playerType = GameManager.instance.GetCurrentPlayerType();
        if(playerType == GameManager.playerType.cross)
        {
            crossArrowGO.SetActive(true);
            circleArrowGO.SetActive(false);
        }
        else if (playerType == GameManager.playerType.circle)
        {
            circleArrowGO.SetActive(true);
            crossArrowGO.SetActive(false);
        }
    }
}
