using System;
using System.Collections.Generic;
using NUnit.Framework;
using Unity.Netcode;
using UnityEngine;

public class GameManager : NetworkBehaviour
{
    public static GameManager instance {get ; private set;}
    public event EventHandler<ClickEventPosition> OnClickGridPosition;
    public event EventHandler OnGameStart;
    public event EventHandler OnCurrentPlayerChange;
    public event EventHandler<GameWinEvent> OnGameWin;
    private NetworkVariable<playerType> currentPlayer = new NetworkVariable<playerType>(playerType.None,NetworkVariableReadPermission.Everyone,NetworkVariableWritePermission.Server);
    private playerType playerId;
    private playerType[,] occupiedCells;
    private List<Line> linesList;
    public enum playerType
    {
        None,
        cross,
        circle
    }
    public enum lineOrientation
    {
        None,
        horizontal,
        vertical,
        diagonalA,
        diagonalB
    }
    public struct Line
    {
        public List<Vector2Int> gridList;
        public Vector2Int centerGrid;
        public lineOrientation orientation;
    }
    public class ClickEventPosition : EventArgs
    {
        public int x;
        public int y;
        public playerType playerType;
    }
    public class GameWinEvent : EventArgs
    {
        public Line centerGridPosition;
        public playerType winnerType;
    }
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        occupiedCells = new playerType[3,3];
        linesList = new()
        {
            //Horizontal
            new Line
            {
                gridList = new List<Vector2Int>
                {
                    new Vector2Int(0,0),new Vector2Int(1,0),new Vector2Int(2,0)
                },
                centerGrid = new Vector2Int(1,0),
                orientation = lineOrientation.horizontal
            },
            new Line
            {
                gridList = new List<Vector2Int>
                {
                    new Vector2Int(0,1),new Vector2Int(1,1),new Vector2Int(2,1)
                },
                centerGrid = new Vector2Int(1,1),
                orientation = lineOrientation.horizontal
            },
            new Line{
            gridList = new List<Vector2Int>
                {
                    new Vector2Int(0,2),new Vector2Int(1,2),new Vector2Int(2,2)
                },
                centerGrid = new Vector2Int(1,2),
                orientation = lineOrientation.horizontal
            },

            //Vertical
            new Line
            {
                gridList = new List<Vector2Int>
                {
                    new Vector2Int(0,0),new Vector2Int(0,1),new Vector2Int(0,2)
                },
                centerGrid = new Vector2Int(0,1),
                orientation = lineOrientation.vertical
            },
            new Line
            {
                gridList = new List<Vector2Int>
                {
                    new Vector2Int(1,0),new Vector2Int(1,1),new Vector2Int(1,2)
                },
                centerGrid = new Vector2Int(1,1),
                orientation = lineOrientation.vertical
            },
            new Line{
            gridList = new List<Vector2Int>
                {
                    new Vector2Int(2,0),new Vector2Int(2,1),new Vector2Int(2,2)
                },
                centerGrid = new Vector2Int(2,1),
                orientation = lineOrientation.vertical
            },

            //Diagonals
            new Line
            {
                gridList = new List<Vector2Int>
                {
                    new Vector2Int(0,0),new Vector2Int(1,1),new Vector2Int(2,2)
                },
                centerGrid = new Vector2Int(1,1),
                orientation = lineOrientation.diagonalA
            },
            new Line
            {
                gridList = new List<Vector2Int>
                {
                    new Vector2Int(2,0),new Vector2Int(1,1),new Vector2Int(0,2)
                },
                centerGrid = new Vector2Int(1,1),
                orientation = lineOrientation.diagonalB
            }
        };
    }
    public override void OnNetworkSpawn()
    {
        if (NetworkManager.Singleton.LocalClientId == 0)
        {
            playerId = playerType.cross;
        }
        else
        {
            playerId = playerType.circle;
        }
        if (IsServer)
        {
            NetworkManager.Singleton.OnClientConnectedCallback += OnNetworkConnectedCallBack;
        }
        currentPlayer.OnValueChanged += (playerType oldValue,playerType newValue) =>
        {
            OnCurrentPlayerChange?.Invoke(this, EventArgs.Empty);
        };
    }

    void OnNetworkConnectedCallBack(ulong obj)
    {
        if (NetworkManager.Singleton.ConnectedClientsList.Count == 2)
        {
            currentPlayer.Value = playerType.cross;
            TriggerGameStartRpc();
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    public void TriggerGameStartRpc()
    {
        OnGameStart?.Invoke(this,EventArgs.Empty);
    }
    [Rpc(SendTo.ClientsAndHost)]
    public void TriggerGameWinRpc(int lineIndex)
    {
        OnGameWin?.Invoke(this, new()
        {
            centerGridPosition = linesList[lineIndex],
            winnerType = occupiedCells[linesList[lineIndex].centerGrid.x,linesList[lineIndex].centerGrid.y]
        });
    }
    [Rpc(SendTo.Server)]
    public void ClickOnGridRpc(int x, int y,playerType _playerType)
    {
        Debug.Log($"clicked on {x},{y}");
        if(_playerType != currentPlayer.Value) return;
        if(occupiedCells[x,y] != playerType.None) return;
        occupiedCells[x,y] = currentPlayer.Value;
        OnClickGridPosition?.Invoke(this, new()
        {
            x = x,
            y = y,
            playerType = _playerType
        });
        switch (currentPlayer.Value)
        {
            default:
            case playerType.cross:
                currentPlayer.Value = playerType.circle;
                break;
            case playerType.circle:
                currentPlayer.Value = playerType.cross;
                break;
        }
        CheckWinner();
    }
    void CheckWinner()
    {
        for(int i=0;i<linesList.Count;i++)
        {
            if (CheckWinnerFor(linesList[i]))
            {
                TriggerGameWinRpc(i);
                currentPlayer.Value = playerType.None;
                break;
            }
        }
    }
    bool CheckWinnerFor(Line _line)
    {
        if (occupiedCells[_line.gridList[0].x,_line.gridList[0].y] != playerType.None &&
        occupiedCells[_line.gridList[0].x,_line.gridList[0].y] == occupiedCells[_line.gridList[1].x,_line.gridList[1].y] &&
        occupiedCells[_line.gridList[0].x,_line.gridList[0].y] == occupiedCells[_line.gridList[2].x,_line.gridList[2].y])
        {
            return true;
        }
        return false;
    }
    public playerType GetPlayerType()
    {
        return playerId;
    }
    public playerType GetCurrentPlayerType()
    {
        return currentPlayer.Value;
    }
}
