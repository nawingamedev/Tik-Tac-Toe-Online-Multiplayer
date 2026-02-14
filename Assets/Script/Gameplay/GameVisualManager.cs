using System;
using Unity.Netcode;
using UnityEngine;

public class GameVisualManager : NetworkBehaviour
{
    private const float Grid_Size = 3.1f;
    [SerializeField] Transform crossPrefab,
    circlePrefab
    ,lineOfWin;
    void Start()
    {
        GameManager.instance.OnClickGridPosition += GetClickPosition;
        GameManager.instance.OnGameWin += GameWonLine;
    }
    void GetClickPosition(object sender, GameManager.ClickEventPosition e)
    {
        SpawnObjectRpc(e.x,e.y,e.playerType);
    }
    Vector2 GetGridPosition(int x,int y)
    {
        Debug.Log($"World Position: {new Vector2(-Grid_Size + x * Grid_Size,-Grid_Size + y * Grid_Size)}");
        return new Vector2(-Grid_Size + x * Grid_Size,-Grid_Size + y * Grid_Size);
    }
    [Rpc(SendTo.Server)]
    private void SpawnObjectRpc(int x,int y,GameManager.playerType playerType)
    {
        Transform prefab;
        switch (playerType)
        {
            default:
            case GameManager.playerType.cross:
                prefab = crossPrefab;
            break;
            case GameManager.playerType.circle:
                prefab = circlePrefab;
            break;
        }
        Transform spawnedObj = Instantiate(prefab,GetGridPosition(x,y),Quaternion.identity);
        spawnedObj.GetComponent<NetworkObject>().Spawn(true);
    }
    private void GameWonLine(object sender,GameManager.GameWinEvent e)
    {
        float eularsZ = 0f;
        switch (e.centerGridPosition.orientation)
        {
            case GameManager.lineOrientation.horizontal:
                eularsZ = 0;
            break;
            case GameManager.lineOrientation.vertical:
                eularsZ = 90;
            break;
            case GameManager.lineOrientation.diagonalA:
                eularsZ = 45;
            break;
            case GameManager.lineOrientation.diagonalB:
                eularsZ = -45;
            break;

        }

        Transform line = Instantiate(lineOfWin,
        GetGridPosition(e.centerGridPosition.centerGrid.x,e.centerGridPosition.centerGrid.y),
        Quaternion.Euler(0,0,eularsZ));
        line.GetComponent<NetworkObject>().Spawn(true);
    }
}
