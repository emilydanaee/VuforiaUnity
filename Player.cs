using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField]
    private float speed = 5f;
    public FixedJoystick fixedJoystick;
    [SerializeField]
    private Rigidbody rb;


    public void FixedUpdate()
    {
        Vector3 newPosition = rb.position + new Vector3(fixedJoystick.Horizontal, 0.0f, fixedJoystick.Vertical) * speed * Time.fixedDeltaTime;
        rb.MovePosition(newPosition);
    }
}
