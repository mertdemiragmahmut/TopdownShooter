using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] GameObject _enemy;
    CharacterScript _characterScript;
    [SerializeField] int _level;
    // Start is called before the first frame update
    void Start()
    {
       
        _characterScript = GameObject.FindGameObjectWithTag("Player").GetComponent<CharacterScript>();
        StartCoroutine(SpawnC());

    }

    // Update is called once per frame
    void Update()
    {

    }
    void SpawnEnemy()
    {
        if (_characterScript._level == _level)
        {

            
            Instantiate(_enemy, transform.position, Quaternion.identity);

        }


    }
    IEnumerator SpawnC()
    {
        SpawnEnemy();
        yield return new WaitForSeconds(_characterScript._spawnRate);
        print(_characterScript._spawnRate);
        StartCoroutine(SpawnC());

    }
}
