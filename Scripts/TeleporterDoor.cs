using System.Windows.Forms;
using UnityEngine;
using UnityEngine.InputSystem;

public class TeleporterDoor : MonoBehaviour
{
    [Header("Teleport Settings")]
    public Transform teleportTarget; // where player should appear
    public bool requireInteraction = false; // true = press key, false = auto teleport

    private bool playerInRange = false;
    private GameObject player;

    public DemoSetup demoSetup;

    void Start()
    {
        demoSetup = GameObject.Find("DemoManager").GetComponent<DemoSetup>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            player = other.gameObject;

            Debug.Log("Setup Nodes");
            demoSetup.NodeSetup();
            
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
        if (context.performed && playerInRange && player != null)
        {
            player.transform.position = teleportTarget.position;
        }
    }
}
