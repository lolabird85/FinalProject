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
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        CurrentScene = SceneManager.GetActiveScene();
        SceneNumber = CurrentScene.buildIndex;
        Debug.Log(CurrentScene.name);
        Debug.Log(SceneNumber);
    }

    public void ChangeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
        SceneNumber++;
        Debug.Log(CurrentScene.name);
        Debug.Log(SceneNumber);
    }
}
