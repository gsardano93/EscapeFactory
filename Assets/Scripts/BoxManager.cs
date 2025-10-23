using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxManager : MonoBehaviour
{
    [SerializeField] GameObject door;
    [SerializeField] int scoreToOpenDoor;
    int score;
    [SerializeField] Transform spawnPoint;
    [SerializeField] Transform destroyPoint;
    [SerializeField] GameObject[] boxPrefabArray;
    [SerializeField] float radiusCheck;
    [SerializeField] LayerMask boxMask;
    [SerializeField] float timeToSpawn = 2f;

    void Start()
    {
        InvokeRepeating("SpawnBox", 0, timeToSpawn);
    }

    void Update()
    {
        if (Physics.Raycast(destroyPoint.position, Vector3.up, out RaycastHit hitInfo, radiusCheck, boxMask))
            if (hitInfo.collider.TryGetComponent(out Box box))
                Destroy(box.gameObject);
    }
    void SpawnBox()
    {
        if (score >= scoreToOpenDoor)
            return;
        int i = Random.Range(0, boxPrefabArray.Length);
        Instantiate(boxPrefabArray[i], spawnPoint.position, Quaternion.identity);
    }
    public void IncreaseScore()
    {
        score++;
        if (score >= scoreToOpenDoor)
            door.GetComponent<Animator>().SetTrigger("Open");
    }
    public void DecreaseScore()
    {
        if (score >= scoreToOpenDoor)
            return;
        if (score >= 0)
            score--;
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(destroyPoint.position, destroyPoint.position + Vector3.up * radiusCheck);
    }

}
