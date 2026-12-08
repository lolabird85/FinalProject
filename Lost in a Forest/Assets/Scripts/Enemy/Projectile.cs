using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float _speed;

    private void Start()
    {
        _speed = 4.0f;
    }
    
    private void Update()
    {
        if (GameManager.Instance.State == Utilities.GameState.Play)
        {
            transform.Translate(_speed * Time.deltaTime * Vector3.forward);
        }
    }
}
