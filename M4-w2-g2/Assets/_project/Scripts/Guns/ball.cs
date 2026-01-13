using System.Collections;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using UnityEngine;
using UnityEngine.Rendering;

public class ball : MonoBehaviour
{
    [SerializeField] private float force;
    private Rigidbody rb;
    private Vector3 dir;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    private void Start()
    {
        Destroy(gameObject, 5f);
    }
    private void Update()
    {
        rb.AddForce(dir*force,ForceMode.Force);
    }

    public void SetDir(Vector3 dir)
    {
        this.dir = dir;
    }
}
