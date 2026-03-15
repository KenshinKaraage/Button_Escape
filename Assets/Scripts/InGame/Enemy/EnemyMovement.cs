using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UniRx.Triggers;
using Cysharp.Threading.Tasks;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float waitTime;
    [SerializeField] private float moveSpeed;
    [SerializeField] private Collider groundTrigger;

    private Rigidbody rb;
    private bool turnback;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        groundTrigger.OnTriggerEnterAsObservable()
                     .Where(x => x.gameObject.tag == "Ground")
                     .Subscribe(_ => { Turnback(); });
    }

    public void SetMove()
    {
        Move();
    }

    private async void Move()
    {
        await UniTask.WaitForSeconds(waitTime);
        rb.velocity = Vector3.down * moveSpeed;
    }

    private async void Turnback()
    {
        rb.velocity = Vector3.zero;
        await UniTask.WaitForSeconds(1.0f);
        rb.velocity = Vector3.up * moveSpeed;
        await UniTask.WaitForSeconds(1.0f);
        gameObject.SetActive(false);
    }
}
