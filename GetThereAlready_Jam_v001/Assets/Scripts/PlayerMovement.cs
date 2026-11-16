using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public int PlayerHealth = 3;

    public float Spd = 0.25f;

    public int JumpHeight;

    public float movementX;
    public float movementY;

    public bool isJumping= false;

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
             movementX += 0.025f;

            if (Keyboard.current.spaceKey.isPressed)
            {
                isJumping = true;
                movementY += 0.025f;
            }
            if (Keyboard.current.aKey.isPressed)
            {
                movementX -= 0.025f;
            }
            if (Keyboard.current.dKey.isPressed)
            {
                movementX += 0.025f;
            }
            Vector2 movDir = new Vector2(movementX,movementY);
            Vector2 newPos = RigidBody2DVar.position + movDir *Spd* Time.deltaTime;
            RigidBody2DVar.MovePosition(newPos);
        }
        if (isJumping == true){
            RigidBody2DVar.AddForce(Vector2.up*Spd,ForceMode2D.Impulse);
            isJumping = false;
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
            Spd += 0.25f;
            Debug.Log(Spd);
        }
        if (collision.gameObject.CompareTag("FireHydrantt"))
        {
            Spd += 0.25f;
            Debug.Log(Spd);
        }
        if (collision.gameObject.CompareTag("PizzaBox"))
        {
            Spd -= 0.25f;
            Debug.Log(Spd);
        }
        if (collision.gameObject.CompareTag("SpeedBump"))
        {
            Spd -= 0.25f;
            Debug.Log(Spd);
        }
        if (collision.gameObject.CompareTag("Pothole"))
        {
            Spd -= 0.25f;
            Debug.Log(Spd);
        }
    }
}
