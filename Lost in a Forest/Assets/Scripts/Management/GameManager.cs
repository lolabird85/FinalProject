using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    [Header("Audio")]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _hurtSound;
    [SerializeField] private AudioClip _heartSound;
    
    [Header("Enemy Spawn")]
    public GameObject[] Enemies = new GameObject[3];
    private GameObject _enemy;
    private GameObject _player;
    private float _spawnPosX;
    private float _spawnPosZ;
    private Vector3 _spawnPos;
    private bool _spawnEnemy;
    private Scene _scene;
    
    [Header("UI")]
    [SerializeField] private Canvas _pauseMenu;
    private Utilities.GameState _state;
    public Utilities.GameState State
    {
        get => _state;

        set
        {
            _state = value;
            _pauseMenu.enabled = State == Utilities.GameState.Pause;
        }
    }
    
    private int _health;
    public int Health
    {
        get => _health;
        set => _health = value;
    }
    
    public Image[] Hearts;

    [SerializeField] private TMP_Text _killCount;
    
    private int _score;
    public int Score
    {
        get => _score;
        set
        {
            _score = value;
            _killCount.SetText(Score.ToString());
        }
    }
    
    [Header("Win UI")]
    [SerializeField] private TMP_Text _healthNum;
    [SerializeField] private TMP_Text _scoreNum;
    [SerializeField] private TMP_Text _finalNum;
    [SerializeField] private Canvas _winCanvas;
    [SerializeField] private Canvas _scoreCanvas;
    
    private int _finalScore;

    [Header("Lose UI")] 
    [SerializeField] private Canvas _gameOverCanvas;
    [SerializeField] private TMP_Text _loserScore;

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
        _audioSource = GetComponent<AudioSource>();
        State = Utilities.GameState.Play;
        _scene = SceneManager.GetActiveScene();
        SceneManager.sceneLoaded += OnSceneLoaded;
        _player = GameObject.FindGameObjectWithTag("Player");
        Health = 0;
        foreach (Image heart in Hearts)
        {
            heart.enabled = false;
        }
        _winCanvas.enabled = false;
        _gameOverCanvas.enabled = false;
        // State = Utilities.GameState.Play;
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            State = State == Utilities.GameState.Play ?
                Utilities.GameState.Pause :
                Utilities.GameState.Play;
        }
        if (State == Utilities.GameState.Play)
        {
            switch (_scene.name)
            {
                case "Title":
                {
                    State = Utilities.GameState.Title;
                    break;
                }
                case "Playground":
                {
                    if (!_spawnEnemy)
                    {
                        StartCoroutine(EnemySpawn(0, 5));
                    }
                    break;
                }
                case "Cave":
                {
                    if (!_spawnEnemy)
                    {
                        StartCoroutine(EnemySpawn(1, 4));
                    }
                    break;
                }
                case "DeadForest":
                {
                    if (!_spawnEnemy)
                    {
                        StartCoroutine(EnemySpawn(2, 3.5f));
                    }
                    break;
                }
                case "GameOver":
                {
                    _gameOverCanvas.enabled = true;
                    _pauseMenu.enabled = false;
                    _scoreCanvas.enabled = false;
                    _loserScore.SetText(Score.ToString());
                    StopAllCoroutines();
                    break;
                }

                case "Safety":
                {
                    State = Utilities.GameState.Win;
                    _winCanvas.enabled = true;
                    _scoreCanvas.enabled = false;
                    StopAllCoroutines();
                    Health = Health * 2;
                    _healthNum.SetText(Health.ToString());
                    _scoreNum.SetText(Score.ToString());
                    _finalScore = Score + Health + 50;
                    _finalNum.SetText(_finalScore.ToString());
                    break;
                }
                
                default:
                    StopAllCoroutines();
                    break;
            }
        }
    }

    IEnumerator EnemySpawn(int enemyNumber, float spawnInterval)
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

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("Scene change " + scene.name);
        _scene = scene;
        _player = GameObject.FindGameObjectWithTag("Player");
        if (scene.name == "Playground")
        {
            State = Utilities.GameState.Play;
        }
    }
    
    public void GainHealth()
    {
        Health++;
        _audioSource.clip = _heartSound;
        _audioSource.volume = 0.9f;
        _audioSource.pitch = 1.25f;
        _audioSource.Play();
        for (int i = 0; i < Health; i++)
        {
            Hearts[i].enabled = true;
        }
    }

    public void LoseHealth()
    {
        Health--;
        _audioSource.clip = _hurtSound;
        _audioSource.pitch = Random.Range(0.9f, 1.1f);
        _audioSource.Play();
        if (Health >= 0 && Hearts[Health].enabled)
        {
            Hearts[Health].enabled = false;
        }
    }
}
