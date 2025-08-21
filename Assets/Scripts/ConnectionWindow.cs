using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public partial class ConnectionWindow : MonoBehaviour // Data Field
{
    [SerializeField] private TMP_InputField input_IP;
    [SerializeField] private TMP_InputField input_Port;
}

public partial class ConnectionWindow : MonoBehaviour
{
    private void Start()
    {
        NetworkManager.Singleton.OnClientStarted += () => Debug.Log("클라이언트 실행");
        NetworkManager.Singleton.OnServerStarted += () => Debug.Log("서버 실행");
        NetworkManager.Singleton.OnClientStopped += (value) => { gameObject.SetActive(true); };
        NetworkManager.Singleton.OnTransportFailure += () => { gameObject.SetActive(true); };
    }

    public void StartHost()
    {
        UnityTransport transport = NetworkManager.Singleton?.GetComponent<UnityTransport>();
        if (transport is not null)
        {
            transport.SetConnectionData("127.0.0.1", ushort.Parse(input_Port.text));
            if (NetworkManager.Singleton.StartHost()) gameObject.SetActive(false);
        }
    }

    public void StartClient()
    {
        UnityTransport transport = NetworkManager.Singleton?.GetComponent<UnityTransport>();
        if (transport is not null)
        {
            transport.SetConnectionData(string.IsNullOrEmpty(input_IP.text) ? "127.0.0.1" : input_IP.text, ushort.Parse(input_Port.text));
            if (NetworkManager.Singleton.StartClient()) gameObject.SetActive(false);
        }
    }

    public void StopClient()
    {
        //if (NetworkManager.Singleton.IsClient || NetworkManager.Singleton.IsConnectedClient)
        {
            NetworkManager.Singleton.Shutdown();
            gameObject.SetActive(true);
        }
    }
}