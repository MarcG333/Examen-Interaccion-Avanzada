using UnityEngine;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TMP_Text coinCounter;
    private int nCoins;
    public Dungeon dungeon;
    [SerializeField] private Player player;
    private Transform playerTransform;

    private GameState gameState;
    private ForwardModel forwardModel;

    private bool run;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        run = true;

        dungeon.GenerateDungeon();

        gameState = new GameState(dungeon);
        forwardModel = new ForwardModel();
        playerTransform = player.GetComponent<Transform>();

        dungeon.PrintDungeon();

        Reset();
    }

    // Update is called once per frame
    void Update()
    {   
        if(!run){
            return;
        }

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
            forwardModel.Play(gameState, action);

            UpdateVisuals();
        }

    }

    public void Reset(){
        nCoins = 0;
        coinCounter.text = "Coins = " + nCoins;
        gameState.Reset();
        UpdateVisuals();
    }

    public void IncreaseCoins()
    {
        nCoins++;
        coinCounter.text = "Coins = " + nCoins;
    }

    public void UpdateVisuals(){
        int[] pos = gameState.GetPlyPosition();
        int row = pos[0];
        int col = pos[1];

        playerTransform.position = gameState.dungeon.GetWorldPosition(row, col);
        playerTransform.position = new Vector3(playerTransform.position.x, playerTransform.position.y, -1);
    }
}
