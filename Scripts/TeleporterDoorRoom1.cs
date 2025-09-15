using System.Transactions;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class TeleporterDoorRoom : MonoBehaviour
{
    [Header("Teleport Settings")]
    public Transform teleportTarget; // where player should appear
    public bool requireInteraction = false; // true = press key, false = auto teleport
    public GameObject newRoom; // drag your "NewRoom" empty object here in inspector
    public RoomGenerator roomGenerator; // drag the RoomGenerator script here
    private bool playerInRange = false;
    private GameObject player;
    public DemoSetup demoSetup;
    void Awake()
    {
        // Finds the Player object by tag
        teleportTarget = GameObject.Find("SpawnPoint").transform;
        newRoom = GameObject.Find("NewRoom");
        roomGenerator = newRoom.GetComponent<RoomGenerator>();
        demoSetup = GameObject.Find("DemoManager").GetComponent<DemoSetup>();
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            player = other.gameObject;

            player.GetComponent<PlayerHealth>().ChangeHealth(100);
            if (requireInteraction == false)
            {
                player.transform.position = teleportTarget.position;

                // Step 1: Clear old room
                foreach (Transform child in newRoom.transform)
                {
                    Destroy(child.gameObject);
                }

                // Step 2: Generate a new one
                if (roomGenerator != null)
                {
                    roomGenerator.GenerateRoom();
                }
                else
                {
                    Debug.LogError("RoomGenerator is not assigned on TeleporterDoor!");
                }

                Debug.Log("Escalate Keywords");
                demoSetup.EscalateKeywords();

            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            player = null;
        }
    }

    // Hooked up from PlayerInput (Interact action)
    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed && playerInRange && player != null && requireInteraction == true)
        {
            player.transform.position = teleportTarget.position;

            // Step 1: Clear old room
            foreach (Transform child in newRoom.transform)
            {
                Destroy(child.gameObject);
            }

            // Step 2: Generate a new one
            if (roomGenerator != null)
            {
                roomGenerator.GenerateRoom();
            }
            else
            {
                Debug.LogError("RoomGenerator is not assigned on TeleporterDoor!");
            }
        }
    }
}
