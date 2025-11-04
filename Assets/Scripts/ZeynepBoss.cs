using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZeynepBoss : MonoBehaviour
{
    Animator _animator;
    [SerializeField] GameObject _projectile;
    GameObject _player;
    FlahScript _flashScript;
    CharacterScript _charcterScript;
    [SerializeField] float _flashTime;
    [SerializeField ] float _iceFlashTime;
    [SerializeField] Color _iceColor;
    [SerializeField] float _health;
    [SerializeField] GameObject _key;

    [SerializeField] AudioSource _audioSource;
    [SerializeField] AudioClip _hurtSource;
   
    
    float _angle;
    int _level = 1;
    float _attackDirection = 0.7f;
    float _attackRight;
    float _attackLeft;  
    float _scaleX;
    
    
    // Start is called before the first frame update
    void Start()
    {
        _scaleX = transform.localScale.x;
        _attackRight = _attackDirection;
        _attackLeft = -_attackDirection;
        _animator = GetComponent<Animator>();
        _player = GameObject.FindGameObjectWithTag("Player");
        _charcterScript = _player.GetComponent<CharacterScript>();
        _flashScript = GetComponent<FlahScript>();

    }

    // Update is called once per frame
    void Update()
    {
       
      
        Vector3 lookDirection = _player.transform.position - transform.position;
        _angle = Mathf.Atan2(lookDirection.y,lookDirection.x)*Mathf.Rad2Deg-90f;
        if (_level == _charcterScript._level)
        {
            _animator.SetBool("Attack", true);
        }
        else
        {
            _animator.SetBool("Attack", false);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
       
        IEnumerator flash = _flashScript.Flash(Color.white, _flashTime, 1f);
        IEnumerator iceFlash = _flashScript.Flash(_iceColor, _iceFlashTime, 0.8f);
        if (collision.gameObject.CompareTag("Sword"))
        {

            _health--;
            StartCoroutine(flash);
            PlaySound();
           
            
        }
        else if (collision.gameObject.CompareTag("Ice"))
        {
            _health--;
            StartCoroutine(Slow(_iceFlashTime));
            StartCoroutine(iceFlash);
            PlaySound();
           


        }
        if (_health <= 0)
        {
            Instantiate(_key,transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }

    void Attack() 
    { 
       Instantiate(_projectile, new Vector2(transform.position.x+_attackDirection,transform.position.y-0.5f),Quaternion.Euler(0,0,_angle));
    
    }
    IEnumerator Slow(float iceTime) 
    {
        _animator.speed = 0.2f;
        yield return new WaitForSeconds(iceTime);
        _animator.speed = 1f;

    
    }
    void PlaySound() 
    {
        _audioSource.clip = _hurtSource;
        _audioSource.Play();
    
    }
   
}
