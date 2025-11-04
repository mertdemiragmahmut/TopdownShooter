using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlahScript : MonoBehaviour
{
    Material _material;
    // Start is called before the first frame update
    void Start()
    {
        _material = GetComponent<SpriteRenderer>().material;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public IEnumerator Flash(Color color, float fadeTime, float maxBlend)
    {
        float currentFlashAmount = 0;
        float elapsedTime = 0;
        _material.SetColor("_color", color);
        while (elapsedTime < fadeTime)
        {
            elapsedTime += Time.deltaTime;

            currentFlashAmount = Mathf.Lerp(maxBlend, 0f, elapsedTime / fadeTime);

            _material.SetFloat("_flashAmount", currentFlashAmount);

            yield return null;
        }

    }
}
