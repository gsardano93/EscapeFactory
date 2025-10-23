using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NumericButton : MonoBehaviour
{
    [SerializeField] int number;
    NumericKeyboard numericKeyboard;
    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(()=>{ 
            numericKeyboard.InsertNumber(number);
            AudioManager.Instance.PlayBip(Camera.main.transform.position);
        });
    }
    public void SetNumericKeyboard(NumericKeyboard numericKeyboard)
    {
        this.numericKeyboard = numericKeyboard;
    }

}
