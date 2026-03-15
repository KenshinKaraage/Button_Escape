using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class EnemyShadow : MonoBehaviour
{
    [SerializeField] private SpriteRenderer[] spriteRenderers;
    private float timer;
    private float fromA = 0.3f;
    private float toA = 0.75f;

    private void Start()
    {
        foreach (var spriteRenderer in spriteRenderers)
        {
            spriteRenderer.color = new Color(spriteRenderer.color.r,
                spriteRenderer.color.g,
                spriteRenderer.color.b,
                fromA);
        }

        Sequence sequence = DOTween.Sequence();
        sequence.AppendInterval(0.5f)
                .Append(DOTween.To(() => fromA, x => Fade(x), toA, 0.8f))
                .Join(transform.DOScale(1.5f, 0.8f))
                .AppendInterval(0.2f)
                .Append(DOTween.To(() => toA, x => Fade(x), 0f, 0.25f))
                .AppendCallback(() => { gameObject.SetActive(false); });
    }

    private void Fade(float x)
    {
        foreach (var spriteRenderer in spriteRenderers)
        {
            spriteRenderer.color = new Color(spriteRenderer.color.r,
                spriteRenderer.color.g,
                spriteRenderer.color.b,
                x);
        }
    }
}
