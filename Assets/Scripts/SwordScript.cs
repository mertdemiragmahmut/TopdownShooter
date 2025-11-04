using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordScript : MonoBehaviour
{
    [SerializeField] GameObject _player;
     Animator _animator;

    // Start is called before the first frame update
    void Start()
    {
       
        _animator = _player.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = _player.transform.position;
        if (_animator.GetFloat("AttackDirection") == 1)
        {
            transform.localPosition = new Vector3 (1f,0f,0);

        }
        else if (_animator.GetFloat("AttackDirection") == 3)
        {
            transform.localPosition = new Vector3(-1f, 0f, 0);
        }
        else if (_animator.GetFloat("AttackDirection") == 0)
        {
            transform.localPosition = new Vector3 (0f,1f,0);
        }
        else if (_animator.GetFloat("AttackDirection") == 2)
        {
            transform.localPosition = new Vector3(0f, -1f, 0);
        }
        else
        {
            transform.localPosition = new Vector3(0f, -1f, 0);
        }
    }
}
