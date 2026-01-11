using System.Collections;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [Header("Prefab do spawnowania")]
    public GameObject eagle;           
    [Header("Miejsce spawnu")]
    public Vector3 eagleSpawn = new Vector3(11.0f, 2.5f, 0f);     
    [Header("Ustawienia spawnu")]
    public float spawnIntervalMax = 3f;    
    public int maxSpawn = 0;           
    public Vector2 randomXRange = new Vector2(11, 0f); 
    private int spawnedCount = 0;
    public float baseSpeed = 3f;        
    public float speedIncrease = 0.5f;  

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            if (maxSpawn > 0 && spawnedCount >= maxSpawn)
                yield break;

            GameObject newEagle = Instantiate(eagle, eagleSpawn, Quaternion.identity);
            float currentSpeed = baseSpeed + spawnedCount * speedIncrease;

            EagleController eagleCtrl = newEagle.GetComponent<EagleController>();
            if (eagleCtrl != null)
            {
                eagleCtrl.speed = currentSpeed;
            }


            spawnedCount++;
            float spawnInterval = Random.Range(1, spawnIntervalMax);
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    public void Reset()
    {
        spawnedCount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
