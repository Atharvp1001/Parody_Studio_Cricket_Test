using UnityEngine;

public class BounceMarkMovement : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float minX = -3f, maxX = 0.5f;
    public float minZ = -1.3f, maxZ = 1.3f;

    bool canMove = true;

    void Update()
    {
        if (!canMove) return;

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        vertical = -vertical;

        Vector3 input = new Vector3(vertical, 0f, horizontal).normalized;
        Vector3 delta = input * moveSpeed * Time.deltaTime;

        Vector3 pos = transform.position + delta;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.z = Mathf.Clamp(pos.z, minZ, maxZ);
        transform.position = pos;
    }

    public void EnableMovement(bool value)
    {
        canMove = value;
    }
}
