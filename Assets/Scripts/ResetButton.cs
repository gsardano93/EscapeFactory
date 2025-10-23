using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetButton : MonoBehaviour, IInteractable
{
    [SerializeField] Animator fadeUIAnimator;
    private bool canInteractAgain = true;
    public bool CanInteractAgain()
    {
        return canInteractAgain;
    }

    public string GetInteractionName()
    {
        if (canInteractAgain == true)
            return "Reset";
        else
            return "";
    }

    public void StartInteraction()
    {
        canInteractAgain = false;
        StartCoroutine(ResetRoutine());
    }

    IEnumerator ResetRoutine()
    {
        fadeUIAnimator.SetTrigger("FadeOut");
        yield return new WaitForSeconds(2f);
        InsertableCylinder[] insertableCylinderArray = FindObjectsOfType<InsertableCylinder>();
        foreach (InsertableCylinder insertableCylinder in insertableCylinderArray)
        {
            insertableCylinder.ResetPosition();
        }
        fadeUIAnimator.SetTrigger("FadeIn");
        canInteractAgain = true;
    }
}
