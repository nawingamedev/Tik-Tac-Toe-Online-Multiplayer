using UnityEngine;

public class GridPosition : MonoBehaviour
{
    [SerializeField] int x,y;
    private void OnMouseDown()
    {
        GameManager.instance.ClickOnGridRpc(x,y,GameManager.instance.GetPlayerType());
    }
}
