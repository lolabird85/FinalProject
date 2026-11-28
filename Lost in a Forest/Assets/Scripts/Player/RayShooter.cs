using System;
using UnityEngine;
using System.Collections;

public class RayShooter : MonoBehaviour
{
    private Camera _cam;

    private void Start()
    {
        _cam = GetComponent<Camera>();
        // Lock cursor in center of screen and make invisible
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // private void Update()
    // {
    //     if (Input.GetMouseButtonDown(0))
    //     {
    //         //Very middle of the screen
    //         Vector3 point = new Vector3(_cam.pixelWidth * 0.5f, _cam.pixelHeight * 0.5f, 0.0f);
    //         
    //         // Give camera a point to create a ray (center of screen)
    //         Ray ray = _cam.ScreenPointToRay(point);
    //         
    //         // Data structure for information retrieved by ray
    //         RaycastHit hit;
    //         
    //         // out keyword: gives hit a value, updates variable (similar to ref)
    //         if (Physics.Raycast(ray, out hit))
    //         {
    //             GameObject hitObj = hit.transform.gameObject;
    //
    //             EnemyBehavior enemyBehavior = hitObj.GetComponent<EnemyBehavior>();
    //
    //             if (enemyBehavior)
    //             {
    //                 enemyBehavior.ReactToHit();
    //             }
    //             else
    //             {
    //                 // hit.point = point indicated by ray
    //                 StartCoroutine(SphereIndicator(hit.point));
    //             }
    //         }
    //     }
    // }

    private void OnGUI()
    {
        // Size of the area where GUI will be rendered
        int size = 18;
        
        float posX = _cam.pixelWidth * 0.5f - size * 0.25f;
        float posY = _cam.pixelHeight * 0.5f - size * 0.5f;

        GUI.contentColor = Color.crimson;
        GUI.Label(new Rect(posX, posY, size, size), ":3");
    }

    // position rn is arbitrary, will eventually become the hit point when called
    private IEnumerator SphereIndicator(Vector3 position)
    {
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.transform.position = position;
        yield return new WaitForSeconds(1.0f);
        Destroy(sphere);
    }
}
