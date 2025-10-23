using TMPro;
using UnityEngine;

public class Note : MonoBehaviour, IInteractable
{
    bool canInteractAgain = true;
    [TextArea(3, 6)]
    [SerializeField] string message;
    [SerializeField] Transform noteUI;
    [SerializeField] Transform image;
    bool noteIsActive = false;
    CameraController cameraController;
    PlayerMovement playerMovement;
    [SerializeField] string interactionName;
     PlayerInventory playerInventory;
    public string GetInteractionName()
    {
        return interactionName;
    }
    void Awake()
    {
        playerMovement = FindObjectOfType<PlayerMovement>();
        cameraController = FindObjectOfType<CameraController>();
         playerInventory = FindObjectOfType<PlayerInventory>();
    }
    private void Start()
    {
        Hide();
    }
    public bool CanInteractAgain()
    {
        return canInteractAgain;
    }

    public void StartInteraction()
    {
        AudioManager.Instance.PlayFrush(transform.position);
        if (!noteIsActive)
            Show();
        else
            Hide();
    }

    void Show()
    {

        noteIsActive = true;
        if (message != "")
        {
            noteUI.gameObject.SetActive(true);
            noteUI.GetComponentInChildren<TextMeshProUGUI>().text = message;
        }
        if (image != null)
        {
            image.gameObject.SetActive(true);
        }
        playerMovement.SetCanMove(false);
        cameraController.enabled = false;
          playerInventory.SetCanUseInventory(false);
        Cursor.lockState = CursorLockMode.None;
    }
    void Hide()
    {
        if (message != "")
        {
            noteUI.gameObject.SetActive(false);
        }
        if (image != null)
        {
            image.gameObject.SetActive(false);
        }
        noteIsActive = false;
        Cursor.lockState = CursorLockMode.Locked;
        playerMovement.SetCanMove(true);
        cameraController.enabled = true;
          playerInventory.SetCanUseInventory(true);
    }
}
