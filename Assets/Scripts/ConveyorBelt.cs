using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConveyorBelt : MonoBehaviour
{
    [SerializeField] float forceApplied = 10f;
    [SerializeField] bool isNinetyDegrees;
    Vector3 moveBoxDir;
    float x;
    float z;
    void Awake()
    {
        if (!isNinetyDegrees)
        {
            z = transform.position.z;
        }
        else
        {
            x = transform.position.x;
        }
        moveBoxDir = transform.right * forceApplied;
    }

    public void UpdateDirection()
    {
         moveBoxDir = transform.right * forceApplied;
    }


    void OnTriggerStay(Collider other)
    {

        if (other.TryGetComponent(out Box box))
        {
            if(!isNinetyDegrees)
            {
                box.SetZTransform(z);
                box.MoveOnConveyor(moveBoxDir);
            }
            else
            {
                box.SetXTransform(x);
                box.MoveOnConveyor(moveBoxDir);
            }

        }
    }

}
