using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    GameObject _player;
    [SerializeField] float _speed;
    [SerializeField] float _slowSpeed;
    private  float _defaultSpeed;
    public Vector2 _direction;
    bool _damaged = false;
    [SerializeField] int _health;
    [SerializeField] GameObject _key;

    FlahScript _flashScript;
    [SerializeField] float _flashTime;
    [SerializeField] float _iceFlashTime;
    [SerializeField] Color _iceColor;
    [SerializeField] Rigidbody2D _rb2D;
    [SerializeField] GameObject _heart;

    [SerializeField] GameObject[] _spells;

    [SerializeField] AudioSource _audioSource;
    [SerializeField] AudioClip _hurtSound;

    

     enum Type {Skeleton, Wizard, Duck, Skull}
     [SerializeField] Type _type;


    // Start is called before the first frame update
    void Start()
    {
        _player = GameObject.Find("Player");
       _flashScript = GetComponent<FlahScript>();
        _defaultSpeed = _speed;
        _rb2D = GetComponent<Rigidbody2D>();    
    }

    // Update is called once per frame
    void Update()
    {
        StartCoroutine("FindDirection");

    }
    private void FixedUpdate()
    {
        if (!_damaged)
        {
            transform.position = Vector2.MoveTowards(transform.position, _player.transform.position, _speed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        IEnumerator getDamage = GetDamage();
        IEnumerator flash = _flashScript.Flash(Color.white, _flashTime, 1f);
        IEnumerator iceFlash = _flashScript.Flash(_iceColor, _iceFlashTime, 0.8f);
        if (collision.gameObject.CompareTag("Sword"))
        {
            if (_type != Type.Duck)
            {
                StartCoroutine(getDamage);
            }
            PlaySound();

           
            StartCoroutine(flash);
            TakeDamage();
        }
        else if (collision.gameObject.CompareTag("Ice"))
        {
            PlaySound();
            
            IEnumerator slow = Slow();
            TakeDamage();
            StartCoroutine(iceFlash);
            StartCoroutine(slow);


        }
        else if (collision.gameObject.CompareTag("AirSpell") && _type != Type.Duck)
        {
            StartCoroutine (Push(-_direction));
            StartCoroutine(getDamage);
        }

    }


    IEnumerator FindDirection()
    {
        Vector2 firstPos = transform.position;
        yield return new WaitForSeconds(1);
        Vector2 secondPos = transform.position;
        _direction = secondPos - firstPos;




    }
    IEnumerator Push(Vector2 direction)
    {


        _rb2D.velocity = direction.normalized * 20;
        yield return new WaitForSeconds(0.3f);
        _rb2D.velocity = Vector2.zero;
        


    }
    IEnumerator GetDamage()
    {
        _damaged = true;
        yield return new WaitForSeconds(0.5f);
        _damaged = false;

    }
   
    IEnumerator Slow() 
    {
        _speed = _slowSpeed;
        yield return new WaitForSeconds(_iceFlashTime);
        _speed = _defaultSpeed;

    
    
    }
    void TakeDamage()
    {
        _health--;
        if (_health == 0)
        {
            
            if (_type != Type.Duck)
            {
                float random = Random.value;
                if (_type == Type.Skull)
                {
                    
                }
                else if (_type == Type.Skeleton)
                {
                    if (random <= 0.1f)
                    {

                    }
                    else if (random <= 0.2f)
                    {
                        SpawnSpell(0, 1);
                    }
                    else if (random <= 0.3f)
                    {
                        SpawnSpell(0, 2);
                    }
                    else if (random <= 0.4)
                    {
                        SpawnSpell(0,3);
                    }
                    else if (random <= 0.5)
                    {
                        SpawnSpell(0, 4);
                    }
                    else if (random <= 0.7)
                    {
                        SpawnSpell(0, 5);
                    }
                    else if (random <= 0.8)
                    {
                        SpawnSpell(0, 6);
                    }
                    else
                    {
                        SpawnSpell(0, 8);
                    }


                    if (random <= 0.8)
                    {

                    }
                    else if (random <= 0.9)
                    {
                        SpawnSpell(1, 1);
                    }
                    else
                    {
                        SpawnSpell(1, 3);
                    }

                    if (random <= 0.5)
                    {

                    }
                    else if (random <= 0.8)
                    {
                        SpawnSpell(2, 1);
                    }
                    else
                    {
                        SpawnSpell(2, 2);
                    }
                    if (random <= 0.95)
                    {

                    }
                    else
                    {
                        Instantiate(_heart, transform.position, Quaternion.identity);
                    }


                }
                else if (_type == Type.Wizard)
                {
                    if (random <= 0.1)
                    {

                    }
                    else if (random <= 0.3)
                    {
                        SpawnSpell(0, 4);
                    }
                    else if (random <= 0.8)
                    {
                        SpawnSpell(0, 6);
                    }
                    else
                    {
                        SpawnSpell(0, 8);
                    }

                    if (random <= 0.2)
                    {

                    }
                    else if (random <= 0.5f)
                    {
                        SpawnSpell(1, 1);
                    }
                    else if (random <= 0.7f)
                    {
                        SpawnSpell(1, 3);
                    }
                    else if (random <= 0.8f)
                    {
                        SpawnSpell(1, 4);
                    }
                    else if (random <= 0.9f)
                    {
                        SpawnSpell(1, 5);
                    }
                    else
                    {
                        SpawnSpell(1, 10);
                    }

                    if (random <= 0.2)
                    {

                    }
                    else if (random <= 0.3)
                    {
                        SpawnSpell(2, 1);
                    }
                    else if (random <= 0.5)
                    {
                        SpawnSpell(2, 2);
                    }
                    else if (random <= 0.8)
                    {
                        SpawnSpell(2, 3);
                    }
                    else if (random <= 9)
                    {
                        SpawnSpell(2, 4);
                    }
                    else
                    {
                        SpawnSpell(2, 5);
                    }

                    if (random <= 0.8)
                    {

                    }
                    else if (random <= 0.95)
                    {
                        Instantiate(_heart, transform.position, Quaternion.identity);
                    }
                    else
                    {
                        for (int i = 0; i < 2; i++)
                        {
                            Instantiate(_heart, transform.position, Quaternion.identity);
                        }
                    }

                }
            }
            else if (_type == Type.Duck)
            {
                Instantiate(_key,transform.position,Quaternion.identity);
            }

            Destroy(gameObject);
           
            

           

        }

    }
    void SpawnSpell(int spellNumber, int count) 
    {
        if (count > 1)
        {
            for (int i = 0; i < count; i++)
            {
                Instantiate(_spells[spellNumber], new Vector2(transform.position.x + Random.Range(-0.5f, 0.5f), transform.position.y + Random.Range(-0.5f, 0.5f)), Quaternion.identity);
            }
        }
        else
        {
            Instantiate(_spells[spellNumber], new Vector2(transform.position.x + Random.Range(-0.5f, 0.5f), transform.position.y + Random.Range(-0.5f, 0.5f)), Quaternion.identity);
        }
       


    }
    void PlaySound() 
    {
        _audioSource.clip = _hurtSound;
        _audioSource.Play();
    
    }
    
    
}
