using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class NetworkUIManager : MonoBehaviour
{
    public void StartClient()
    {
        UnityTransport unityTransport = (UnityTransport) NetworkManager.Singleton.NetworkConfig.NetworkTransport;
        unityTransport.ConnectionData.Address = "192.168.1.56";
        NetworkManager.Singleton.StartClient();
    }
    public void StartHost()
    {
        NetworkManager.Singleton.StartHost();
    }
}
