using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pointer : MonoBehaviour
{

    void Start()
    {
        if (!GameManager.Instance.CursorIsActive())
            gameObject.SetActive(false);
    }


}
