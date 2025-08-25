using UnityEngine;

public class Mover : MonoBehaviour
{
    public Rigidbody body;
    void Update()
    {
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Rotate(0, -25 * Time.deltaTime, 0);
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.Rotate(0, 25 * Time.deltaTime, 0);
        }
        if (Input.GetKey(KeyCode.UpArrow))
        {
            body.AddForce(transform.forward,ForceMode.VelocityChange);
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            body.AddForce(-transform.forward, ForceMode.VelocityChange);
        }
    }
}
