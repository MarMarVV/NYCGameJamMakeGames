using UnityEngine;
using UnityEngine.InputSystem;

public class MenuScript : MonoBehaviour
{
    public bool StartedGame = false;

    public GameObject MenuCanvas;

    public GameObject GameMenu;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.enterKey.isPressed)
        {
            StartedGame = true;
            MenuCanvas.SetActive(false);
            GameMenu.SetActive(true);
        }
        if (Keyboard.current.escapeKey.isPressed)
        {
            StartedGame = false;
            MenuCanvas.SetActive(true);
            GameMenu.SetActive(false);
        }
    }
}
