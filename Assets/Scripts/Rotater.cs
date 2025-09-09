using UnityEngine;

public class Rotater : MonoBehaviour
{
    private void Update()
    {
        transform.Rotate(new Vector3(0, 0.2f, 0));
    }
}
