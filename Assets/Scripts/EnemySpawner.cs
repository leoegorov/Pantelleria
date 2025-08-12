using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class EnemySpawner : MonoBehaviour
{
    SpriteRenderer spriteRenderer;

    public GameObject enemyPrefabContainer;
    public GameObject chopter;

    // public EnemyController enemyControllerScript;

    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

    }

    // Update is called once per frame
    void Update()
    {
        // if (Input.GetKeyDown(KeyCode.Space))   //  for testing only
        // {
        //     SpawnEnemy();
        // }
    }

    public void SpawnEnemy()
    {
        // Get the number of child GameObjects in the prefab
        int childCount = enemyPrefabContainer.transform.childCount;

        if (childCount > 0)
        {
            // Select a random index
            int index = Random.Range(0, childCount);

            // Get the child GameObject at the random index
            GameObject enemyPrefab = enemyPrefabContainer.transform.GetChild(index).gameObject;
            Debug.Log("enemyPrefab.name: " + enemyPrefab.name);

            // check if enemyPrefab has no Rigidbody2D component

            // if (enemyPrefab.GetComponent<Rigidbody2D>() != null)
            // {
            //     // Add Rigidbody2D component to the enemy prefab
            //     enemyPrefab.AddComponent<Rigidbody2D>();
            // }

            // Add EnemyController enemyControllerScript component to the enemy prefab   //  TODO: next time use a prefab and add sprites to it earlier
            // EnemyController is somehow found by magic
            // chatgpt: "If you want to make sure that the script is added only to a specific prefab, you need to do that by checking some property of the prefab (e.g., its name, tag, or some custom logic) to determine whether or not to add the script."
            // check if enemyPrefab has no EnemyController script

            // if (enemyPrefab.GetComponent<EnemyController>() != null)
            // {
            //     // add EnemyController script
            //     enemyPrefab.AddComponent<EnemyController>();
            // }

            // Get spawn position from the chopter
            Vector3 spawnPosition = chopter.transform.position;
            spawnPosition.z = 0.0f;

            // Randomize name of the enemy prefab   // DONE in EnemyController
            // enemyPrefab.name = "Enemy" + Random.Range(0, 100000);

            // Instantiate the enemy GameObject
            Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        }
    }

}
