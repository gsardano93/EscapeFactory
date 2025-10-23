using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NumericKeyboard : MonoBehaviour, IInteractable
{
    [SerializeField] GameObject door;
    [SerializeField] Transform numericKeyboardUI;
    bool numericKeyboardIsActive = false;
    [SerializeField] string correctSequence;
    string insertedSequence;
    int i = 0;
    [SerializeField] int correctSequenceLength;
    [SerializeField] TextMeshProUGUI displayVisual;
    bool canInteractAgain = true;
    CameraController cameraController;
    PlayerMovement playerMovement;
    PlayerInventory playerInventory;
    [SerializeField] string interactionName;
    public string GetInteractionName()
    {
        if (!canInteractAgain)
            return "";
        else
            return interactionName;
    }
    void Awake()
    {
        playerMovement = FindObjectOfType<PlayerMovement>();
        cameraController = FindObjectOfType<CameraController>();
        playerInventory = FindObjectOfType<PlayerInventory>();
    }
    void Start()
    {
        Hide();
    }

    public void InsertNumber(int number)
    {
        if (i >= correctSequenceLength)
        {
            i = 0;
            insertedSequence = "";
            displayVisual.text = "";
        }
        string s = number.ToString();
        insertedSequence += s;
        displayVisual.text = insertedSequence;
        i++;
        if (i == correctSequenceLength)
        {
            CheckSequence();
        }
    }

    void CheckSequence()
    {
        if (insertedSequence == correctSequence)
        {
            door.GetComponent<Animator>().SetTrigger("Open");
            AudioManager.Instance.PlaySlidingDoor(door.transform.position);
            canInteractAgain = false;
            Hide();
        }
        else
        {
            AudioManager.Instance.PlayFailSound(transform.position);
        }

    }

    void Show()
    {
        Cursor.lockState = CursorLockMode.None;
        displayVisual.text = "";
        insertedSequence = "";
        numericKeyboardUI.gameObject.SetActive(true);
        numericKeyboardIsActive = true;
        playerMovement.SetCanMove(false);
        playerInventory.SetCanUseInventory(false);
        cameraController.enabled = false;
        i = 0;
        ConnectToButtons();
    }
    void Hide()
    {
        Cursor.lockState = CursorLockMode.Locked;
        displayVisual.text = "";
        i = 0;
        insertedSequence = "";
        numericKeyboardUI.gameObject.SetActive(false);
        numericKeyboardIsActive = false;
        playerMovement.SetCanMove(true);
         playerInventory.SetCanUseInventory(true);
        cameraController.enabled = true;
    }

    void ConnectToButtons()
    {
        NumericButton[] numericButtonArray = FindObjectsOfType<NumericButton>();
        foreach (NumericButton numericButton in numericButtonArray)
        {
            numericButton.SetNumericKeyboard(this);
        }
    }

    void IInteractable.StartInteraction()
    {
        if (!numericKeyboardIsActive)
        {
            Show();
        }
        else
        {
            Hide();
        }
    }

    bool IInteractable.CanInteractAgain()
    {
        return canInteractAgain;
    }
}
