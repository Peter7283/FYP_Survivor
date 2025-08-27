using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public void SceneChange(string name)
    {
        Time.timeScale = 1.0f;
        //SceneManager.LoadScene(name);
        StartCoroutine(LoadSceneCoroutine(name));
    }

    [SerializeField] private GameObject LoadingScreen;
    [SerializeField] private Image LoadingBarFill;

    IEnumerator LoadSceneCoroutine(string name)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(name);

        LoadingScreen.SetActive(true);

        while (!operation.isDone) {
            float progressValue = Mathf.Clamp01(operation.progress / 0.9f);
            LoadingBarFill.fillAmount = progressValue;

            yield return null;
        }
    }

    public void RestartScene()
    {
        Time.timeScale = 1.0f;
        //SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        StartCoroutine(LoadSceneCoroutine(SceneManager.GetActiveScene().name));
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
