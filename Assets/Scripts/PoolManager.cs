using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{

    public static PoolManager instance; 


    public GameObject prefab; 

    
    private List<GameObject> pipePool = new List<GameObject>(); 

    private void Awake()
    {

        if (instance == null)
        {
            instance = this;
        }
    }

    
    public GameObject GetPipe()
    {
        
        for (int i = 0; i < pipePool.Count; i++)
        {
            
            if (!pipePool[i].activeInHierarchy)
            {
                
                pipePool[i].SetActive(true);
                return pipePool[i]; 
            }
        }

        
        GameObject newPipe = Instantiate(prefab);
        
        
        pipePool.Add(newPipe);
        
        
        return newPipe;
    }
}