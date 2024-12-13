using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class MenuBase : MonoBehaviour
{
    public GameObject panelObject;
    public string inputKey;
    private bool isMenuOpen = false;

    public UnityEvent OnClose;

    private void Update()
    {
        ToggleMenu();
    }

    public virtual void OpenMenu()
    {
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 0f;
        panelObject.SetActive(true);
        isMenuOpen = true;
    }

    public virtual void CloseMenu()
    {
        Cursor.lockState = CursorLockMode.Locked;
        panelObject.SetActive(false);
        isMenuOpen = false;
        Time.timeScale = 1f;

        OnClose.Invoke();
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