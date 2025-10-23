using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Locker : MonoBehaviour, IInteractable
{
    [SerializeField] Transform openLocker;
    [SerializeField] Transform closedLocker;
    bool isOpen = false;
    bool canInteractAgain = true;
    public bool CanInteractAgain()
    {
        return canInteractAgain;
    }

    public string GetInteractionName()
    {
        if (isOpen)
            return "Close";
        else
            return "Open";
    }

    public void StartInteraction()
    {
        AudioManager.Instance.PlayLockerSound(transform.position);
        if (isOpen)
        {
            closedLocker.gameObject.SetActive(true);
            openLocker.gameObject.SetActive(false);
            isOpen = !isOpen;
        }

        else
        {
            closedLocker.gameObject.SetActive(false);
            openLocker.gameObject.SetActive(true);
            isOpen = !isOpen;
        }
           
    }


}
