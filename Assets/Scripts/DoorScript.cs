using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorScript : MonoBehaviour
{
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) 
        {
            if (collision.gameObject.GetComponent<CharacterScript>() != null)
            {
                if (collision.gameObject.GetComponent<CharacterScript>()._keyAmount == 3)
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}
