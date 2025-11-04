using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuMethods : MonoBehaviour
{
    public void StartGame() 
    {
        SceneManager.LoadScene("Controls");
    }
    public void CloseGame() 
    { 
       Application.Quit();
    }
}
