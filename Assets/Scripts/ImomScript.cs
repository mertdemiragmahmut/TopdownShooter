using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class ImomScript : MonoBehaviour
{
    float _angle;
    GameObject _player;
    [SerializeField] int _health;
    [SerializeField] Transform _projectilePos;
    [SerializeField] GameObject _projectile;
    [SerializeField] float _xNumber;
    [SerializeField] float _yNumber;
    [SerializeField] Color _iceColor;
    [SerializeField] AudioSource _audioSource;
    [SerializeField] AudioSource _HurtSource;
    [SerializeField] AudioClip _hurtSound;
    [SerializeField] AudioClip _teleport1;
    [SerializeField] AudioClip _teleport2;
    
    Animator _animator;
    float _iceTime;

    FlahScript _flashScript;
     Vector2 _max;
     Vector2 _min;
    
   
    // Start is called before the first frame update
    void Start()
    {
        _flashScript = GetComponent<FlahScript>();
        _animator = GetComponent<Animator>();
        _player = GameObject.FindGameObjectWithTag("Player");
        _max = new Vector2 (transform.position.x + _xNumber, transform.position.y+ _yNumber);
        _min = new Vector2(transform.position.x - _xNumber, transform.position.y - _yNumber);
        
       
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 lookDirection = _player.transform.position - transform.position;
        _angle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg - 90f;

    }
    public void Attack() 
    {
        Instantiate(_projectile,_projectilePos.position,Quaternion.Euler(0,0,_angle));
    
    }
    public void Teleport() 
    {
        float x = Random.Range(_max.x,_min.x);
        float y = Random.Range(_max.y,_min.y);

        transform.position = new Vector2(x,y);
        
        
    
    
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        IEnumerator flash = _flashScript.Flash(Color.white,0.2f,1f);
      
        if (collision.gameObject.CompareTag("Sword"))
        {
            _health--;
            
            StartCoroutine(flash);
            if (_health <= 0)
            {
                SceneManager.LoadScene("EndMenu");
            }

        }
        else if (collision.gameObject.CompareTag("Ice"))
        {
           
            if (_health <= 0)
            {
                
               SceneManager.LoadScene("EndMenu");
                
            }
            IEnumerator iceFlash = _flashScript.Flash(_iceColor, 10f, 0.8f);
            _health--;
            StartCoroutine(iceFlash);
            StartCoroutine(Slow());
        }
       
    }
    IEnumerator Slow() 
    {
        _animator.speed = 0.2f;
        yield return new WaitForSeconds(_iceTime);
        _animator.speed = 1f;
    
    }
    public void TeleportSound1() 
    {
        _audioSource.clip = _teleport1;
        _audioSource.Play();
    }
    public void TeleportSound2() 
    {
        _audioSource.clip = _teleport2;
        _audioSource.Play();
    }



}
