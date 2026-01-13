using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speedRotation;
    [SerializeField] private float speed=5;

    private float h;
    private float v;

    Quaternion angleRotation;

    private Rigidbody _rb;

    private void Awake()
    {
        _rb= GetComponent<Rigidbody>();
    }

    private void Update()
    {
        h = Input.GetAxis("Horizontal");
        v = Input.GetAxis("Vertical");

        
    }

    private void FixedUpdate()
    {
        angleRotation = Quaternion.Euler(Vector3.up * (h * speedRotation * Time.deltaTime));
        _rb.MoveRotation(_rb.rotation*angleRotation);
        _rb.MovePosition(_rb.position+transform.forward*(v * speed*Time.deltaTime));
    }
}
