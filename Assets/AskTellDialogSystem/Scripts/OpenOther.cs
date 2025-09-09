using UnityEngine;

public class OpenOther : MonoBehaviour
{
    [SerializeField]
    GameObject other;

    public void Open()
    {
        other.gameObject.SetActive(false);
    }
}
