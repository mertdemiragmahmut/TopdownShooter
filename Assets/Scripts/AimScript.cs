using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AimScript : MonoBehaviour
{
    Vector3 _mousePos;
    [SerializeField] Camera _camera;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _mousePos = _camera.ScreenToWorldPoint(Input.mousePosition);

        Vector3 lookDirection = _mousePos - transform.position;
        float angle = Mathf.Atan2(lookDirection.y, lookDirection.x)* Mathf.Rad2Deg - 90f;
      
        transform.rotation = Quaternion.Euler(0, 0, angle);

    }
}
