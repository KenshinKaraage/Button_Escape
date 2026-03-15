using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (GamePhaseProcessor.instance.CurrentPhase != GamePhaseProcessor.Playing) return;
        if (other.gameObject.tag != "Player") return;

        GamePhaseProcessor.instance.ChangeMode(GamePhaseProcessor.Finish);

        PlayerCollider playerCollider = other.gameObject.GetComponent<PlayerCollider>();
        if (playerCollider != null)
        {
            playerCollider.OnCollide();
        }

        Debug.Log("ぶつかった！");
    }
}
