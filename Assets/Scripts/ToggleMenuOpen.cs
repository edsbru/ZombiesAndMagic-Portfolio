using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToggleMenuOpen : MonoBehaviour
{
    [System.Serializable]
    public class Menu
    {
        public GameObject menuPanel;
        public string inputKey;
        private bool isMenuOpen = false;

        public void OpenMenu()
        {
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0f;
            menuPanel.SetActive(true);
            isMenuOpen = true;
        }

        public void CloseMenu()
        {
            Cursor.lockState = CursorLockMode.Locked;
            menuPanel.SetActive(false);
            isMenuOpen = false;
            Time.timeScale = 1f;
        }

        public void ToggleMenu()
        {
            if (Input.GetButtonDown(inputKey))
            {
                if (isMenuOpen)
                {
                    CloseMenu();
                }
                else
                {
                    OpenMenu();
                }
            }
        }        
    }

    public List<Menu> menuList = new List<Menu>();

    void Update()
    {
        foreach (var menu in menuList)
        {
            menu.ToggleMenu();
        }
    }
    public void CloseMenuAndMoveTime(GameObject pauseMenu)//Cierra el menú de pausa y pone el timeScale normal
    {
        foreach (var menu in menuList)
        {
            if (menu.menuPanel == pauseMenu)
            {
                menu.CloseMenu(); // Call the CloseMenu function for the specific menu
                break;
            }
        }
    }
}