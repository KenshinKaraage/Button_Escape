using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEffectGenerator : MonoBehaviour
{
    [SerializeField] private GameObject effectPref;

    public void Generate()
    {
        GameObject effectOb = Instantiate(effectPref);
        effectOb.transform.position = transform.position;
    }
}
