using UnityEngine;
using UnityEngine.InputSystem;

public class MenuScript : MonoBehaviour
{
    public bool MenuClosed = false;
    public bool StartedGame = false;
    public bool MapOpen = false;

    public GameObject MenuCanvas;

    public GameObject GameMenu;

    public GameObject Map;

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
            MenuClosed = true;
        }
        if (Keyboard.current.escapeKey.isPressed)
        {
            StartedGame = false;
            MenuCanvas.SetActive(true);
            GameMenu.SetActive(false);
            Map.SetActive(false);
        }
        if(MenuClosed== true && Keyboard.current.mKey.wasPressedThisFrame){
            StartedGame = false;
            Map.SetActive(true);
            GameMenu.SetActive(false);
            MapOpen = true;
        }
       // if(MapOpen== true && Keyboard.current.mKey.wasPressedThisFrame){
        //    Map.SetActive(false);
        //    GameMenu.SetActive(true);
        ///    MapOpen = false;
       // }
    }

    void OnPlayButtonPressed()
    {
        StartedGame = true;
        MenuCanvas.SetActive(false);
        GameMenu.SetActive(true);
        MenuClosed = true;
    }
}
