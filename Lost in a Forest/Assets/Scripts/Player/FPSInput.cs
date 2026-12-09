using System;
using UnityEngine;
using UnityEngine.SceneManagement;
[RequireComponent(typeof(CharacterController))]
[AddComponentMenu("Control/FPS Input")]

public class FPSInput : MonoBehaviour
{
    [Header("Movement")] 
    [SerializeField, Range(1.0f, 20.0f)] private float _speed = 5.0f;
    [SerializeField] private float _gravity = -9.81f;
    private bool _isRunning = false;
    private AudioSource _source;
    [SerializeField] private AudioClip _heartSound;
    
    private CharacterController _controller;

    private void Start()
    {
        _controller = GetComponent<CharacterController>();
        _source = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (GameManager.Instance.State == Utilities.GameState.Play || GameManager.Instance.State == Utilities.GameState.Win)
        {
            if (Input.GetKeyDown(KeyCode.LeftShift))
            {
                _isRunning = !_isRunning;
            }

            if (_isRunning)
            {
                _speed = 10.0f;
            }
            else
            {
                _speed = 5.0f;
            }
            float deltaX = Input.GetAxis("Horizontal") * _speed;
            float deltaZ = Input.GetAxis("Vertical") * _speed;
        
            Vector3 movement = new(deltaX, 0.0f, deltaZ);
            movement = Vector3.ClampMagnitude(movement, _speed);
            movement.y = _gravity;
            movement *= Time.deltaTime;
            movement = transform.TransformDirection(movement);
        
            _controller.Move(movement);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("LoadNext"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            // SceneControl.Instance.TrackScene();
        }
        if (other.gameObject.CompareTag("Enemy"))
        {
            // GameManager.Instance.Health--;
            GameManager.Instance.LoseHealth();
            Debug.Log("Health: " + GameManager.Instance.Health);
            if (GameManager.Instance.Health < 0)
            {
                SceneManager.LoadScene("GameOver");
                Debug.Log("Trigger successful!");
            }
        }
        if (other.gameObject.CompareTag("Pickup"))
        {
            _source.clip = _heartSound;
            _source.volume = 0.9f;
            _source.pitch = 1.25f;
            _source.Play();
            Debug.Log("Playing heart");
        }
    }
}
