using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;

public class BomberEffect : MonoBehaviour
{
    [SerializeField] private ParticleSystem bomberParticle;
    [SerializeField] private ParticleSystem smokeParticle;

    // Start is called before the first frame update
    void Start()
    {
        bomberParticle.Play();
        smokeParticle.Play();
        DestroyEffect();
    }

    async void DestroyEffect()
    {
        await UniTask.WaitForSeconds(1);
        Destroy(this.gameObject);
    }
}
