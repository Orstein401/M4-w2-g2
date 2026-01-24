using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.PackageManager;
using UnityEngine;

public class BulletHole : MonoBehaviour
{
    [SerializeField] private float radius;
    [SerializeField] private Camera cam;
    [SerializeField] private float force;

    [SerializeField] private GameObject holePrefab;
    [SerializeField] private float space = 0.0005f;

    [SerializeField] private float limitBounds = 0.4f;
    private void Awake()
    {
        cam = Camera.main;
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }
    public void Shoot()
    {
        Ray mousePos = cam.ScreenPointToRay(Input.mousePosition);
        Physics.SphereCast(cam.transform.position, radius, mousePos.direction, out RaycastHit hitInfo);
        if (hitInfo.collider.attachedRigidbody != null && hitInfo.collider != null)
        {
            hitInfo.collider.attachedRigidbody.AddForceAtPosition(mousePos.direction * force, hitInfo.point);
            SpawnHole(hitInfo.point, hitInfo);



        }
    }
    public void SpawnHole(Vector3 spawnPoint, RaycastHit parent)
    {
        spawnPoint.z -= space;
        GameObject hole = Instantiate(holePrefab, parent.transform);
        hole.transform.position = spawnPoint;

        Quaternion rotation = Quaternion.LookRotation(-parent.normal);
        hole.transform.rotation = rotation;

        if (HoleIn(hole.transform.localPosition, hole.transform.position, parent, out Vector3 offSet))
        {
            hole.transform.position = offSet;
            Debug.Log($"buco ora{hole.transform.position} spawnpoint {spawnPoint} offset {offSet}");
        }



        Destroy(hole, 100f);
    }

    public bool HoleIn(Vector3 posLocHole, Vector3 posWorldHole, RaycastHit parent, out Vector3 offSet)
    {
        Vector3 transformPoint = parent.transform.InverseTransformPoint(posWorldHole);
        if (transformPoint.x < 0)
        {
            Debug.Log("accade");
            if (posLocHole.y >= limitBounds || posLocHole.z >= limitBounds || posLocHole.y <= -limitBounds || posLocHole.z <= -limitBounds)
            {
                Debug.Log("sta fuori neg x");


                offSet = new Vector3(posLocHole.x, Mathf.Clamp(posLocHole.y, -limitBounds, limitBounds), Mathf.Clamp(posLocHole.z, -limitBounds, limitBounds));

                offSet = parent.transform.TransformPoint(offSet);

                return true;

            }
            else { Debug.Log("sta dentro"); }


        }
        if ( transformPoint.x > 0)
        {
            Debug.Log("accade");
            if (posLocHole.y >= limitBounds || posLocHole.z >= limitBounds || posLocHole.y <= -limitBounds || posLocHole.z <= -limitBounds)
            {
                Debug.Log("sta fuori neg x");


                offSet = new Vector3(posLocHole.x, Mathf.Clamp(posLocHole.y, -limitBounds, limitBounds), Mathf.Clamp(posLocHole.z, -limitBounds, limitBounds));

                offSet = parent.transform.TransformPoint(offSet);

                return true;

            }
            else { Debug.Log("sta dentro"); }


        }
        if (transformPoint.y < 0)
        {
            Debug.Log("accade");
            if (posLocHole.x >= limitBounds || posLocHole.z >= limitBounds || posLocHole.x <= -limitBounds || posLocHole.z <= -limitBounds)
            {
                Debug.Log("sta fuori y");


                offSet = new Vector3(Mathf.Clamp(posLocHole.x, -limitBounds, limitBounds), posLocHole.y, Mathf.Clamp(posLocHole.z, -limitBounds, limitBounds));

                offSet = parent.transform.TransformPoint(offSet);

                return true;

            }
            else { Debug.Log("sta dentro"); }


        }
        if ( transformPoint.y > 0)
        {
            Debug.Log("accade");
            if (posLocHole.x >= limitBounds || posLocHole.z >= limitBounds || posLocHole.x <= -limitBounds || posLocHole.z <= -limitBounds)
            {
                Debug.Log("sta fuori y");


                offSet = new Vector3(Mathf.Clamp(posLocHole.x, -limitBounds, limitBounds), posLocHole.y, Mathf.Clamp(posLocHole.z, -limitBounds, limitBounds));

                offSet = parent.transform.TransformPoint(offSet);

                return true;

            }
            else { Debug.Log("sta dentro"); }


        }
        if (transformPoint.z < 0)
        {
            Debug.Log("accade");
            if (posLocHole.x >= limitBounds || posLocHole.y >= limitBounds || posLocHole.x <= -limitBounds || posLocHole.y <= -limitBounds)
            {
                Debug.Log("sta fuori z");


                offSet = new Vector3(Mathf.Clamp(posLocHole.x, -limitBounds, limitBounds), Mathf.Clamp(posLocHole.y, -limitBounds, limitBounds), posLocHole.z);

                offSet = parent.transform.TransformPoint(offSet);

                return true;

            }
            else { Debug.Log("sta dentro"); }


        }
        if (transformPoint.z > 0)
        {
            Debug.Log("accade");
            if (posLocHole.x >= limitBounds || posLocHole.y >= limitBounds || posLocHole.x <= -limitBounds || posLocHole.y <= -limitBounds)
            {
                Debug.Log("sta fuori z");


                offSet = new Vector3(Mathf.Clamp(posLocHole.x, -limitBounds, limitBounds), Mathf.Clamp(posLocHole.y, -limitBounds, limitBounds), posLocHole.z);

                offSet = parent.transform.TransformPoint(offSet);

                return true;

            }
            else { Debug.Log("sta dentro"); }
        }

        offSet = Vector3.zero;
        return false;


    }
}

//Debug.Log(hitInfo.point + "punto");
//Debug.Log(h.bounds.size + "size");

//if (hitInfo.collider.bounds.Contains(h.bounds.size))
//{
//    Debug.Log("sta dentro");
//}



//if(hitInfo.collider.bounds.size.x>hitInfo.point.z + h.bounds.size.x)
//{

//}

//Vector3 sizeHole = hitInfo.collider.bounds.ClosestPoint(hitInfo.point);
//if (hitInfo.collider.bounds.Contains(hitInfo.point))
//{
//    Debug.Log("sta dentro");
//}


//      Debug.Log("zetta 1" + parent.transform.InverseTransformPoint(posWorldHole).z);
//Debug.Log("x" + parent.transform.InverseTransformPoint(posWorldHole).x);
//Debug.Log("y" + parent.transform.InverseTransformPoint(posWorldHole).y);

//Vector3 transformPoint = parent.transform.InverseTransformPoint(posWorldHole);

//if (transformPoint.z < 0)
//{
//    if (posLocHole.x <= limitBounds && posLocHole.y <= limitBounds && posLocHole.x >= -limitBounds && posLocHole.y >= -limitBounds)
//    {

//        Debug.Log("sta dentro neg z");
//        newPos = posLocHole * limitBounds;

//        return true;
//    }
//    else
//    {
//        Debug.Log(posLocHole);
//        Debug.Log("sta fuori neg z");
//        newPos = new Vector3(posLocHole.x - limitBounds, posLocHole.y - limitBounds, 0);

//        Debug.Log(posLocHole);
//        return false;


//    }
//}
//if (transformPoint.z > 0)
//{
//    if (posLocHole.x <= limitBounds && posLocHole.y <= limitBounds && posLocHole.x >= -limitBounds && posLocHole.y >= -limitBounds)
//    {
//        Debug.Log("sta dentro pos z ");
//        newPos = posLocHole * limitBounds;

//        return true;

//    }
//    else
//    {
//        Debug.Log(posLocHole);
//        Debug.Log("sta fuori neg z");
//        newPos = posLocHole * limitBounds;
//        newPos.z = 0;
//        Debug.Log(posLocHole);
//        return false;


//    }
//}


//if (transformPoint.x < 0)
//{
//    if (posLocHole.y <= limitBounds && posLocHole.z <= limitBounds && posLocHole.y >= -limitBounds && posLocHole.z >= -limitBounds)
//    {
//        Debug.Log("sta dentro neg x");
//        newPos = posLocHole * limitBounds;

//        return true;

//    }
//    else
//    {

//        return false;


//    }
//}
//if (transformPoint.x > 0)
//{
//    if (posLocHole.y <= limitBounds && posLocHole.z <= limitBounds && posLocHole.y >= -limitBounds && posLocHole.z >= -limitBounds)
//    {
//        Debug.Log("sta dentro pos x ");
//        newPos = posLocHole * limitBounds;

//        return true;

//    }
//    else
//    {
//        Debug.Log(posLocHole);
//        Debug.Log("sta fuori neg z");
//        newPos = posLocHole * limitBounds;
//        newPos.x = 0;
//        Debug.Log(posLocHole);
//        return false;


//    }
//}

//if (transformPoint.y < 0)
//{
//    if (posLocHole.x <= limitBounds && posLocHole.z <= limitBounds && posLocHole.x >= -limitBounds && posLocHole.z >= -limitBounds)
//    {
//        Debug.Log("sta dentro neg y");
//        newPos = posLocHole * limitBounds;

//        return true;

//    }
//    else
//    {
//        Debug.Log(posLocHole);
//        Debug.Log("sta fuori neg z");
//        newPos = posLocHole * limitBounds;
//        newPos.y = 0;
//        Debug.Log(posLocHole);
//        return false;


//    }
//}
//if (transformPoint.y > 0)
//{
//    if (posLocHole.x <= limitBounds && posLocHole.z <= limitBounds && posLocHole.x >= -limitBounds && posLocHole.z >= -limitBounds)
//    {
//        Debug.Log("sta dentro pos y");
//        newPos = posLocHole * limitBounds;

//        return true;

//    }
//    else
//    {
//        Debug.Log(posLocHole);
//        Debug.Log("sta fuori neg z");
//        newPos = posLocHole * limitBounds;
//        newPos.y = 0;
//        Debug.Log(posLocHole);
//        return false;


//    }
//}
//newPos = posLocHole * limitBounds;