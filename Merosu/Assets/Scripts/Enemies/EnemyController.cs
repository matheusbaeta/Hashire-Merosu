using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private float coolDownTimer = 3;
    private bool isAvailable = true;

    public GameObject enemy;

    void Update()
    {
        SpawnObstacle();
    }

    private IEnumerator StartCoolDown()
    {
        isAvailable = false;

        yield return new WaitForSeconds(coolDownTimer);

        isAvailable = true;
    }

    private void SpawnObstacle()
    {
        if (!isAvailable) return;

        GameObject spawnedObstacle = Instantiate(enemy, new Vector3(5, -2, 0), Quaternion.identity);

        Destroy(spawnedObstacle, 8);

        StartCoroutine(StartCoolDown());
    }
}
