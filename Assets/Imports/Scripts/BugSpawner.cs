using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BugSpawner : MonoBehaviour
{
    [SerializeField] private Bug bugPrefab;


    private void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            Bug newBug = Instantiate(bugPrefab);
            
            newBug.transform.position = new Vector2(Random.Range(-5f,5f), Random.Range(-5f,5f)); 
        }
    }
}
