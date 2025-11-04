using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterScript : MonoBehaviour
{
    float _speed;
    [SerializeField] float _defaultSpeed;
    float _speed2;
    [SerializeField] float _slowSpeed = 0;
    Rigidbody2D _rb2D;
    public Animator _animator;
    [SerializeField] BoxCollider2D _swordCollider;
    [SerializeField] BoxCollider2D _hitbox;
    [SerializeField] CircleCollider2D _airCollider;
    bool _canAttack = true;
    public bool _damaged = false;
    public int[] _spells = new int[3];
    [SerializeField] Transform _aim;
    [SerializeField] CameraScript _cameraScript;
    GameManager _gameManager;
    public int _level = 0;
    public int _keyAmount = 0;
    public int _spawnRate;
  



    [SerializeField] int _health;
    [SerializeField] int _maxHealth;
    [SerializeField] GameObject[] _projectiles;
    GameObject _projectile;
    public enum SpellName { simple, ice, air }
    public SpellName _spellName;
    enum AdjustHealth { nothing, increase, decrease }


    [Header("----------Sounds--------------")]
    [SerializeField] AudioSource _audioSource;
    
    [SerializeField] AudioClip _hurt;
    [SerializeField] AudioClip _KeySound;
   
    [SerializeField] AudioClip _swordSound;
   
    
 
    public Vector2 _movement;
    private void Start()
    {


        _spawnRate = 30;
        _spellName = SpellName.simple;
        _gameManager = GameObject.FindGameObjectWithTag("GM").GetComponent<GameManager>();
        _projectile = _projectiles[0];
        _rb2D = GetComponent<Rigidbody2D>();
        _speed2 = _defaultSpeed - Mathf.Sqrt(2);
        _speed = _defaultSpeed;
        _animator = GetComponent<Animator>();
        _swordCollider.enabled = false;

        SetHealth(AdjustHealth.nothing);

    }
    // Update is called once per frame
    void Update()
    {


        if (Input.GetKeyDown(KeyCode.W))
        {
            _animator.SetFloat("AttackDirection", 0);
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            _animator.SetFloat("AttackDirection", 1);
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            _animator.SetFloat("AttackDirection", 2);
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            _animator.SetFloat("AttackDirection", 3);

        }


        



        _animator.SetFloat("Horizontal", _movement.x);
        _animator.SetFloat("Vertical", _movement.y);
        _animator.SetFloat("Speed", _movement.sqrMagnitude);

        if (Input.GetKeyDown(KeyCode.Space) && _canAttack)
        {
            _animator.SetTrigger("Sword");
            AttackSound(_swordSound);

        }
        if (!_damaged)
        {
            _movement.x = Input.GetAxisRaw("Horizontal");
            _movement.y = Input.GetAxisRaw("Vertical");

        }
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            _spellName = SpellName.simple;

        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            _spellName = SpellName.ice;
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            _spellName = SpellName.air;
        }
        if (Input.GetKeyDown(KeyCode.Mouse0) && _canAttack)
        {
            if (_spellName == SpellName.simple)
            {
                if (_spells[0] > 0)
                {
                    Instantiate(_projectiles[0], transform.position, _aim.transform.rotation);

                   
                    _spells[0]--;
                }

            }
            else if (_spellName == SpellName.ice)
            {
                if (_spells[1] > 0)
                {
                    
                    Instantiate(_projectiles[1], transform.position, _aim.transform.rotation);
                    _spells[1]--;
                }
            }
            else if (_spellName == SpellName.air)
            {
                if (_spells[2] > 0)
                {
                    StartCoroutine(AirAttack());
                    _spells[2]--;
                }
            }


        }




    }
    private void FixedUpdate()
    {
        if (!_damaged)
        {
            _rb2D.velocity = _movement.normalized * _speed;
        }

    }
    //public IEnumerator CEnableSword(float enableCollision, float delay, float cooldown)
    //{

    //    yield return new WaitForSeconds(enableCollision);
    //    _swordCollider.enabled = true;
    //    _canAttack = false;
    //    _speed = _slowSpeed;
    //    _animator.SetTrigger("Sword");
    //    yield return new WaitForSeconds(delay);
    //    _swordCollider.enabled = false;
    //    _speed = _defaultSpeed;

    //    yield return new WaitForSeconds(cooldown);
    //    _canAttack = true;


    //}

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && !_damaged && _swordCollider.enabled == false)
        {
            IEnumerator push = Push(collision.gameObject.GetComponent<EnemyScript>()._direction);
            StartCoroutine(push);
            SetHealth(AdjustHealth.decrease);
            ChekDeath();
           
        }

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && !_damaged && _swordCollider.enabled == false)
        {
            IEnumerator push = Push(Vector2.zero);
            StartCoroutine(push);
            SetHealth(AdjustHealth.decrease);
            ChekDeath();

        }
        else if(collision.gameObject.CompareTag("EnemyProjectile") && !_damaged && _swordCollider.enabled == false)
        {
            IEnumerator push = Push(Vector2.zero);
            StartCoroutine(push);
            SetHealth(AdjustHealth.decrease);
            ChekDeath();

        }
        else if (collision.gameObject.CompareTag("Health"))
        {
            SetHealth(AdjustHealth.increase);
            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.CompareTag("Key"))
        {
            SetKeyAmount();
            Destroy(collision.gameObject);
            _spawnRate -= 5;
            PlayFX(_KeySound);
        }
    }




    IEnumerator Push(Vector2 direction)
    {
        StartCoroutine(_cameraScript.CamShake(0.3f, 0.04f));
        _rb2D.velocity = direction.normalized * 10;
        _damaged = true;
        yield return new WaitForSeconds(0.3f);
        _rb2D.velocity = Vector2.zero;
        _damaged = false;


    }
    IEnumerator AirAttack()
    {
        _airCollider.enabled = true;
        yield return new WaitForSeconds(Time.deltaTime);
        _airCollider.enabled = false;
    }
    public void EnableSword()
    {
        _swordCollider.enabled = true;
        _canAttack = false;
        _speed = _slowSpeed;



    }
    public void DisableSword()
    {
        _swordCollider.enabled = false;
        _speed = _defaultSpeed;
        Invoke(nameof(FinishCoolDown), 1f);


    }
    private void FinishCoolDown()
    {
        _canAttack = true;

    }
    private void SetHealth(AdjustHealth adjustHealth)
    {


        if (adjustHealth == AdjustHealth.increase && _health < _maxHealth)
        {
            _health++;
        }
        else if (adjustHealth == AdjustHealth.decrease)
        {
            _health--;
        }





        for (int i = 0; i < _gameManager._images.Length; i++)
        {
            _gameManager._images[i].color = Color.black;
        }
        for (int i = 0; i < _health; i++)
        {
            _gameManager._images[i].color = Color.white;
        }

    }
    private void SetKeyAmount()
    {

        _keyAmount++;
        for (int i = 0; i < _keyAmount; i++)
        {
            _gameManager._keyImages[i].color = Color.white;
        }

    }
    private void PlayFX(AudioClip fx) 
    {
        _audioSource.clip = fx;
        _audioSource.Play();

    }
    private void ChekDeath() 
    {
        PlayFX(_hurt);
        if (_health <= 0)
        {
            SceneManager.LoadScene("DeathScreen");
        }
       

    }
    private void AttackSound(AudioClip fx) 
    {
        _audioSource.clip = fx;
        _audioSource.Play();

    }

}
