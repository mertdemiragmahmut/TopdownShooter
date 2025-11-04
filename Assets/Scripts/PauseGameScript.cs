using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseGameScript : MonoBehaviour
{
    [SerializeField] GameObject _pauseMenu;
    // Start is called before the first frame update
    void Start()
    {
        _pauseMenu.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (_pauseMenu.activeSelf == false)
            {
                Pause();
            }
            else if (_pauseMenu.activeSelf == true)
            {
                Resume();

            }
        }
    }
    void Pause()
    {
        _pauseMenu.SetActive(true);
        Time.timeScale = 0f;
    }
    public void Resume()
    {
        _pauseMenu.SetActive(false);
        Time.timeScale = 1;
    }
    public void QuitGame() 
    { 
      Application.Quit();
    }
}
