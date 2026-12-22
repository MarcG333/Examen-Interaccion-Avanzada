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

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            return listActions[4]; // Up
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            return listActions[5]; // Right
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            return listActions[6]; // Down
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            return listActions[7]; // Left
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
        else if (collision.CompareTag("Enemy"))
        {
            GameObject obj = collision.gameObject;
            gameManager.DecreaseHealth();
            Destroy(obj);
        }
    }
}
