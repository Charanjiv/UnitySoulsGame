using UnityEngine;
using Unity.Netcode;

public class PlayerUIManager : MonoBehaviour
{
    public static PlayerUIManager instance;

    [Header("NETWORK JOIN")]
    [SerializeField] bool startGameAsClient;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        DontDestroyOnLoad(gameObject);
    }


    private void Update()
    {
        if(startGameAsClient)
        {
            startGameAsClient = false;
            //  First shut down as we start as host during title screen
            NetworkManager.Singleton.Shutdown();
            //  We then restart as a client
            NetworkManager.Singleton.StartClient();
        }
    }
}
