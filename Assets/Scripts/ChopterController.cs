using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Attach this script to a GameObject with a Collider, then mouse over the object to see your cursor change.
public class ChopterController : MonoBehaviour
{
    public Texture2D cursorTexture;
    public CursorMode cursorMode = CursorMode.Auto;
    public Vector2 hotSpot = Vector2.zero;

    public GameObject playerAlex;

    public float thresholdXPlayer = 15.0f;
    public float speed = 1.0f;
    public float thresholdReset = 1.0f;

    public float floatingHeight = 40.0f;

    private Vector2 direction;

    public GameObject enemySpawner;
    public int currentWave = 0;
    public bool startWave = true;
    public float timeBetweenWaves = 30.0f;
    private bool waveAllowed = true;

    // public Vector3 copterInitialPosition; // TODO: How to disable positioning in Player? then here

    void OnMouseEnter()
    {
        // find Player gameobject
        // playerAlex = GameObject.Find("PlayerAlex");
        playerAlex.GetComponent<PlayerController>().AimingAtEnemy();   // disable moving
        Cursor.SetCursor(cursorTexture, hotSpot, cursorMode);
    }

    void OnMouseExit()
    {
        // playerAlex = GameObject.Find("PlayerAlex");
        playerAlex.GetComponent<PlayerController>().NotAimingAtEnemy();   // enable moving
        // Pass 'null' to the texture parameter to use the default system cursor.
        Cursor.SetCursor(null, Vector2.zero, cursorMode);
    }

    void Start()
    {
        playerAlex = GameObject.Find("PlayerAlex");
        // copterInitialPosition = new Vector3(0.0f, 0.0f, 0.0f);
        direction = new Vector2(0, 0);
    }

    void Update()
    {
        // Q: How to get updated player position?
        // A: Use GameObject.Find("PlayerAlex").transform.position  // playerAlex.transform... is not working
        float deltaXPlayer = GameObject.Find("PlayerAlex").transform.position.x - transform.position.x;
        // bool movingRight = false;
        // bool movingLeft  = false;
        // Debug.Log("deltaXPlayer: " + deltaXPlayer + " thresholdXPlayer: " + thresholdXPlayer);

        if (deltaXPlayer >= thresholdXPlayer)
        {
            // Debug.Log("Moving copter right");
            // movingRight = true;
            // move to the right
            // transform.position = new Vector3(transform.position.x + speed, transform.position.y, transform.position.z);
            direction = new Vector2(1, 0);
        }
        else if (deltaXPlayer <= -thresholdXPlayer)
        {
            // Debug.Log("Moving copter left");
            // movingLeft = true;
            // move to the left
            // transform.position = new Vector3(transform.position.x - speed, transform.position.y, transform.position.z);
            direction = new Vector2(-1, 0);
        }

        else 
        {
            // Debug.Log("Resetting copter left right movement");
            // movingRight = false;
            // movingLeft  = false;
            direction = new Vector2(0, 0);
        }

        // unless transform.y smaller than floatingHeight , y of direction should be -1
        if (transform.position.y > floatingHeight)
        {
            direction = new Vector2(direction.x, -1);
        }
        else
        {
            direction = new Vector2(direction.x, 0);
        }

        // if transform y is approaching floatingHeight, WaveWithNEnemies() should be called
        if (transform.position.y < floatingHeight + 1.0f)
        {
            if (waveAllowed) {
                currentWave++;
                Debug.Log("currentWave: " + currentWave);
                startWave = true;
                waveAllowed = false;

                PrepareWave();
                Invoke("ResetWaveTimer", timeBetweenWaves);
            }
        }
    }

    void FixedUpdate() 
    {
        Vector2 position = GetComponent<Rigidbody2D>().position;
        position = position + direction * speed * Time.deltaTime;
        GetComponent<Rigidbody2D>().MovePosition(position);
    }

    void PrepareWave() {
        if (startWave == true){
            // n = random number between 1 and 10
            int n = Random.Range(1, 10);
            Debug.Log("WaveWithNEnemies(" + n + ") called");
            startWave = false;
            WaveWithNEnemies(n);
        }
    }

    void ResetWaveTimer() {
        waveAllowed = true;
    }

    void WaveWithNEnemies(int n)
    {
        // Debug.Log("calling SpawnEnemy() 10 times with 0.8 seconds delay");
        
        for (int i = 0; i < n; i++)
        {
            Invoke("ImmediateSpawnEnemy", i * 0.8f);
        }
        // Q: Where is Invoke() defined?
        // A: https://docs.unity3d.com/ScriptReference/MonoBehaviour.Invoke.html
    }

    void ImmediateSpawnEnemy()
    {
        enemySpawner.GetComponent<EnemySpawner>().SpawnEnemy();
    }

    void DamagedKaboom() {
        // reset mouse cursor
        OnMouseExit();

        // Win screen
        GameObject.Find("PlayerAlex").GetComponent<PlayerController>().Win();

        // Destroy enemy
        Destroy(gameObject);
    }
}
