using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class Instantio2D : MonoBehaviour
{
    [SerializeField] GameObject brickPrefab;
    
    [SerializeField] private float height;
    [SerializeField] private float width;
    [SerializeField] private float space;

    void Start()
    {
        for(int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                GameObject brick = Instantiate(brickPrefab,transform);
                brick.transform.position = new Vector3(transform.position.x+space*j,transform.position.y+space*i,transform.position.z);
            }
        }
    }

}
