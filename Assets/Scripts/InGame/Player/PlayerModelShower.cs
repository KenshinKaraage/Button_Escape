using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerModelShower : MonoBehaviour
{
    [SerializeField] private GameObject modelOb;

    public void Hide()
    {
        modelOb.SetActive(false);
    }
}
