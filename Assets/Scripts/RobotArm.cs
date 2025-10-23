using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotArm : MonoBehaviour
{
    Animator animator;
    [SerializeField] GameObject box;
    [SerializeField] Transform clawTransform;
    [SerializeField] bool[] fusibileActiveArray;
    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    
    public void SetFusibile(int i)
    {
        fusibileActiveArray[i] = true;
        CheckFusibiles();
    }
    public void CheckFusibiles()
    {
        foreach (bool fusibileActive in fusibileActiveArray)
        {
            if (!fusibileActive)
                return;
        }
        animator.SetTrigger("Grab");
    }

    void GrabObject()
    {
        box.transform.SetParent(clawTransform);
        box.GetComponent<Rigidbody>().useGravity = false;
    }

    void ReleaseObject()
    {
        box.transform.SetParent(null);
        box.GetComponent<Rigidbody>().useGravity = true;
    }
}
