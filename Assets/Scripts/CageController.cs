using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CageController : MonoBehaviour
{
    bool isOpen = false;
    [SerializeField] GameObject cage;
    [SerializeField] CylinderOfCageController[] cylinderOfCageControllerArray;

    public void CheckSequence()
    {
        foreach (CylinderOfCageController cylinderOfCageController in cylinderOfCageControllerArray)
        {
            if (!cylinderOfCageController.HasCorrectCylinder())
            {
                return;
            }
        }
        if (!isOpen)
        {
            AudioManager.Instance.PlaySlidingDoor(transform.position);
            cage.GetComponent<Animator>().SetTrigger("Open");
            isOpen = true;
        }
    }
}
