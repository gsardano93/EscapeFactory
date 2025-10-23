using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CylinderOfCageController : MonoBehaviour
{
    public enum Color
    {
        Blue,
        Red,
        Green
    }
    public enum Shape
    {
        Pentagon,
        Arrow,
        Heart
    }
    [SerializeField] Color color;
    [SerializeField] Shape shape;

    bool hasInteractableCylinder = false;
    bool hasCorrectCylinder;
    CageController cageController;
    void Awake()
    {
        cageController = FindObjectOfType<CageController>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasInteractableCylinder)
            return;
        if (other.GetComponent<InsertableCylinder>() != null)
        {
            hasInteractableCylinder = true;
            Debug.Log("detected");
            other.GetComponent<BoxCollider>().isTrigger = true;
            InsertableCylinder insertableCylinder = other.GetComponent<InsertableCylinder>();
            AudioManager.Instance.PlayTlac(transform.position);
            insertableCylinder.SetIsPicked(false);
            insertableCylinder.transform.position = new Vector3(transform.position.x + 0.3f, transform.position.y, transform.position.z);
            insertableCylinder.transform.eulerAngles = new Vector3(0, 0, 90);
            insertableCylinder.SetCylinderOfCageController(this);
            if ((int)shape == (int)insertableCylinder.GetShape() && (int)color == (int)insertableCylinder.GetColor())
                hasCorrectCylinder = true;
            cageController.CheckSequence();
        }
    }

  

    public bool HasCorrectCylinder()
    {
        return hasCorrectCylinder;
    }
    public void SetHasInteractableCylinder(bool hasInteractableCylinder)
    {
        this.hasInteractableCylinder = hasInteractableCylinder;
    }
}
