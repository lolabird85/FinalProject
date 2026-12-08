using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class Buttons : MonoBehaviour
{
    public Button Continue, Controls, Quit;
    [SerializeField] private Scene _titleScene;
    [SerializeField] private TMP_Text _controlText;
    
    void Start()
    {
        Continue.onClick.AddListener(ContinueButton);
        Controls.onClick.AddListener(DisplayControls);
        // Restart.onClick.AddListener(RestartButton);
        Quit.onClick.AddListener(QuitButton);
        _controlText.enabled = false;
    }

    void ContinueButton()
    {
        GameManager.Instance.State = Utilities.GameState.Play;
    }

    void DisplayControls()
    {
        _controlText.enabled = _controlText.enabled = !_controlText.enabled;
    }

    // void RestartButton()
    // {
    //     _sceneControl.TitleScene();
    // }

    void QuitButton()
    {
        Application.Quit();
        Debug.Log("Quit");
    }
}