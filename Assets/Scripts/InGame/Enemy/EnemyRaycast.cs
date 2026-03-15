using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRaycast : MonoBehaviour
{
    [SerializeField] private Transform shadowPosition;
    [SerializeField] private EnemyShadow shadowPref;

    private Vector3 groundPoint;

    // Start is called before the first frame update
    private void Start()
    {
        RaycastHit[] hits = Physics.RaycastAll(transform.position, Vector3.down, 100f);
        float upperY = -100f;
        foreach(RaycastHit hit in hits)
        {
            if (hit.collider.gameObject.tag != "Ground") continue;

            if (hit.point.y > upperY)
            {
                upperY = hit.point.y;
            }
        }

        Debug.Log(upperY);

        EnemyShadow shadow = Instantiate(shadowPref);
        shadow.transform.position = new Vector3(shadowPosition.position.x, upperY + 0.1f, shadowPosition.position.z);
    }
}
