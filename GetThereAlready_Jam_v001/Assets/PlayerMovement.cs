using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    public BoxCollider2D boxCollision;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boxCollision = GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(transform.position.x + 0.01f, transform.position.y, transform.position.z);

        if (Keyboard.current.wKey.isPressed)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y + 0.01f, transform.position.z);
        }
        if (Keyboard.current.sKey.isPressed)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y - 0.01f, transform.position.z);
        }
        if (Keyboard.current.aKey.isPressed)
        {
            transform.position = new Vector3(transform.position.x - 0.01f, transform.position.y, transform.position.z);
        }
        if (Keyboard.current.dKey.isPressed)
        {
            transform.position = new Vector3(transform.position.x + 0.01f, transform.position.y, transform.position.z);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("TurningPoint"))
        {
            Debug.Log("Collided");
            if (Keyboard.current.spaceKey.isPressed)
            {
               // boxCollision.isTrigger == true;
                transform.rotation = Quaternion.Euler(0, 0, 90);
            }
        }
    }
}
