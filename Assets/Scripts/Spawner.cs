using UnityEngine;

public class Spawner : MonoBehaviour
{

    public float spawnRate = 1f; 
    
    
    public float minHeight = -1f; 
    public float maxHeight = 1f; 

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
        
        GameObject pipe = PoolManager.instance.GetPipe();

        
        pipe.transform.position = transform.position;
        
        
        pipe.transform.position += Vector3.up * Random.Range(minHeight, maxHeight);
    }
}