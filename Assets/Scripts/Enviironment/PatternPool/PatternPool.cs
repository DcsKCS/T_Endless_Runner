using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class PatternPool : MonoBehaviour
{
    [Tooltip("Parent object used to store all pooled pattern instances.")]
    [SerializeField] private GameObject patternPoolObject;
    private PatternSettings patternSettings;
    private Pattern currentPattern;
    private bool hasSpawnedNext;

    private Dictionary<GameObject, Queue<GameObject>> pools =
        new Dictionary<GameObject, Queue<GameObject>>();

    private void Start()
    {
        patternSettings = GameManager.Instance.GetPatternSettings();
    }
    public IEnumerator InitializePool()
    {
        pools.Clear();

        foreach (GameObject prefab in patternSettings.patternPrefabs)
        {
            Queue<GameObject> patternQueue = new Queue<GameObject>();

            for (int i = 0; i < patternSettings.poolSizePerType; i++)
            {
                GameObject pattern = Instantiate(
                    prefab,
                    patternPoolObject.transform
                );

                pattern.SetActive(false);
                patternQueue.Enqueue(pattern);
                yield return null;
            }

            pools.Add(prefab, patternQueue);
        }
    }

    public GameObject GetRandomPattern()
    {
        if (patternSettings.patternPrefabs.Length == 0)
            return null;

        List<GameObject> availablePrefabs = new List<GameObject>();

        foreach (GameObject prefab in patternSettings.patternPrefabs)
        {
            if (!pools.ContainsKey(prefab))
                continue;

            foreach (GameObject pattern in pools[prefab])
            {
                if (!pattern.activeInHierarchy)
                {
                    availablePrefabs.Add(prefab);
                    break;
                }
            }
        }

        if (availablePrefabs.Count == 0)
            return null;

        GameObject selectedPrefab = availablePrefabs[
            Random.Range(0, availablePrefabs.Count)
        ];

        foreach (GameObject pattern in pools[selectedPrefab])
        {
            if (!pattern.activeInHierarchy)
                return pattern;
        }

        return null;
    }


    private void Update()
    {
        if (currentPattern == null)
            return;

        if (!hasSpawnedNext &&
            currentPattern.GetEndPoint().position.x <= patternSettings.spawnTriggerX)
        {
            SpawnNextPattern();
        }
    }

    public void SpawnFirstPattern()
    {
        GameObject patternObject = GetRandomPattern();

        if (patternObject == null)
            return;

        Vector3 offset =
            new Vector3(
                patternSettings.firstSpawnX,
                0f,
                0f
            );

        patternObject.transform.position += offset;
        Pattern pattern = patternObject.GetComponent<Pattern>();
        patternObject.SetActive(true);
        currentPattern = pattern;
        hasSpawnedNext = false;
    }

    private void SpawnNextPattern()
    {
        GameObject patternObject = GetRandomPattern();

        if (patternObject == null)
            return;

        Pattern nextPattern = patternObject.GetComponent<Pattern>();

        float targetStartX =
            currentPattern.GetEndPoint().position.x + patternSettings.patternGap;

        patternObject.SetActive(true);

        patternObject.transform.position += new Vector3(
            targetStartX - nextPattern.GetStartPoint().position.x,
            0f,
            0f
        );

        currentPattern = nextPattern;

        hasSpawnedNext = false;
    }
}