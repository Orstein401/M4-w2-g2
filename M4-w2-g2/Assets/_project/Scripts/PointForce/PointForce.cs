using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointForce : MonoBehaviour
{

    [SerializeField] private float radius;
    [SerializeField] private Camera cam;
    [SerializeField] private float force;

    private void Awake()
    {
        cam = Camera.main;
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray mousePos = cam.ScreenPointToRay(Input.mousePosition);
            Physics.SphereCast(cam.transform.position, radius, mousePos.direction, out RaycastHit hitInfo);
            if (hitInfo.collider.attachedRigidbody != null)
            {
                Debug.Log("ha colpito");
                hitInfo.collider.attachedRigidbody.AddForceAtPosition(mousePos.direction*force,hitInfo.point);
            }
        }
    }
}
