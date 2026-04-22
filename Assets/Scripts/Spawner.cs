using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject prefab;
    public float spawnRate = 1f;
    public float minHeight = -1f;
    public float maxHeight = 1f;

    
    private List<GameObject> pipePool = new List<GameObject>();

    private void OnEnable()
    {
        InvokeRepeating(nameof(Spawn), spawnRate, spawnRate);
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(Spawn));
    }

    private void Spawn()
    {
        GameObject pipe = null;

        
        for (int i = 0; i < pipePool.Count; i++)
        {
            if (!pipePool[i].activeInHierarchy)
            {
                pipe = pipePool[i];
                pipe.SetActive(true); 
                break;
            }
        }

        
        if (pipe == null)
        {
            pipe = Instantiate(prefab);
            pipePool.Add(pipe);
        }

        
        pipe.transform.position = transform.position;
        pipe.transform.position += Vector3.up * Random.Range(minHeight, maxHeight);
    }
}
