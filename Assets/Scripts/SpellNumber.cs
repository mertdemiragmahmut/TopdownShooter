using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SpellNumber : MonoBehaviour
{
    
    [SerializeField] TMP_Text _text;
    [SerializeField] CharacterScript _characterScript;
    [SerializeField] Color[] _colors;
    private void Start()
    {
       
       
    }
    private void Update()
    {

        if (_characterScript._spellName == CharacterScript.SpellName.simple)
        {
            _text.text = _characterScript._spells[0].ToString();
            _text.color = _colors[0];
        }
        else if (_characterScript._spellName == CharacterScript.SpellName.ice)
        {
            _text.text = _characterScript._spells[1].ToString();
            _text.color = _colors[1];
        }
        else if (_characterScript._spellName == CharacterScript.SpellName.air)
        {
            _text.text = _characterScript._spells[2].ToString();
            _text.color = _colors[2];

        }
      
    }
}
