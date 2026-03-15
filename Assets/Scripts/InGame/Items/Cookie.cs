using System.Collections;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

public class Cookie : MonoBehaviour
{
    [SerializeField] private int score;
    [SerializeField] private Collider collider;
    [SerializeField] private CookieEffectGenerator effect;


    private void Awake()
    {
        collider.OnTriggerEnterAsObservable()
                .Where(x => x.gameObject.tag == "Player")
                .Subscribe(_ => OnTriggerEnter())
                .AddTo(this.gameObject);
    }

    private void OnTriggerEnter()
    {
        ScoreManager.instance.AddScore(score);
        AudioManager.I.PlaySE("Cookie");
        effect.Generate();
        gameObject.SetActive(false);
    }
}
