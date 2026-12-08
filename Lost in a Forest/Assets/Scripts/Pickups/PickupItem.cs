using UnityEngine;

public class PickupItem : MonoBehaviour
{
    [SerializeField, Range(10.0f, 50.0f)] private float _rotateSpeed;
    
    void Update()
    {
        transform.Rotate(0.0f, _rotateSpeed * Time.deltaTime, 0.0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("Hewwo");
            GameManager.Instance.GainHealth();
            Destroy(gameObject);
        }
    }
}
