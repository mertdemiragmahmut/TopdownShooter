using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileMovement : MonoBehaviour
{
    [SerializeField] float _speed;
    [SerializeField] string _target;
    enum Type {simple, zeynepBoss, duck, imom}
    [SerializeField] Type _type;
    Animator _animator;

    
   
    
    // Start is called before the first frame update
    void Start()
    {
        Destroy(gameObject,2f);
        _animator = GetComponent<Animator>(); 
        GetComponent<Rigidbody2D>().AddForce(transform.up * _speed, ForceMode2D.Impulse);
        if (_animator != null)
        {
            if (_type == Type.duck) 
            {
                _animator.SetTrigger("Start");
            }
           
            
        }
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag(_target))
        {

            Destroy(gameObject);
            
           
        }
        else if (collision.gameObject.CompareTag("EnemyProjectile"))
        {
            Destroy(gameObject);
        }
        if (collision.gameObject.CompareTag("Wall"))
        {
           
                Destroy(gameObject);
            
        }
        if (_type ==  Type.simple)
        {
            if (collision.gameObject.CompareTag("Sword"))
            {
                Destroy(gameObject);
            }
            if (collision.gameObject.CompareTag("Ice"))
            {
                Destroy(gameObject);
            }
        }
        
        
       
    }
   
}
