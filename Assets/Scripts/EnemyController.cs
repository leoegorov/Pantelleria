using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyController : MonoBehaviour
{
    // rigidbody component
    Rigidbody2D rigidbody2d;

    // player name   //  TODO: next time use a prefab and add sprites to it for multiple npcs/objects
    public string playerAlexName = "PlayerAlex";
    public GameObject playerAlex;
    public GameObject coin;
    public int chanceToDropCoin = 20;

    public Texture2D cursorTexture;
    public CursorMode cursorMode = CursorMode.Auto;
    public Vector2 hotSpot = Vector2.zero;

    // gravity enabled
    public bool gravityEnabled = true;
    public float fallDuration = 2.0f;

    // speed
    public float speed = 1.5f;
    public float attackDistance = 5.0f;
    public int attackStrength = 1;

    // Start is called before the first frame update
    void Start()
    {
        // find Player gameobject
        playerAlex = GameObject.Find(playerAlexName);

        // append random number to own name
        gameObject.name += Random.Range(0, 100000).ToString();

        // get rigidbody component
        rigidbody2d = GetComponent<Rigidbody2D>();

        // stop falling after fallDuration seconds
        Invoke("StopFalling", fallDuration);
    }

    // Update is called once per frame
    void Update()
    {

        MoveEnemy();

        AttackPlayer();

        
    }

    void StopFalling()
    {
        // stop falling
        rigidbody2d.gravityScale = 0.0f;
        // Debug.Log("StopFalling() called");

        // stop moving
        rigidbody2d.velocity = new Vector2(0.0f, 0.0f);

    }

    void MoveEnemy() {
        if (rigidbody2d.gravityScale == 0.0f)   //  TODO: next time use a prefab and add sprites to it
        {
            // Get players position
            Vector3 playerPosition = GameObject.Find(playerAlexName).transform.position;

            // Get enemy position
            Vector3 enemyPosition = transform.position;

            // Get direction from enemy to player
            Vector3 direction = playerPosition - enemyPosition;

            // Normalize direction
            direction.Normalize();

            // Move enemy towards player
            transform.position = Vector3.MoveTowards(enemyPosition, playerPosition, speed * Time.deltaTime);
        }
    }

    void AttackPlayer() {
        // check if enemy is close to player
        if (Vector3.Distance(transform.position, GameObject.Find(playerAlexName).transform.position) < attackDistance)
        {
            Debug.Log("AttackPlayer() called");

            // call HurtPlayer(strength) on player
            GameObject.Find(playerAlexName).GetComponent<PlayerController>().HurtPlayer(attackStrength);
        }
    }

    void Damaged() {   
        // reset mouse cursor
        OnMouseExit();

        // chance to drop coin
        if (Random.Range(0, 100) < chanceToDropCoin)
        {
            // Instantiate coin
            Instantiate(coin, transform.position, Quaternion.identity);
        }

        // Destroy enemy
        Destroy(gameObject);
    }

    void DamagedKaboom() {   
        // Force field to all Enemies in range
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 20.0f);
        foreach (Collider2D collider in colliders)
        {
            // check if collider is an enemy
            if (collider.gameObject.tag == "Enemy")
            {
                // call Damaged() on enemy
                collider.gameObject.GetComponent<EnemyController>().Damaged();
            }
        }

        // reset mouse cursor
        OnMouseExit();

        // chance to drop coin
        if (Random.Range(0, 100) < chanceToDropCoin)
        {
            // Instantiate coin
            Instantiate(coin, transform.position, Quaternion.identity);
        }

        // Destroy enemy
        Destroy(gameObject);
    }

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
}
