using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] int _level;
    
    
    private void Start()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            int playerLevel = collision.gameObject.GetComponent<CharacterScript>()._level;
           if (playerLevel == _level) 
           {
                playerLevel = 0;
                
           }
           else
           {
                playerLevel = _level;

           }
           collision.gameObject.GetComponent<CharacterScript>()._level = playerLevel;
        }
    }
}
