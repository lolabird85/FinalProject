using UnityEngine;
using UnityEngine.SceneManagement;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float _speed;
    private Scene _scene;

    private void Start()
    {
        _scene = SceneManager.GetActiveScene();
        switch (_scene.name)
        {
            case "Playground":
                _speed = 4.0f;
                break;
            default:
                break;
        }
    }
    private void Update()
    {
        transform.Translate(_speed * Time.deltaTime * Vector3.forward);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene("GameOver");
            Debug.Log("Trigger successful!");
        }
    }
}
