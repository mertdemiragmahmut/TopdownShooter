using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class SpellScript : MonoBehaviour
{




    public enum SpellType { simple, ice, air }
    public SpellType _spellType;


    // Start is called before the first frame update



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            int[] spellCount = collision.gameObject.GetComponent<CharacterScript>()._spells;
            if (_spellType == SpellType.simple)
            {
                spellCount[0]++;
            }
            else if (_spellType == SpellType.ice)
            {
                spellCount[1]++;
            }
            else if (true)
            {
                spellCount[2]++;
            }

            collision.gameObject.GetComponent<CharacterScript>()._spells = spellCount;

            Destroy(this.gameObject);

        }

    }


}

