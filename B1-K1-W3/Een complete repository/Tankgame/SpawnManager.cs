using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class SpawnManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI finaleScoreText;
    public GameObject titleScreen;
    public GameObject gameOver;
    public GameObject gameWon;
    public GameObject gameSoundDuring;
    public AudioClip gameOverSound;
    public AudioClip gameWonSound;
    public AudioClip pressSound;

    public GameObject enemyPrefab;
    public Transform playerTransform;
    public Volume globalVolume;
    private int enemyAttackinterval;
    private int enemyAttackDamage;
    private int enemyHealth;

    private int playerDamage;
    private int playerHealth;

    private int score = 0;
    private float timeLeft = 30.0f;
    public bool isGameActive;

    void Start()
    {
        //before the game starts
        //it blur the background
        // disable player movement and shooting and UI
        //pick difficulty and start the game
        var controlBlur = globalVolume.GetComponent<controlBlur>();
        controlBlur.ToggleBackgroungUI();
        gameOver.gameObject.SetActive(false);
        gameWon.gameObject.SetActive(false);
        gameSoundDuring.SetActive(false);
        scoreText.GameObject().SetActive(false);
        score = 0;
        UpdateScore(0);

        if (playerTransform != null)
        {
            var playerMovement = playerTransform.GetComponent<PlayerMovement>();
            if (playerMovement != null)
            {
                playerMovement.enabled = false;
            }

            var playerShooting = playerTransform.GetComponent<TheySayShooterShoots>();
            if (playerShooting != null)
            {
                playerShooting.enabled = false;
            }
        }
    }

    public void StartGame(int difficulty)
    {
        switch (difficulty)
        {
            case 1: // Easy
                enemyAttackinterval = 3;
                enemyAttackDamage = 5;
                enemyHealth = 80;

                playerDamage = 20;
                playerHealth = 100;
                break;
            case 2: // Normal
                enemyAttackinterval = 2;
                enemyAttackDamage = 10;
                enemyHealth = 100;

                playerDamage = 20;
                playerHealth = 100;
                break;
            case 3: // Hard
                enemyAttackinterval = 1;
                enemyAttackDamage = 10;
                enemyHealth = 100;

                playerDamage = 20;
                playerHealth = 100;
                break;
            default:

                break;
        }

        isGameActive = true;
        SpawnEnemy(new Vector3(10, 2, 20));
        SpawnEnemy(new Vector3(0, 2, 23));
        SpawnEnemy(new Vector3(-10, 2, 20));

        var playerMovement = playerTransform.GetComponent<PlayerMovement>();
        var playerShooting = playerTransform.GetComponent<TheySayShooterShoots>();
        var controlBlur = globalVolume.GetComponent<controlBlur>();
        controlBlur.ToggleBackgroungUI();
        playerShooting.enabled = true;
        playerMovement.enabled = true;
        playerMovement.health = playerHealth;
        playerMovement.damagetaken = enemyAttackDamage;


        titleScreen.SetActive(false);
        gameSoundDuring.SetActive(true);
        scoreText.GameObject().SetActive(true);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (isGameActive)
        {
            timeLeft -= Time.deltaTime;
            UpdateScore(0);
            if (timeLeft < 0)
            {
                GameOver();
            }

            if (score == 3)
            {
                GameWon();
            }
        }
    }

    void SpawnEnemy(Vector3 position)
    {
        //get the enemy prefab and spawn it at the position
        //with all the enemy stats
        GameObject enemy = Instantiate(enemyPrefab, position, Quaternion.Euler(0, 180, 0));
        var enemyScript = enemy.GetComponent<EnemyAttack>();
        var enemyHealthScript = enemy.GetComponent<Health>();
        if (enemyScript != null)
        {
            enemyScript.player = playerTransform;
            enemyScript.attackInterval = enemyAttackinterval;
            enemyHealthScript.health = enemyHealth;
            enemyHealthScript.damagetaken = playerDamage;
        }
    }
    public void UpdateScore(int scoreToAdd)
    {
        score += scoreToAdd;
        scoreText.text = "Score: " + score + "\n" + "Time: " + Mathf.Round(timeLeft);
    }

    public void GameWon()
    {
        //when the game is won
        //you get a button too restart the game
        //and the background is blurred
        //the game sound stops and a victory sound plays
        var controlBlur = globalVolume.GetComponent<controlBlur>();
        controlBlur.ToggleBackgroungUI();

        gameWon.gameObject.SetActive(true);
        scoreText.GameObject().SetActive(false);
        gameSoundDuring.SetActive(false);

        AudioSource.PlayClipAtPoint(gameWonSound, Camera.main.transform.position, 1.0f);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        isGameActive = false;
    }
    public void GameOver()
    {
        //when the game is over
        //you get a button too restart the game
        //and the background is blurred
        //the game sound stops and a game over sound plays
        var controlBlur = globalVolume.GetComponent<controlBlur>();
        controlBlur.ToggleBackgroungUI();

        gameOver.gameObject.SetActive(true);
        scoreText.GameObject().SetActive(false);
        gameSoundDuring.SetActive(false);

        AudioSource.PlayClipAtPoint(gameOverSound, Camera.main.transform.position, 1.0f);

        finaleScoreText.text = "Score: " + score;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        isGameActive = false;
    }

    public void RestartGame()
    {
        AudioSource.PlayClipAtPoint(pressSound, Camera.main.transform.position, 5.0f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
