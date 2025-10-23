using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DelivererCover : MonoBehaviour
{
    [SerializeField] BoxManager boxManager;
    [SerializeField] float radiusCheck;
    [SerializeField] LayerMask boxMask;
    public enum SymbolDeliverer
    {
        Cross,
        Circle,
        Plus
    }
    [SerializeField] SymbolDeliverer symbol;
    void Update()
    {

        if (Physics.Raycast(transform.position, Vector3.up, out RaycastHit hitInfo, radiusCheck, boxMask))
        {
            if (hitInfo.collider.TryGetComponent(out Box box))
            {
                if ((int)box.GetSymbol() == (int)symbol)
                {
                    Destroy(box.gameObject);
                    if (boxManager != null)
                        boxManager.IncreaseScore();
                }
                else
                {
                    Destroy(box.gameObject);
                    if (boxManager != null)
                        boxManager.DecreaseScore();
                }

            }
        }

    }
    private void OnDrawGizmos()
    {

        Gizmos.DrawLine(transform.position, transform.position + Vector3.up * radiusCheck);

    }
}
