using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuAudio : MonoBehaviour
{
    [SerializeField] AudioSource _audio;
    [SerializeField] AudioClip _audioClip;
    [SerializeField] GameObject _quitButton;
    // Start is called before the first frame update
    void Start()
    {
        _audio.clip = _audioClip;
        _audio.Play();
        _quitButton.SetActive(false);
        Invoke(nameof(ShowButton),10);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void ShowButton() 
    {
        _quitButton.SetActive(true);

    }
}
