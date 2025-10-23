using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemCollectable : MonoBehaviour, IInteractable
{
    [SerializeField] GameObject item;
    bool canInteractAgain = true;
    public string GetInteractionName()
    {
        return "Pick";
    }
    public bool CanInteractAgain()
    {
        return canInteractAgain;
    }

    public void StartInteraction()
    {
        AudioManager.Instance.PlayTingSound(transform.position);
        PlayerInventory.Instance.AddGameObject(item);
        Destroy(gameObject);
    }
}
