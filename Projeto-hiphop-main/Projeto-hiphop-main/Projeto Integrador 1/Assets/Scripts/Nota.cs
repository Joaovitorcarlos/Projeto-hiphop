using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Nota : MonoBehaviour{
    public GameObject NotaPrefab;
    public float Radius;
    
    void Start()
    {
         StartCoroutine(SpawnObjects());
    }

    IEnumerator SpawnObjects()
    {
        while (true)
        {
            yield return new WaitForSeconds(3f);
            Vector3 randomPos =  Random.insideUnitCircle * Radius;
            Instantiate(NotaPrefab, transform.position + randomPos, Quaternion.identity);
        }
    }
    
}
