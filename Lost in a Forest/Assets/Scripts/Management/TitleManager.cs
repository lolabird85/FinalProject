using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class TitleManager : MonoBehaviour
{
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private float _transitionTime = 2.0f;
    private bool _inRoutine;
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }

        if (!_inRoutine)
        {
            StartCoroutine(ColorTransition());
        }
    }

    private IEnumerator ColorTransition()
    {
        _inRoutine = true;
        float elapsedTime = 0.0f;
        Color originalColor = Color.aquamarine;
        Color newColor = Color.indigo;
        while (elapsedTime < _transitionTime)
        {
            _titleText.color = Color.Lerp(originalColor, newColor, elapsedTime / _transitionTime);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        _titleText.color = newColor;
        _inRoutine = false;
    }
}
