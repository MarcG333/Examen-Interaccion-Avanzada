using UnityEngine;

public class Sword : MonoBehaviour
{
    private GameManager gameManager;

    void Awake()
    {
        GameObject gameObject = GameObject.Find("GameManager");
        gameManager = gameObject.GetComponent<GameManager>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            GameObject obj = collision.gameObject;
            gameManager.IncreaseKillCount();
            gameManager.dungeon.enemies.Remove(obj.GetComponent<Enemy>());
            Destroy(obj);
        }
    }
}
