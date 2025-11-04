using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossSpawner : MonoBehaviour
{
    [SerializeField] int _key;
    [SerializeField] GameObject _boss;
    [SerializeField] Transform _spawnPoint;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {

            Instantiate(_boss, _spawnPoint.position, Quaternion.identity);
            Destroy(gameObject);

        }
    }

}
