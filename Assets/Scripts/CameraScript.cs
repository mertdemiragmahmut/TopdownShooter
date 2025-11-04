using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraScript : MonoBehaviour
{
    [SerializeField] GameObject _player;
    [SerializeField] float _maxSpeed;
    Vector3 _offset = new(0, 0, -10);
    [SerializeField] float _lag;
    
    Vector3 velocity = Vector3.zero;
    // Start is called before the first frame update
    void Start()
    {
        
       
    }
    // Update is called once per frame
    void Update()
    {


    }
    private void FixedUpdate()
    {
        Vector3 playerPos = _player.transform.position + _offset;
        transform.position = Vector3.SmoothDamp(transform.position, playerPos, ref velocity, _lag,_maxSpeed,Time.fixedDeltaTime);
    }
    public IEnumerator CamShake(float duration, float magnitude)
    {


        float elapsed = 0.0f;
        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            transform.position = new Vector3(transform.position.x + x, transform.position.y + y, transform.position.z);
            elapsed += Time.deltaTime;
            yield return null;

        }



    }
}

