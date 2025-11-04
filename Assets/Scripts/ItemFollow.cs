using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ItemFollow : MonoBehaviour
{
    GameObject _player;
    [SerializeField] float _speed = 0.1f;
    private void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player");
    }
    // Update is called once per frame
    void Update()
    {
    }
    private void Follow()
    {

        transform.position = Vector2.MoveTowards(transform.position, _player.transform.position, _speed);
    }
    public void StartInvoke()
    {
        InvokeRepeating(nameof(Follow), 0.01f, Time.deltaTime);
    }
}
