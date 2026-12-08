using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleManager : MonoBehaviour
{
    // [SerializeField] private GameManager _gameManager;

    void Start()
    {
        // _gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        // if (_gameManager)
        // {
        //     Destroy(_gameManager);
        //     Debug.Log(_gameManager);
        // }
        // GameManager.Instance.State = Utilities.GameState.Title;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}
