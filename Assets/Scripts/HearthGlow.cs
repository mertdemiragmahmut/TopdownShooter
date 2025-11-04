using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HearthGlow : MonoBehaviour
{
    [SerializeField] Material _material;
    float _amount = 0.005f;
    float _value = 0.005f;
    

    void Start()
    {
        _material = GetComponent<SpriteRenderer>().material;

    }

    // Update is called once per frame
    void Update()
    {
        if (_material.GetFloat("_Float") > 0.5f || _material.GetFloat("_Float") < 0f)
        {
            _value *= -1;
        }
        _amount += _value;
       

        _material.SetFloat("_Float", _amount);
    }
    

}
