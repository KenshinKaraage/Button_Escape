using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float height;

    private List<GameObject> groundObjectList = new();
    private bool canJump = true;
    private float jumpTimer;

    private void Update()
    {
        if (OnGround() && Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("TryToJump");

            if (canJump)
            {
                Debug.Log("Jump");
                rb.AddForce(Vector3.up * height, ForceMode.Impulse);
                jumpTimer = 0;
                canJump = false;
            }
        }

        if (!canJump)
        {
            jumpTimer += Time.deltaTime;
            if (jumpTimer > 0.2f)
            {
                canJump = true;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Ground")
        {
            groundObjectList.Add(other.gameObject);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (groundObjectList.Contains(other.gameObject))
        {
            groundObjectList.Remove(other.gameObject);
        }
    }

    private bool OnGround()
    {
        return groundObjectList.Count > 0;
    }
}
