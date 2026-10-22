using UnityEngine;
using System.Collections;

public class LoadManager : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private GameObject loadingScene;
    [SerializeField] private GameObject sceneRoot;
    [SerializeField] private GameObject menuScene;
    [SerializeField] private GameObject gameScene;
    private GameObject currentScene = null;
    private void Start()
    {
        turnOffLoadingScene();
        LoadMenuScene();
    }
    public void LoadMenuScene()
    {
        StartCoroutine(LoadScene(menuScene));
    }
    public void LoadGameScene()
    {
        StartCoroutine(LoadScene(gameScene));
        GameManager.Instance.ResetCoins();
    }
    private IEnumerator LoadScene(GameObject scenePrefab)
    {
        turnOnLoadingScene();
        yield return new WaitForSecondsRealtime(0.5f);
        if (currentScene != null)
        {
            Destroy(currentScene);
        }
        currentScene = Instantiate(scenePrefab, sceneRoot.transform);
        Time.timeScale = 1f;
    }
    public void turnOnLoadingScene()
    {
        loadingScene.SetActive(true);
    }
    public void turnOffLoadingScene()
    {
        loadingScene.SetActive(false);
    }
}
