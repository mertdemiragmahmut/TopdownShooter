using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnDuck : MonoBehaviour
{

    [SerializeField] int _level;
    [SerializeField] GameObject _duck;

    // Update is called once per frame
    void Update()
    {
        if (GameObject.FindGameObjectWithTag("Player").GetComponent<CharacterScript>()._level == _level)
        {
            Instantiate(_duck,transform.position,Quaternion.identity);
            Destroy(gameObject);
        }
        
    }
}
