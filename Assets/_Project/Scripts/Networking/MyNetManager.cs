using System.Collections;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class MyNetManager : MonoBehaviour
{
    private const int DiscoveryPort = 47777;
    private const string DiscoveryPrefix = "FGU6_HOST:";

    [Header("Netcode")]
    public NetworkManager networkManager;
    public UnityTransport transport;
    public GameObject playerPrefab;
    public NetworkPrefabsList networkPrefabsList;
    public string serverAddress = "127.0.0.1";
    public ushort serverPort = 7777;
    public float discoveryTimeout = 4f;

    private Coroutine discoveryBroadcast;

    [Header("UI")]
    public GameObject HostButton;
    public GameObject JoinButton;
    public GameObject CancelButton;
    public GameObject EnterButton;
    public GameObject rematchButton;
    public GameObject exitButton;
    public GameObject WaitingText;
    public GameObject winText;
    public GameObject loseText;
    public Animator fadeAnimator;
    public string state;

    private void Awake()
    {
        EnsureNetworkReady();
    }

    private void OnEnable()
    {
        if (networkManager == null)
            return;

        networkManager.OnServerStarted += OnServerStarted;
        networkManager.OnClientConnectedCallback += OnClientConnected;
        networkManager.OnClientDisconnectCallback += OnClientDisconnected;
    }

    private void OnDisable()
    {
        if (networkManager == null)
            return;

        networkManager.OnServerStarted -= OnServerStarted;
        networkManager.OnClientConnectedCallback -= OnClientConnected;
        networkManager.OnClientDisconnectCallback -= OnClientDisconnected;

        StopDiscoveryBroadcast();
    }

    private void OnServerStarted()
    {
        StartDiscoveryBroadcast();
        HideUI();
    }

    private void OnClientConnected(ulong clientId)
    {
        if (networkManager != null && clientId == networkManager.LocalClientId)
            HideUI();
    }

    private void OnClientDisconnected(ulong clientId)
    {
        if (networkManager != null && clientId == networkManager.LocalClientId)
        {
            Debug.Log("Client is disconnected.");
            ResetUI();
        }
    }

    public void StartGameHost()
    {
        fadeAnimator.SetTrigger("Fade In");
        StartCoroutine(StartingGameHost());
    }

    private IEnumerator StartingGameHost()
    {
        yield return new WaitForSeconds(.75f);
        state = "Hosting";

        if (!EnsureNetworkReady())
            yield break;

        if (transport != null)
            transport.SetConnectionData("0.0.0.0", serverPort, "0.0.0.0");

        if (networkManager.IsListening)
            networkManager.Shutdown();

        if (!networkManager.StartHost())
            Debug.LogError(GetStartupFailureMessage("host"));
    }

    public void StartJoinRequest()
    {
        state = "Joining";
        WaitingText.SetActive(true);
        StartCoroutine(DiscoverThenStartClient());
    }

    public void StartGameClient()
    {
        if (!EnsureNetworkReady())
            return;

        if (transport != null)
            transport.SetConnectionData(serverAddress, serverPort);

        if (networkManager.IsListening)
            networkManager.Shutdown();

        if (!networkManager.StartClient())
        {
            Debug.LogError(GetStartupFailureMessage("client"));
            ResetUI();
        }
    }

    private IEnumerator DiscoverThenStartClient()
    {
        if (!IsLoopbackAddress(serverAddress))
        {
            StartGameClient();
            yield break;
        }

        UdpClient udpClient = null;
        try
        {
            udpClient = new UdpClient(DiscoveryPort);
            udpClient.EnableBroadcast = true;
        }
        catch (SocketException socketException)
        {
            Debug.LogWarning($"LAN discovery unavailable: {socketException.Message}. Falling back to {serverAddress}:{serverPort}.");
            udpClient?.Close();
            StartGameClient();
            yield break;
        }

        float endTime = Time.realtimeSinceStartup + discoveryTimeout;
        while (Time.realtimeSinceStartup < endTime)
        {
            while (udpClient.Available > 0)
            {
                IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);
                string message = Encoding.UTF8.GetString(udpClient.Receive(ref remoteEndPoint));
                if (message.StartsWith(DiscoveryPrefix))
                {
                    serverAddress = remoteEndPoint.Address.ToString();
                    if (ushort.TryParse(message.Substring(DiscoveryPrefix.Length), out ushort discoveredPort))
                        serverPort = discoveredPort;

                    udpClient.Close();
                    StartGameClient();
                    yield break;
                }
            }

            yield return null;
        }

        udpClient.Close();
        Debug.LogWarning($"No LAN host discovered. Falling back to {serverAddress}:{serverPort}.");
        StartGameClient();
    }

    private void StartDiscoveryBroadcast()
    {
        StopDiscoveryBroadcast();
        discoveryBroadcast = StartCoroutine(BroadcastDiscovery());
    }

    private void StopDiscoveryBroadcast()
    {
        if (discoveryBroadcast != null)
        {
            StopCoroutine(discoveryBroadcast);
            discoveryBroadcast = null;
        }
    }

    private IEnumerator BroadcastDiscovery()
    {
        WaitForSeconds wait = new WaitForSeconds(1f);
        IPEndPoint endpoint = new IPEndPoint(IPAddress.Broadcast, DiscoveryPort);
        byte[] payload = Encoding.UTF8.GetBytes(DiscoveryPrefix + serverPort);

        while (networkManager != null && networkManager.IsListening && networkManager.IsHost)
        {
            using (UdpClient udpClient = new UdpClient())
            {
                udpClient.EnableBroadcast = true;
                udpClient.Send(payload, payload.Length, endpoint);
            }

            yield return wait;
        }

        discoveryBroadcast = null;
    }

    private static bool IsLoopbackAddress(string address)
    {
        return string.IsNullOrWhiteSpace(address) || address == "127.0.0.1" || address == "localhost" || address == "::1";
    }

    private bool EnsureNetworkReady()
    {
        if (networkManager == null)
            networkManager = NetworkManager.Singleton;

        if (networkManager == null)
            networkManager = FindAnyObjectByType<NetworkManager>(FindObjectsInactive.Include);

        if (networkManager == null)
        {
            if (playerPrefab == null)
            {
                Debug.LogError("Could not create NetworkManager at runtime because MyNetManager.playerPrefab is not assigned.");
                return false;
            }

            GameObject networkObject = new GameObject("NetworkManager");
            networkManager = networkObject.AddComponent<NetworkManager>();
        }

        if (transport == null)
            transport = networkManager.GetComponent<UnityTransport>();

        if (transport == null)
            transport = networkManager.gameObject.AddComponent<UnityTransport>();

        networkManager.NetworkConfig.NetworkTransport = transport;

        if (playerPrefab != null)
            networkManager.NetworkConfig.PlayerPrefab = playerPrefab;

        if (networkPrefabsList != null && !networkManager.NetworkConfig.Prefabs.NetworkPrefabsLists.Contains(networkPrefabsList))
            networkManager.NetworkConfig.Prefabs.NetworkPrefabsLists.Add(networkPrefabsList);

        networkManager.NetworkConfig.EnableSceneManagement = false;
        return networkManager.NetworkConfig.PlayerPrefab != null && networkManager.NetworkConfig.NetworkTransport != null;
    }

    private string GetStartupFailureMessage(string mode)
    {
        string prefabName = networkManager != null && networkManager.NetworkConfig.PlayerPrefab != null
            ? networkManager.NetworkConfig.PlayerPrefab.name
            : "none";
        string transportName = transport != null ? transport.GetType().Name : "none";
        string listening = networkManager != null ? networkManager.IsListening.ToString() : "no NetworkManager";
        return $"Could not start {mode}. Transport={transportName}, PlayerPrefab={prefabName}, Port={serverPort}, IsListening={listening}. Check for another running host using the same port.";
    }

    public void HideUI()
    {
        state = "Playing";
        CancelButton.SetActive(true);
        exitButton.SetActive(false);
        HostButton.SetActive(false);
        JoinButton.SetActive(false);
        EnterButton.SetActive(false);
        WaitingText.SetActive(false);
        winText.SetActive(false);
        loseText.SetActive(false);
    }

    public void ResetUI()
    {
        HostButton.SetActive(true);
        JoinButton.SetActive(true);
        winText.SetActive(true);
        loseText.SetActive(true);
        exitButton.SetActive(true);
        Manager.isRefresed = false;
        Manager.isServer = false;
        CancelButton.SetActive(false);
        EnterButton.SetActive(false);
        WaitingText.SetActive(false);
        rematchButton.SetActive(false);
    }

    public void Cancel()
    {
        fadeAnimator.SetTrigger("Fade In");
        StartCoroutine(Cancelling());
    }

    private IEnumerator Cancelling()
    {
        yield return new WaitForSeconds(.75f);

        if (networkManager != null && networkManager.IsListening)
            networkManager.Shutdown();

        StopDiscoveryBroadcast();
        ResetUI();
    }
}
