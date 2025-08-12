using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
// using SoundtrackManager;

// TODO: Move all functions that are not related to PlayerController to a new script 
// called (GameManager) / (Controller) / Director and import it in every script that needs it

public class PlayerController : MonoBehaviour
{
    // Components
    SpriteRenderer spriteRenderer;
    Rigidbody2D rigidbody2D;
    Animator animator;
    Vector2 lookDirection = new Vector2(1, 0);   // default direction
    
    // UI screens
    public GameObject uIGameStart;
    public GameObject gameOverScreen;
    public GameObject winScreen;

    // Audio
    public GameObject soundtrackManager;

    // Exposed variables
    public float speed = 5.0f;
    public float moveVelocityThreshold = 5.0f;
    public int wealth = 0;
    public TMP_Text wealthIndicator;
    public int shotgunPrice = 3;
    public int rpgPrice = 20;
    public int health = 1;
    public bool invincible = false;
    public float mouseAngleAimOffset = 170.0f;
    public LayerMask enemyLayerMask;
    public LayerMask copterLayerMask;

    // Private variables
    float horizontal;
    float vertical;
    Vector2 move;

    bool mouseTargetFollowing;
    Vector3 mouseTarget;
    float travelTime;

    bool isWalking = false;
    public ParticleSystem walkingDust;

    private bool copterCalled = false;
    public GameObject copterPrefab;
    public Vector3 copterInitialPosition;

    // public GameObject shotgun;
    // public GameObject rpg;
    // public GameObject rocket;
    public bool hasShotgun = false;
    public bool hasRPG = false;
    public bool shotgunEquipped = false;
    public bool rpgEquipped = false;

    // overwritten by enemy
    private bool aimingAtEnemy = false;


    // Start is called before the first frame update
    void Start()
    {
        // Add sprite renderer component
        spriteRenderer = GetComponent<SpriteRenderer>();
        // Add physics component
        rigidbody2D = GetComponent<Rigidbody2D>();
        // Add animator component
        animator = GetComponent<Animator>();

        // Set mouse target to current position
        mouseTargetFollowing = true;
        mouseTarget = transform.position;
        travelTime = 0.0f;

        // Move vector
        move = new Vector2(0.0f, 0.0f);

        // Initialize wealth indicator
        wealthIndicator.text = "x" + wealth.ToString();

        // pause character and initialize screen
        gameObject.SetActive(false);
        uIGameStart.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        CalculateCharacterMovement();
        
        if (wealth > 2 && copterCalled == false)
        {
            soundtrackManager.SendMessage("PlayNextLoop");   //  soundtrack transition
            // soundtrackManager.GetComponent<AudioManager>().progressAfterEnd = true;
            copterCalled = true;
            Instantiate(copterPrefab, copterInitialPosition, Quaternion.identity);   // TODO: production only
        }

        WeaponHandling();
    }

    // FixedUpdate is called once per physics step
    void FixedUpdate()
    {
        MoveCharacter(move);
    }

    void CalculateCharacterMovement()
    {
        // mouseTarget = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.nearClipPlane));
        // mouseTarget.z = transform.position.z;  // cool zoom effect without this line
        // Get the ray from the screen point
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        // Assume your game is on the XY plane (i.e., z = 0)
        float distance = -ray.origin.z / ray.direction.z;
        Vector3 mouseTarget = ray.GetPoint(distance);     

        ShootWithEquippedGun(mouseTarget);   // TODO: rename this function to aimWithEquippedGun

        // Mouse click movement
        if (Input.GetMouseButton(0) || mouseTargetFollowing)
        // if (Input.GetMouseButton(0))
        {
            mouseTargetFollowing = true;
            
            if (travelTime <= 0.0f)
            {
                mouseTargetFollowing = false;
                move.Set(0.0f, 0.0f);
                // isWalking = false;
            }

            if (Input.GetMouseButton(0))
            {
                // Check if mouseTarget is on plane
                if (mouseTarget.z == 0.0f)
                {
                    // Don't move if aiming at enemy is enabled
                    if (aimingAtEnemy == false) {
                        // Debug.Log(mouseTarget);
                        move.x = mouseTarget.x - transform.position.x;
                        move.y = mouseTarget.y - transform.position.y;
                        move.Normalize();
                        // isWalking = true;
                    }
                    // shoot if aiming at enemy is enabled
                    // else {
                        // ShootWithEquippedGun(mouseTarget);
                    // }
                }
                
                float travelDistance = Vector3.Distance(mouseTarget, transform.position);
                travelTime = travelDistance / speed;
            }
            else
            {
                travelTime -= Time.deltaTime;
                // Debug.Log("travelTime: " + travelTime.ToString());
            }
        }

        // Keyboard movement (overrides mouse click movement)
        // check if key for horizontal or vertical movement is pressed 
        horizontal = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");
        if (!Mathf.Approximately(horizontal, 0.0f) || !Mathf.Approximately(vertical, 0.0f))
        {
            // Debug.Log("Keyboard input detected");
            mouseTargetFollowing = false;
            // Get keyboard input
            horizontal = Input.GetAxis("Horizontal");
            vertical = Input.GetAxis("Vertical");
            move.Set(horizontal, vertical);
            isWalking = true;
        }
        else
        {
            // Debug.Log("No keyboard input detected");
            // move.Set(0.0f, 0.0f);
            // isWalking = false;
        }

        // if (!Mathf.Approximately(move.x, 0.0f) || !Mathf.Approximately(move.y, 0.0f))
        float moveVelocity = move.magnitude / Time.deltaTime;
        // Debug.Log("moveVelocity: " + moveVelocity.ToString());
        if (moveVelocity > moveVelocityThreshold)
        {
            // not idle
            isWalking = true;
            lookDirection.Set(move.x, move.y);
            lookDirection.Normalize();
        }
        else
        {
            // idle
            // Debug.Log("Invoke Idle");
            isWalking = false;
            move.Set(0.0f, 0.0f);
            lookDirection.Set(0.0f, 0.0f);
            lookDirection.Normalize();
        }

        // animation
        animator.SetFloat("Look X", lookDirection.x);
        animator.SetFloat("Look Y", lookDirection.y);
        // animator.SetFloat("Speed", move.magnitude);  // TODO: fix this    

        // particle system: walking dust
        ParticleSystem.EmissionModule emission = walkingDust.emission;
        if (isWalking)
        {
            // if (!walkingDust.isPlaying)
            // {
                // walkingDust.Emit();
                // Debug.Log("walkingDust.Play()");
                // Q: what is the argument for Emit()?
                // A: Emit(int count)
            emission.enabled = true;
            // }
        }
        else
        {
            // walkingDust.Stop();
            // Debug.Log("walkingDust.Stop()");
            emission.enabled = false;
        }

    }

    public void AimingAtEnemy() {
        aimingAtEnemy = true;
    }

    public void NotAimingAtEnemy() {
        aimingAtEnemy = false;
    }

    void ShootWithEquippedGun(Vector3 mouseTarget) {
        // Get Angle of mouse pointer vector with respect to character
        Vector3 mouseDirection = mouseTarget - transform.position;
        float mouseAngle = Mathf.Atan2(mouseDirection.y, mouseDirection.x) * Mathf.Rad2Deg;

        // Debug Draw
        Debug.DrawRay(transform.position, mouseTarget, Color.red);
        Debug.DrawRay(transform.position, mouseDirection, Color.green);

        // subtract degrees to account for sprite orientation
        mouseAngle -= mouseAngleAimOffset;
        // Debug.Log("mouseAngle: " + mouseAngle.ToString());

        // Rotate shotgun, rpg, rocket
        GameObject shotgun = transform.Find("Shotgun").gameObject;
        GameObject rpg     = transform.Find("RPG").gameObject;
        GameObject rocket  = transform.Find("Rocket").gameObject;
        shotgun.transform.rotation = Quaternion.Euler(0, 0, mouseAngle);
        rpg.transform.rotation     = Quaternion.Euler(0, 0, mouseAngle);
        rocket.transform.rotation  = Quaternion.Euler(0, 0, mouseAngle);

        if (Input.GetMouseButtonDown(0)) {
            // combine layer masks
            LayerMask combinedLayerMask = enemyLayerMask | copterLayerMask;

            // Raycast to get enemy object
            RaycastHit2D hit = Physics2D.Raycast(transform.position, mouseDirection, Mathf.Infinity, combinedLayerMask);
            if (hit.collider != null)
            {
                GameObject enemy = hit.collider.gameObject;
                Debug.Log("hit.collider.gameObject.name: " + hit.collider.gameObject.name);
                // Call function Damaged() on enemy object
                if (shotgunEquipped)
                {
                    enemy.SendMessage("Damaged", 1);
                // Q: Is the second argument of SendMessage the argument of the function Damaged()?
                // A: Yes, the second argument of SendMessage is the argument of the function Damaged().
                }
                else if (rpgEquipped)
                {
                    enemy.SendMessage("DamagedKaboom", 2);
                }
            }
        }
    }

    void MoveCharacter(Vector2 direction)
    {
        // Debug.Log("MoveCharacter called");
        // Debug.Log("direction: " + direction.x.ToString() + ", " + direction.y.ToString());
        // Move the rigid body
        Vector2 position = rigidbody2D.position;
        position = position + direction * speed * Time.deltaTime;
        rigidbody2D.MovePosition(position);
    }

    void WeaponHandling()
    {
        // get child GameObject Shotgun
        GameObject shotgun = transform.Find("Shotgun").gameObject;

        // get child GameObject RPG
        GameObject rpg     = transform.Find("RPG").gameObject;
        GameObject rocket  = transform.Find("Rocket").gameObject;

        // draw equipped weapon
        if (shotgunEquipped)
        {
            // Debug.Log("Shotgun equipped");
            shotgun.SetActive(true);
            rpg.SetActive(false);
            rocket.SetActive(false);
        }
        else if (rpgEquipped)
        {
            // Debug.Log("RPG equipped");
            shotgun.SetActive(false);
            rpg.SetActive(true);
            rocket.SetActive(true);
        }
        else
        {
            // Debug.Log("No weapon equipped");
            shotgun.SetActive(false);
            rpg.SetActive(false);
            rocket.SetActive(false);
        }
    }

    public void ChangeWealth(int amount)
    {
        // Debug.Log("ChangeWealth called with amount: " + amount.ToString());
        wealth += amount;
        // Debug.Log("wealth: " + wealth.ToString());
        // concatenate string with + operator
        wealthIndicator.text = "x" + wealth.ToString();
    }

    public void BuyShotgun()
    {
        if (hasShotgun)
        {
            shotgunEquipped = true;
            rpgEquipped = false;
        }
        else
        {
            Debug.Log("BuyShotgun called");
            if (wealth >= shotgunPrice)
            {
                ChangeWealth(- shotgunPrice);
                hasShotgun = true;
                Debug.Log("Shotgun bought");
                shotgunEquipped = true;
            }
            else
            {
                Debug.Log("Not enough money");
            }
        }
    }

    public void BuyRpg()
    {
        if (hasRPG)
        {
            rpgEquipped = true;
            shotgunEquipped = false;
        }
        else
        {
            Debug.Log("BuyRocketlauncher called");
            if (wealth >= rpgPrice)
            {
                ChangeWealth(- rpgPrice);
                hasRPG = true;
                Debug.Log("Rocketlauncher bought");
                shotgunEquipped = false;
                rpgEquipped = true;
            }
            else
            {
                Debug.Log("Not enough money");
            }
        }
    }

    public void HurtPlayer(int strength) {
        if (invincible == false) {
            health -= strength;
            // invincible = true;
            // StartCoroutine("InvincibleTimer");
            if (health <= 0) {
                // SceneManager.LoadScene("GameOver");
                GameOver();
            }
        }
    }

    void GameOver() {
        // Show UI GameOver
        gameOverScreen.SetActive(true);

        // destroy player
        // Destroy(gameObject);
        gameObject.SetActive(false);
        // TODO: block player movement or get rid of errors
        // spriteRenderer.enabled = false;
    }

    public void Win() {
        invincible = true;
        // Show UI Win
        winScreen.SetActive(true);

        soundtrackManager.SendMessage("PlayNextLoop");   // end chime
        // soundtrackManager.GetComponent<AudioManager>().progressAfterEnd = true;

        // destroy player
        // Destroy(gameObject);
        // gameObject.SetActive(false);
    }

    public void StartGame() {   //  TODO: next time call this PrepareGame()
        // Debug.Log("StartGame() called");
        // SceneManager.LoadScene(sceneName);
        // unpause game
        // Time.timeScale = 1f;   //  not nessesary because nothing happens
        // hide menu
        uIGameStart.SetActive(false);

        // set sprite renderer of player to active
        // spriteRenderer.enabled = true;
        gameObject.SetActive(true);

        // audio: begin soundtrack drama
        soundtrackManager.SendMessage("PlayNextLoop");
    }

}