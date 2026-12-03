using System;
using UnityEngine;
using System.Collections;

public class RayShooter : MonoBehaviour
{
    private Camera _cam;
    [SerializeField] private GameObject _arrowPrefab;
    private GameObject _targetEnemy;

    private void Start()
    {
        _cam = GetComponent<Camera>();
        // Lock cursor in center of screen and make invisible
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        _targetEnemy = GameObject.FindGameObjectWithTag("Enemy");
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            //Very middle of the screen
            Vector3 point = new Vector3(_cam.pixelWidth * 0.5f, _cam.pixelHeight * 0.5f, 0.0f);
            
            // Give camera a point to create a ray (center of screen)
            Ray ray = _cam.ScreenPointToRay(point);
            
            // Data structure for information retrieved by ray
            RaycastHit hit;
            
            // out keyword: gives hit a value, updates variable (similar to ref)
            if (Physics.Raycast(ray, out hit))
            {
                GameObject hitObj = hit.transform.gameObject;
                StartCoroutine(ArrowHit(hit.point));
                BaseEnemy baseEnemy = hitObj.GetComponent<BaseEnemy>();

                if (baseEnemy)
                {
                    StartCoroutine(baseEnemy.DeathRoutine());
                }

            }
        }
    }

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
    private IEnumerator ArrowHit(Vector3 position)
    {
        GameObject arrow = Instantiate(_arrowPrefab, position, Quaternion.LookRotation(-transform.forward));
        yield return new WaitForSeconds(3.0f);
        Destroy(arrow);
    }
}
