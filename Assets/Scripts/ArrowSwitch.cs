using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowSwitch : MonoBehaviour, IInteractable
{
    [SerializeField] Transform crossroad;
    bool canInteractAgain = true;
    [SerializeField] string interactionName;
    public string GetInteractionName()
    {
        return interactionName;
    }
    public bool CanInteractAgain()
    {
        return canInteractAgain;
    }

    public void StartInteraction()
    {
        transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        crossroad.eulerAngles = new Vector3(0, crossroad.eulerAngles.y + 180, 0);
        crossroad.GetComponent<ConveyorBelt>().UpdateDirection();
        AudioManager.Instance.PlaySwitch(transform.position);
    }

}
