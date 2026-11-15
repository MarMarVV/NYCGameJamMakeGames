using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public int PlayerHealth = 3;

    public int Spd = 1;

    public int JumpHeight;

    public BoxCollider2D boxCollision;
    public Rigidbody2D RigidBody2DVar;
    public GameObject Maze;
    public GameObject TeleportSpot;

    public GameObject Heart1;
    public GameObject Heart2;
    public GameObject Heart3;

    public MenuScript Menu;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boxCollision = GetComponent<BoxCollider2D>();
        RigidBody2DVar = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.rotation = Quaternion.Euler(0, 0, 0);
        if (Menu.StartedGame == true)
        {
            //Need To redfined movement
            transform.position = new Vector3(transform.position.x + 0.1f*Spd, transform.position.y, transform.position.z);

            if (Keyboard.current.spaceKey.isPressed)
            {
                transform.position = new Vector3(transform.position.x, transform.position.y + 0.2f*Spd, transform.position.z);
            }
            if (Keyboard.current.aKey.isPressed)
            {
                transform.position = new Vector3(transform.position.x - 0.1f*Spd, transform.position.y, transform.position.z);
            }
            if (Keyboard.current.dKey.isPressed)
            {
                transform.position = new Vector3(transform.position.x + 0.1f*Spd, transform.position.y, transform.position.z);
            }
        }
        if(PlayerHealth == 1)
        {
            Heart1.SetActive(true);
            Heart2.SetActive(false);
            Heart3.SetActive(false);
        }
        if (PlayerHealth == 2)
        {
            Heart1.SetActive(true);
            Heart2.SetActive(true);
            Heart3.SetActive(false);
        }
        if (PlayerHealth == 3)
        {
            Heart1.SetActive(true);
            Heart2.SetActive(true);
            Heart3.SetActive(true);
        }
        if (PlayerHealth == 0)
        {
          SceneManager.LoadScene("GameOver");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("TurningPoint"))
        {//Each turning point will disable /enable a respective scentpath
            Debug.Log("Collided");
            if (Keyboard.current.wKey.isPressed)
            {
                transform.position = TeleportSpot.transform.position;
                Maze.transform.rotation = Quaternion.Euler(0, 0, 90);
            }
               if (Keyboard.current.sKey.isPressed)
            {
                transform.position = TeleportSpot.transform.position;
                Maze.transform.rotation = Quaternion.Euler(0, 0, -90);
            }
        }
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("museum")){
              SceneManager.LoadScene("WinScene");
        }
        if (collision.gameObject.CompareTag("Wall"))
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z);
        }
            if (collision.gameObject.CompareTag("Enemy"))
        {
            PlayerHealth -= 1;
            Debug.Log(PlayerHealth);
        }
        if (collision.gameObject.CompareTag("TapeRoll"))
        {
            PlayerHealth += 1;
            Debug.Log(PlayerHealth);
        }
        if (collision.gameObject.CompareTag("Bike"))
        {
            PlayerHealth -= 1;
            Debug.Log(PlayerHealth);
        }
        if (collision.gameObject.CompareTag("Trashcan"))
        {
            PlayerHealth -= 1;
            Debug.Log(PlayerHealth);
        }
        if (collision.gameObject.CompareTag("Puddle"))
        {
            Spd += 1;
            Debug.Log(Spd);
        }
        if (collision.gameObject.CompareTag("FireHydrantt"))
        {
            Spd += 1;
            Debug.Log(Spd);
        }
        if (collision.gameObject.CompareTag("PizzaBox"))
        {
            Spd -= 1;
            Debug.Log(Spd);
        }
        if (collision.gameObject.CompareTag("SpeedBump"))
        {
            Spd -= 1;
            Debug.Log(Spd);
        }
        if (collision.gameObject.CompareTag("Pothole"))
        {
            Spd -= 1;
            Debug.Log(Spd);
        }
    }
}
