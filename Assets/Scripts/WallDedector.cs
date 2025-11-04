using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallDedector : MonoBehaviour
{
    [SerializeField] GameObject _parent;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Wall")) 
        {
            Destroy(_parent);
        }

    }
}
