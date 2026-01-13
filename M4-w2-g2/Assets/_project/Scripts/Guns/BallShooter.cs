using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallShooter : MonoBehaviour
{
    [SerializeField] ball ballPrefab;

    [SerializeField] private float radius;
    [SerializeField] private Camera cam;
  

    private void Awake()
    {
        cam = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("spara");
            Ray mousePos = cam.ScreenPointToRay(Input.mousePosition);
            Physics.SphereCast(cam.transform.position, radius, mousePos.direction, out RaycastHit hitInfo);
            if (hitInfo.collider != null)
            {
                if (hitInfo.collider.gameObject.CompareTag("Wall"))
                {
                    ShootBall(mousePos.direction);
                }
                else
                {
                    Debug.Log("lo hai mancato");
                }
            }
        }
    }

    public void ShootBall(Vector3 direction)
    {
        ball ball = Instantiate(ballPrefab);
        ball.transform.position = transform.position;
        ball.SetDir(direction);
    }
}
