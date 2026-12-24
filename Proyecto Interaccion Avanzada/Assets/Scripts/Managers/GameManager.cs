using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [Header("Canvas")]
    public TMP_Text healthText;
    public TMP_Text killsText;
    public TMP_Text coinText;
    public TMP_Text timeText;

    private int nCoins;
    private int nKills;
    private int health;

    [Header("Objetos")]
    public Dungeon dungeon;
    [SerializeField] private Player player;
    [SerializeField] private int maxHealth;
    public GameObject sword;
    private bool attacking;
    private Transform playerTransform;

    [Header("Managers")]
    public SceneLoader sceneLoader;
    public EnemyManager enemyManager;
    private GameState gameState;
    private ForwardModel forwardModel;

    private float time;
    private int nEnemies;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        attacking = false;

        dungeon.GenerateDungeon();

        gameState = new GameState(dungeon);
        forwardModel = new ForwardModel();
        playerTransform = player.GetComponent<Transform>();
        enemyManager.StartEnemyManager(gameState,forwardModel);

        dungeon.PrintDungeon();

        Reset();
    }

    // Update is called once per frame
    void Update()
    {   
        time += Time.deltaTime;

        timeText.text = "Time = " + Mathf.Round(time);

        if(gameState.IsTerminal()){
            if(gameState.Win()){
                Debug.Log("Win");
            }else{
                Debug.Log("Defeat");
            }
            return;
        }

        Observation obs = gameState.GetObservation();
        Action action = player.Think(obs);

        if (action != null)
        {
            Debug.Log(action);

            if (action.GetActionIndx() < 5)
            {
                forwardModel.Play(gameState, action);
            }
            else
            {
                if (!attacking)
                {
                    StartCoroutine(Attack(action.GetActionIndx()));
                }
            }

            UpdateVisuals();
        }

    }

    public void Reset(){
        nCoins = 0;
        nKills = 0;
        health = maxHealth;
        time = 0;
        nEnemies = gameState.dungeon.enemies.Count;

        coinText.text = "Coins = " + nCoins + "/" + gameState.dungeon.totalCoins;
        healthText.text = "Health = " + health;
        killsText.text = "Kills = " + nKills;
        gameState.Reset();
        UpdateVisuals();
    }

    //================================================
    //ATTACK
    //================================================
    private IEnumerator Attack(int actionIndx)
    {
        attacking = true;

        //Obtener la posicion
        int[,] directions = new int[,] {{0,-1}, {1,0}, {0,1}, {-1,0}};
        int[] pos = gameState.GetPlyPosition();
        int row = pos[0] + directions[actionIndx-5,1];
        int col = pos[1] + directions[actionIndx-5,0];
        Vector3 position = gameState.dungeon.GetWorldPosition(row, col);
        position = new Vector3(position.x, position.y, -1);

        //Instanciar la espada
        GameObject swordObj = Instantiate(
            sword,
            position,
            Quaternion.identity
        );

        yield return new WaitForSeconds(0.5f);

        //Borrar la espada
        Destroy(swordObj);

        attacking = false;
    }

    //================================================
    //UPDATE COUNTERS
    //================================================
    public void IncreaseCoins()
    {
        nCoins++;
        coinText.text = "Coins = " + nCoins + "/" + gameState.dungeon.totalCoins;
        if (nCoins == gameState.dungeon.totalCoins)
        {
            float enemiKillsPercent = 0;
            if (nKills > 0)
            {
                enemiKillsPercent = (float)nKills/(float)nEnemies;
            }

            DataNode dataNode = new DataNode(time, enemiKillsPercent, true);
            Data.allData.Add(dataNode);
            Debug.Log("Datos guardados: " + Data.allData.Count);
            sceneLoader.LoadScene("Victory");
        }
    }

    public void DecreaseHealth()
    {
        health--;
        healthText.text = "Health = " + health;
        if(health <= 0)
        {
            float enemiKillsPercent = 0;
            if (nKills > 0)
            {
                enemiKillsPercent = (float)nKills/(float)nEnemies;
            }
             
            DataNode dataNode = new DataNode(time, enemiKillsPercent, false);
            Data.allData.Add(dataNode);
            Debug.Log("Datos guardados: " + Data.allData.Count);
            sceneLoader.LoadScene("Defeat");
        }
    }

    public void IncreaseKillCount()
    {
        nKills++;
        killsText.text = "Kills = " + nKills;
    }

    //================================================
    //UPDATE VISUALS
    //================================================
    public void UpdateVisuals(){
        int[] pos = gameState.GetPlyPosition();
        int row = pos[0];
        int col = pos[1];

        playerTransform.position = gameState.dungeon.GetWorldPosition(row, col);
        playerTransform.position = new Vector3(playerTransform.position.x, playerTransform.position.y, -1);
    }
}
