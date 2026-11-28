using UnityEngine;

public class BaseEnemy : MonoBehaviour
{
    private GameObject _player;
    [SerializeField] private float _speed;

    private bool _isAlive;
    public bool IsAlive
    {
        get => _isAlive;
        set => _isAlive = value;
    }
    
    void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        transform.LookAt(_player.transform);
        transform.Translate(Time.deltaTime * _speed * Vector3.forward);
    }
}
