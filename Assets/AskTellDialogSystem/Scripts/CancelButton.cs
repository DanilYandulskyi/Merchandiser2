using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CancelButton : MonoBehaviour
{

    public void ButtonCancel()
    {
        transform.parent.gameObject.SetActive(false);
    }
}
