using System.Collections;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [Header("Prefab do spawnowania w locie")]
    public GameObject eagle;           
    [Header("Prefab do spawnowania na ziemii")]
    public GameObject dog;           
    [Header("Miejsce spawnu w powietrzu")]
    public Vector3 eagleSpawn = new Vector3(11.0f, 2.5f, 0f);     
    [Header("Miejsce spawnu na ziemii")]
    public Vector3 dogSpawn = new Vector3(11.0f, 0.0f, 0f);     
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

            float roll = Random.value; // 0.0 – 1.0
            float currentSpeed = baseSpeed + spawnedCount * speedIncrease;

            if (roll < 1f / 3f) // 1/3 szansy
            {
                GameObject newEagle = Instantiate(eagle, eagleSpawn, Quaternion.identity);

                EagleController eagleCtrl = newEagle.GetComponent<EagleController>();
                if (eagleCtrl != null)
                {
                    eagleCtrl.speed = currentSpeed;
                }
            }
            else // 2/3 szansy
            {
                GameObject newDog = Instantiate(dog, dogSpawn, Quaternion.identity);

                EagleController dogCtrl = newDog.GetComponent<EagleController>();
                if (dogCtrl != null)
                {
                    dogCtrl.speed = currentSpeed;
                }
            }

            spawnedCount++;
            float spawnInterval = Random.Range(1f, spawnIntervalMax);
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
