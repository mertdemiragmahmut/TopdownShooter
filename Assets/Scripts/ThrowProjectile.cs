using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThrowProjectile : MonoBehaviour
{
    [SerializeField] GameObject _projectile;
    [SerializeField] float _loopTime;
    Transform _playerTransform;
  
    float _angle;
    private void Start()
    {
        
        _playerTransform = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        InvokeRepeating(nameof(Shoot),2,_loopTime);
    }
    private void Update()
    {
        Vector3 lookDirection =  _playerTransform.position - transform.position;
       _angle = Mathf.Atan2(lookDirection.y,lookDirection.x)*Mathf.Rad2Deg-90f;
        
       
    }

    void Shoot() 
    { 

        Instantiate(_projectile,transform.position, Quaternion.Euler(0,0,_angle));
       
    
    
    }
}
