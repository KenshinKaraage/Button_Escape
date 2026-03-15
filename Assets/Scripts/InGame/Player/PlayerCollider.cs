using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCollider : MonoBehaviour
{
    [SerializeField] PlayerEffectGenerator effectGenerator;
    [SerializeField] PlayerModelShower modelShower;

    public void OnCollide()
    {
        AudioManager.I.PlaySE("Bomb");

        effectGenerator.Generate();
        modelShower.Hide();
    }
}
