using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    [SerializeField] GameObject enemy;
    [SerializeField] Transform[] spawnPoints;
    [SerializeField] TextMeshProUGUI waveText;
    [SerializeField] TextMeshProUGUI enemyText;

    List<GameObject> activeEnemies = new List<GameObject>();

    [SerializeField] int numberOfWaves = 1;
    [SerializeField] int enemiesPerWave = 5;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        StartCoroutine(SpwanNewEnemy());

        waveText.text = $"{numberOfWaves}/3";
        enemyText.text = $"{enemiesPerWave}/5";

    }

    public void RemoveEnemyFromList(GameObject enemy)
    {
        if (activeEnemies.Contains(enemy))
        {
            activeEnemies.Remove(enemy);
            enemyText.text = $"{activeEnemies.Count}/{enemiesPerWave}";

            if (activeEnemies.Count == 0)
            {
                if (numberOfWaves == 3 && HouseManager.Instance.HouseHealth.CurrentHealth > 0)
                {
                    GameManager.Instance.GameWin();
                }
                else
                {
                    numberOfWaves++;
                    enemiesPerWave += 5;
                    waveText.text = $"{numberOfWaves}/3";
                    enemyText.text = $"{enemiesPerWave}/{enemiesPerWave}";

                    StartCoroutine(SpwanNewEnemy());
                }
            }
        }
    }

    IEnumerator SpwanNewEnemy()
    {
        yield return new WaitForSeconds(3f);


        WaitForSeconds waitForSeconds = new WaitForSeconds(.5f);

        int enemyPerWave = this.enemiesPerWave;

        yield return waitForSeconds;

        while (enemyPerWave > 0)
        {
            SpawnEnemy();
            enemyPerWave--;
            yield return waitForSeconds;
        }
    }

    public void SpawnEnemy()
    {
        int randomIndex = Random.Range(0, spawnPoints.Length);
        GameObject newEnemy = Instantiate(enemy, spawnPoints[randomIndex].position, Quaternion.identity);
        activeEnemies.Add(newEnemy);
    }

}
