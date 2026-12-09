using UnityEngine;
using System.Collections;

public class BaseEnemy : MonoBehaviour
{
    private GameObject _player;
    [SerializeField] private float _speed;
    private MeshRenderer _mr;
    private AudioSource _source;

    private bool _isAlive;
    public bool IsAlive
    {
        get => _isAlive;
        set => _isAlive = value;
    }
    
    void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player");
        IsAlive = true;
        _mr = GetComponent<MeshRenderer>();
        _source = GetComponent<AudioSource>();
    }

    void Update()
    {
        _source.enabled = GameManager.Instance.State == Utilities.GameState.Play;
        if (GameManager.Instance.State == Utilities.GameState.Play)
        {
            if (_isAlive)
            {
                transform.LookAt(_player.transform);
                transform.Translate(Time.deltaTime * _speed * Vector3.forward);
            }
        }
    }

    public IEnumerator DeathRoutine()
    {
        IsAlive = false;
        _mr.material.color = Color.aquamarine;
        yield return new WaitForSeconds(1.0f);
        Destroy(this.gameObject);
    }
}
