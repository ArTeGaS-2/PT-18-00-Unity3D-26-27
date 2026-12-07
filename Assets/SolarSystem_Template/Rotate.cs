using UnityEngine;

public class Rotate : MonoBehaviour
{
    public Vector3 rotateVector;

    private void FixedUpdate()
    {
        transform.Rotate(rotateVector);
    }
}
