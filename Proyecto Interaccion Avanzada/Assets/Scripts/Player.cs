using UnityEngine;

public class Player : MonoBehaviour
{
    public GameManager gameManager;

    public Action Think(Observation obs){
        Action[] listActions = obs.GetListOfActions();
        
        if (Input.GetKeyDown(KeyCode.W))
        {
            return listActions[0]; // Up
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            return listActions[1]; // Right
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            return listActions[2]; // Down
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            return listActions[3]; // Left
        }

        return null;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            GameObject obj = collision.gameObject;
            gameManager.IncreaseCoins();
            Destroy(obj);
        }
    }
}
