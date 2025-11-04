using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmbushSpawn : MonoBehaviour
{
    [SerializeField] GameObject _enemy1;
    [SerializeField] GameObject _skull;
    [SerializeField] float _circleLenght;
    [SerializeField] float _number;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) 
        {
            for (int i = 0; i < 360; i += 5)
            {
                
                Vector2 spawnPoint = new Vector2(transform.position.x+(Mathf.Cos(i)*_circleLenght),transform.position.y+(Mathf.Sin(i)*_circleLenght));
                Instantiate(_skull, spawnPoint, Quaternion.identity);

            }
            for (int i = 0; i < 360; i += 90)
            {
               
                Vector2 spawnPoint = new Vector2(transform.position.x + (Mathf.Cos(i) * _circleLenght*_number), transform.position.y + (Mathf.Sin(i) * _circleLenght*_number));
                Instantiate(_enemy1, spawnPoint, Quaternion.identity);
            }
            Destroy(gameObject);

        }
       


    }
}
