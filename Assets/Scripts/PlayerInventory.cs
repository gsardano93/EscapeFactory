using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    
    public static PlayerInventory Instance;
    bool inventoryIsOpen = false;
    [SerializeField] Transform inventoryUI;
    [SerializeField] Transform itemSlotsTransform;
    CameraController cameraController;
    PlayerMovement playerMovement;
    bool canUseInventory=true;
    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        playerMovement = FindObjectOfType<PlayerMovement>();
        cameraController = FindObjectOfType<CameraController>();
        
    }
    void Start()
    {
        inventoryUI.gameObject.SetActive(false);
    }
    void Update()
    {
        if (!canUseInventory)
            return;
        if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (inventoryIsOpen)
                    Hide();
                else
                    Show();
            }
    }

   
    public void AddGameObject(GameObject gameObject)
    {
        Instantiate(gameObject, itemSlotsTransform);
    }
    public void SetCanUseInventory(bool canUseInventory)
    {
        this.canUseInventory = canUseInventory;
    }
    void Show()
    {
        Cursor.lockState = CursorLockMode.None;
        inventoryUI.gameObject.SetActive(true);
        playerMovement.SetCanMove(false);
        cameraController.enabled = false;
        inventoryIsOpen = true;

    }
    void Hide()
    {
        Cursor.lockState = CursorLockMode.Locked;
        inventoryUI.gameObject.SetActive(false);
        playerMovement.SetCanMove(true);
        cameraController.enabled = true;
        inventoryIsOpen = false;
    }
}
