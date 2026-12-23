using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public GameManager gameManager;

    private PlayerInput playerInput;
    private InputAction movement;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();

        movement = playerInput.currentActionMap.FindAction("Move");
    }    

    public Action Think(Observation obs){
        Action[] listActions = obs.GetListOfActions();

        if (!movement.WasPressedThisFrame())
        {
            return null;
        }

        string control = movement.activeControl.path;
        Debug.Log("Control recibido: " + control);

        switch (control)
        {
            case "/Keyboard/w":
            case "/XInputControllerWindows/dpad/up":
                return listActions[0];

            case "/Keyboard/d":
            case "/XInputControllerWindows/dpad/right":
                return listActions[1];

            case "/Keyboard/s":
            case "/XInputControllerWindows/dpad/down":
                return listActions[2];

            case "/Keyboard/a":
            case "/XInputControllerWindows/dpad/left":
                return listActions[3];

            case "/Keyboard/upArrow":
            case "/XInputControllerWindows/buttonNorth":
                return listActions[4];

            case "/Keyboard/rightArrow":
            case "/XInputControllerWindows/buttonEast":
                return listActions[5];

            case "/Keyboard/downArrow":
            case "/XInputControllerWindows/buttonSouth":
                return listActions[6];

            case "/Keyboard/leftArrow":
            case "/XInputControllerWindows/buttonWest":
                return listActions[7];
        }

        return null;
        /*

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

        return null;*/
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
