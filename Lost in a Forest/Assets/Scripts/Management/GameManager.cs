using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using Random = UnityEngine.Random;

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
    public int EnemyCount;
    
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
    
    [SerializeField] private TMP_Text _timeDisplay;
    private float _totalTime = 240;
    public float TotalTime
    {
        get => _totalTime;
        set
        {
            _totalTime = value;
            float minutes = Mathf.Floor(_totalTime / 60);
            float seconds = Mathf.Floor(_totalTime % 60);
            _timeDisplay.text = String.Format("{0:0}:{1:00}", minutes, seconds);
        }
    }
    
    [Header("Win UI")]
    [SerializeField] private TMP_Text _healthNum;
    [SerializeField] private TMP_Text _scoreNum;
    [SerializeField] private TMP_Text _finalNum;
    [SerializeField] private Canvas _winCanvas;
    [SerializeField] private Canvas _scoreCanvas;
    [SerializeField] private TMP_Text _timeNum;
    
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
            if (TotalTime > 0)
            {
                TotalTime -= Time.deltaTime;
            }
            else
            {
                SceneManager.LoadScene("GameOver");
            }

            switch (_scene.name)
            {
                case "Title":
                {
                    State = Utilities.GameState.Title;
                    _scoreCanvas.enabled = false;
                    break;
                }
                case "Playground":
                {
                    _scoreCanvas.enabled = true;
                    if (!_spawnEnemy && EnemyCount <= 10)
                    {
                        StartCoroutine(EnemySpawn(0, 3.7f));
                    }
                    break;
                }
                case "Cave":
                {
                    if (!_spawnEnemy && EnemyCount <= 10)
                    {
                        StartCoroutine(EnemySpawn(1, 3.5f));
                    }
                    break;
                }
                case "DeadForest":
                {
                    if (!_spawnEnemy)
                    {
                        StartCoroutine(EnemySpawn(2, 3.2f));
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
                    int intTotal = (int)TotalTime;
                    intTotal = intTotal / 4;
                    _timeNum.SetText(intTotal.ToString());
                    _finalScore = Score + Health + 50 + intTotal;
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
        _spawnPosX = Random.Range(_player.transform.position.x - 4.0f, _player.transform.position.x + 4.0f);
        _spawnPosZ = Random.Range(_player.transform.position.z - 13.0f, _player.transform.position.z - 10.0f);
        _spawnPos =  new Vector3(_spawnPosX, 3.0f, _spawnPosZ);
        Debug.Log("In coroutine");
        _enemy = Instantiate(Enemies[enemyNumber], _spawnPos, Quaternion.identity);
        EnemyCount++;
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
