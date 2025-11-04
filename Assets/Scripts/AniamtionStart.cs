using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AniamtionStart : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Invoke(nameof(StartAnim),Random.Range(1,3));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void StartAnim() 
    {
       GetComponent<Animator>().SetTrigger("Start");
        
    
    }
}
