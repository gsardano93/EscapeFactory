using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FusibileHolder : MonoBehaviour,ILock
{
    [SerializeField] string keyName;
    [SerializeField] Transform fusibileVisual;
    [SerializeField] RobotArm robotArm;
    [SerializeField] int index;
    public string GetName()
    {
        return keyName;
    }

    public void UnlockDevice()
    {
        fusibileVisual.gameObject.SetActive(true);
        AudioManager.Instance.PlayTlac(transform.position);
        robotArm.SetFusibile(index);
    }

   
}
