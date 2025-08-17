using UnityEngine;
using PixelBattleText;


public class TestingPixelBattleText : MonoBehaviour
{
    [SerializeField] private  TextAnimation _textAnimation;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            PixelBattleTextController.DisplayText("Hello World!",
            _textAnimation, Vector3.one * 0.5f);

        }
    }
}
