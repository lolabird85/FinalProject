using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneControl : MonoBehaviour
{
    public static SceneControl Instance;
    public Scene CurrentScene;
    public int SceneNumber;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Debug.Log(SceneNumber);
        // SceneManager.sceneLoaded += OnSceneLoaded;
        CurrentScene = SceneManager.GetActiveScene();
        SceneNumber = CurrentScene.buildIndex;
        Debug.Log(CurrentScene.name);
        Debug.Log(SceneNumber);
    }

    // void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    // {
    //     SceneNumber += scene.buildIndex;
    //     Debug.Log(SceneNumber);
    // }
    
    public void ChangeScene(int index)
    {
        SceneManager.LoadScene(index);
        Debug.Log(CurrentScene.name);
        // Debug.Log(SceneNumber);
    }
}
