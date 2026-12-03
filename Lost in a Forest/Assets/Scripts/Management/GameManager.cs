using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    [Header("Enemy Spawn")]
    public GameObject[] Enemies = new GameObject[3];
    private GameObject _enemy;
    private GameObject _player;
    private float _spawnPosX;
    private float _spawnPosZ;
    private Vector3 _spawnPos;
    private bool _spawnEnemy;
    private Scene _scene;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("New instance initialized...");
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            Debug.Log("Duplicate instance found and deleted...");
        }
    }
    
    void Start()
    {
        _scene = SceneManager.GetActiveScene();
        _player = GameObject.FindGameObjectWithTag("Player");
    }
    
    void Update()
    {
        switch (_scene.buildIndex)
        {
            case 1:
            {
                if (!_spawnEnemy)
                {
                    StartCoroutine(EnemySpawn(0, 5));
                }
                break;
            }
            case 2:
            {
                if (!_spawnEnemy)
                {
                    StartCoroutine(EnemySpawn(1, 4));
                }
                break;
            }
            case 3:
            {
                if (!_spawnEnemy)
                {
                    StartCoroutine(EnemySpawn(2, 3));
                }
                break;
            }
            case 4:
            {
                StopAllCoroutines();
                break;
            }
            default:
                Debug.Log("Default");
                StopAllCoroutines();
                break;
        }
    }

    IEnumerator EnemySpawn(int enemyNumber, int spawnInterval)
    {
        _spawnEnemy = true;
        _spawnPosX = Random.Range(_player.transform.position.x - 5.0f, _player.transform.position.x + 5.0f);
        _spawnPosZ = Random.Range(_player.transform.position.z - 30.0f, _player.transform.position.z - 10.0f);
        _spawnPos =  new Vector3(_spawnPosX, 3.0f, _spawnPosZ);
        Debug.Log("In coroutine");
        _enemy = Instantiate(Enemies[enemyNumber], _spawnPos, Quaternion.identity);
        yield return new WaitForSeconds(spawnInterval);
        Debug.Log("Spawn complete");
        _spawnEnemy = false;
    }
}
