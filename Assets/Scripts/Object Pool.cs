using System.Collections.Generic;
using UnityEngine;

public class ObjectPool
{
    private GameObject prefab;
    private List<GameObject> availableObjects;
    
    public ObjectPool(GameObject prefab, int initialSize)
    {
        this.prefab = prefab;
        availableObjects = new List<GameObject>();
        
        // Create initial pool
        for (int i = 0; i < initialSize; i++)
        {
            GameObject obj = GameObject.Instantiate(prefab);
            obj.SetActive(false);
            availableObjects.Add(obj);
        }
    }
    
        public GameObject Get()
        {   
        for (int i = 0; i < availableObjects.Count; i++)
        {
            // Check if the object is null (safety for scene changes)
            if (availableObjects[i] == null) continue;

            if (!availableObjects[i].activeInHierarchy)
            {
                availableObjects[i].SetActive(true);
                // PROOF OF REUSE:
                Debug.Log("<color=green>POOL: Reactivating existing coin from pool.</color>");
                return availableObjects[i];
            }
        }

        // If we get here, the pool was empty or it's the first time
        GameObject newObj = GameObject.Instantiate(prefab);
        availableObjects.Add(newObj);
        
        // PROOF OF CREATION:
        Debug.Log("<color=yellow>POOL: Instantiating NEW coin (Pool growing).</color>");
        
        return newObj;
    }
        
    public void Return(GameObject obj)
    {
        obj.SetActive(false);
    }
}