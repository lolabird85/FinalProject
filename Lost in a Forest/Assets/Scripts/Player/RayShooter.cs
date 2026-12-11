using System;
using UnityEngine;
using System.Collections;

public class RayShooter : MonoBehaviour
{
    private Camera _cam;
    [SerializeField] private GameObject _arrowPrefab;
    private GameObject _targetEnemy;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _arrowSound; 

    private void Start()
    {
        _cam = GetComponent<Camera>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        _targetEnemy = GameObject.FindGameObjectWithTag("Enemy");
        _audioSource = GetComponent<AudioSource>();
        _audioSource.clip = _arrowSound;
    }

    private void Update()
    {
        if (GameManager.Instance.State == Utilities.GameState.Play)
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
            if (Input.GetMouseButtonDown(0))
            {
                _audioSource.pitch = UnityEngine.Random.Range(1.0f, 1.4f);
                _audioSource.volume = 0.3f;
                _audioSource.PlayOneShot(_arrowSound);
                Vector3 point = new Vector3(_cam.pixelWidth * 0.5f, _cam.pixelHeight * 0.5f, 0.0f);

                Ray ray = _cam.ScreenPointToRay(point);

                RaycastHit hit;

                if (Physics.Raycast(ray, out hit))
                {
                    GameObject hitObj = hit.transform.gameObject;
                    StartCoroutine(ArrowHit(hit.point));
                    BaseEnemy baseEnemy = hitObj.GetComponent<BaseEnemy>();

                    if (baseEnemy)
                    {
                        StartCoroutine(baseEnemy.DeathRoutine());
                        GameManager.Instance.Score++;
                        GameManager.Instance.EnemyCount--;
                        Debug.Log(GameManager.Instance.EnemyCount);
                    }
                }
            }
        }
        else if (GameManager.Instance.State == Utilities.GameState.Pause)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    private void OnGUI()
    {
        // Size of the area where GUI will be rendered
        if (GameManager.Instance.State == Utilities.GameState.Play)
        {
            int size = 18;
            float posX = _cam.pixelWidth * 0.5f - size * 0.25f;
            float posY = _cam.pixelHeight * 0.5f - size * 0.5f;

            GUI.contentColor = Color.crimson;
            GUI.Label(new Rect(posX, posY, size, size), ":3");
        }
    }
    
    private IEnumerator ArrowHit(Vector3 position)
    {
        GameObject arrow = Instantiate(_arrowPrefab, position, Quaternion.LookRotation(-transform.forward));
        yield return new WaitForSeconds(3.0f);
        Destroy(arrow);
    }
}
