using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoundBarrelDevice : MonoBehaviour
{
    // 0 = Rosso
    //60 = Nero
    //120 = Blu
    //-180 = grigio
    //-120 = Giallo
    //-60 = Verde
    public enum ColorBarrell
    {
        Verde,
        Rosso,
        Nero,
        Blu,
        Grigio,
        Giallo,

    }
    [SerializeField] ColorBarrell[] colorBarrellArray = new ColorBarrell[3];
    [SerializeField] GameObject door;

    [SerializeField] RoundBarrell[] roundBarrellArray;


    [SerializeField] bool[] lockArray;

    public void CheckSequence()
    {
       
        for (int i = 0; i < roundBarrellArray.Length; i++)
        {
            if ((int)roundBarrellArray[i].GetColorBarrell() == (int)colorBarrellArray[i])
                lockArray[i] = true;
            else
                lockArray[i] = false;

        }
        if (lockArray[0] && lockArray[1] && lockArray[2])
            door.GetComponent<Animator>().SetTrigger("Open");
    }
}
