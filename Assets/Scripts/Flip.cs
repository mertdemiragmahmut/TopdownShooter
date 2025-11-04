using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Flip : MonoBehaviour
{
    GameObject _player;
    float _scaleX;
    
    FlahScript _flash;
   
   
    // Start is called before the first frame update
    void Start()
    {
        _flash = GetComponent<FlahScript>();
        _player = GameObject.FindGameObjectWithTag("Player");
        _scaleX = transform.localScale.x;
    }

    // Update is called once per frame
    void Update()
    {
        if (_player.transform.position.x > transform.position.x)
        {
            transform.localScale = new Vector3(_scaleX, transform.localScale.y);


        }
        else if (_player.transform.position.x < transform.position.x)
        {
            transform.localScale = new Vector3(-_scaleX, transform.localScale.y);

        }
    }
}
    
