using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGenerator : MonoBehaviour
{
    [SerializeField] private List<GameObject> enemyPrefs;
    [SerializeField] private Vector3 centerPosition;
    [SerializeField] private float width;
    [SerializeField] private float height;
    [SerializeField] private float baseGeneratingInterval;
    [SerializeField] private float reduceGeneratingInterval;
    [SerializeField] private float minGeneratingInterval;

    private float currentGeneratingInterval;
    private bool isActive;
    private float timer;

    private void Start()
    {
        isActive = false;
        currentGeneratingInterval = baseGeneratingInterval;
        GamePhaseProcessor.instance.AddAction(GamePhaseProcessor.Playing, () => isActive = true);
        GamePhaseProcessor.instance.AddAction(GamePhaseProcessor.Finish, () => isActive = false);
    }

    private void Update()
    {
        if (isActive)
        {
            timer += Time.deltaTime;
            if (timer > currentGeneratingInterval)
            {
                currentGeneratingInterval = Mathf.Max(minGeneratingInterval, currentGeneratingInterval - reduceGeneratingInterval);
                timer = 0;
                Generate();
            }
        }
    }

    private void Generate()
    {
        GameObject enemyPref = enemyPrefs[Random.Range(0, enemyPrefs.Count)];
        float randomX = centerPosition.x + UnityEngine.Random.Range(-width, width) / 2f;
        float randomZ = centerPosition.z + UnityEngine.Random.Range(-height, height) / 2f;
        Vector3 generatePosition = new Vector3(randomX, centerPosition.y, randomZ);

        GameObject enemyOb = Instantiate(enemyPref, generatePosition, Quaternion.identity);
        enemyOb.transform.SetParent(transform);
        EnemyMovement enemyMovement = enemyOb.GetComponent<EnemyMovement>();
        enemyMovement.SetMove();
    }
}
