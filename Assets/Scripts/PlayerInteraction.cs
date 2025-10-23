using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI interactMessage;
    [SerializeField] Transform interactPoint;
    [SerializeField] float interactRadiusCheck;
    [SerializeField] LayerMask interactableMask;
    void Update()
    {
        if (Physics.Raycast(interactPoint.position, interactPoint.forward, out RaycastHit hitInfo, interactRadiusCheck, interactableMask))
        {
            if (hitInfo.collider.TryGetComponent(out IInteractable interactable))
                interactMessage.text = interactable.GetInteractionName();

        }
        else
            interactMessage.text = "";
        if (Input.GetKeyDown(KeyCode.E))
            Interact();
    }

    private void Interact()
    {
        if (Physics.Raycast(interactPoint.position, interactPoint.forward, out RaycastHit hitInfo, interactRadiusCheck, interactableMask))
        {
            if (hitInfo.collider.TryGetComponent(out IInteractable interactable))
            {
                if (interactable.CanInteractAgain())
                {
                    interactable.StartInteraction();
                }
            }
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(interactPoint.position, interactPoint.position + interactPoint.forward * interactRadiusCheck);
    }
}
