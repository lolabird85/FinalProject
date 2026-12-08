using UnityEngine;

public class FirstEnemy : MonoBehaviour
{
    [SerializeField] private float _obstacleRange;
    private readonly float _sphereRadius = 0.75f;

    private bool _isAlive;

    public bool IsAlive
    {
        get => _isAlive;
        set => _isAlive = value;
    }

    private GameObject _fireball;
    [SerializeField] private GameObject _fireballPrefab;

    private void Start()
    {
        IsAlive = true;
        _obstacleRange = 3.0f;
    }

    private void Update()
    {
        if (GameManager.Instance.State == Utilities.GameState.Play)
        {
            if (IsAlive)
            {
                Ray ray = new Ray(transform.position, transform.forward);
                // Provide a ray AND radius to detect surrounding area
                if (Physics.SphereCast(ray, _sphereRadius, out RaycastHit hit, 100.0f))
                {
                    if (hit.transform.CompareTag("Player"))
                    {
                        if (!_fireball)
                        {
                            _fireball = Instantiate(_fireballPrefab,
                                transform.TransformPoint(Vector3.forward * _obstacleRange),
                                transform.rotation);
                            Destroy(_fireball, 5.0f);
                        }
                    }
                }
            }
        }
    }
}
