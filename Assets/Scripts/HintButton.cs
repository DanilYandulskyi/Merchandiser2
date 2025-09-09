using System;
using UnityEngine;

public class HintButton : MonoBehaviour
{
    public event Action HintClicked;

    private void OnMouseDown()
    {
        HintClicked?.Invoke();
    }
}
