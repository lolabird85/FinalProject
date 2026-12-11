using UnityEngine;

public class ThirdEnemy : BaseEnemy
{
    [SerializeField] private float _obstacleRange;
    private readonly float _sphereRadius = 0.75f;

    private GameObject _fireball;
    [SerializeField] private GameObject _fireballPrefab;

    private void Start()
    {
        IsAlive = true;
    }

    private void Update()
    {
        if (GameManager.Instance.State == Utilities.GameState.Play)
        {
            if (IsAlive)
            {
                Ray ray = new Ray(transform.position, transform.forward);
                if (Physics.SphereCast(ray, _sphereRadius, out RaycastHit hit, 100.0f))
                {
                    if (hit.transform.CompareTag("Player"))
                    {
                        if (!_fireball)
                        {
                            _fireball = Instantiate(_fireballPrefab,
                                transform.TransformPoint(Vector3.forward * _obstacleRange),
                                transform.rotation);
                            _fireball = Instantiate(_fireballPrefab,
                                transform.TransformPoint(Vector3.left * _obstacleRange),
                                transform.rotation);
                            _fireball = Instantiate(_fireballPrefab,
                                transform.TransformPoint(Vector3.right * _obstacleRange),
                                transform.rotation);
                            Destroy(_fireball, 4.0f);
                        }
                    }
                }
            }
        }
    }
}

