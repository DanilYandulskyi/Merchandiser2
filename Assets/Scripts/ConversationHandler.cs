using UnityEngine;
using System.Collections;
using DialogueEditor;
using TMPro;
using UnityEngine.UI;

public class ConversationHandler : MonoBehaviour
{
    [SerializeField] private NPCConversation _dialog;
    [SerializeField] private GamePlayer _player;
    [SerializeField] private TextMeshProUGUI _speech;
    [SerializeField] private TextMeshProUGUI _name;
    [SerializeField] private Image _dialogPanel;
    [SerializeField] private ConversationIconAnimator _iconAnimator;

    [SerializeField] private float _animationDuration;

    private void Start()
    {
        StartCoroutine(WaitForDelay());
    }

    private void Update()
    {
        if (ConversationManager.Instance.IsConversationActive == false)
        {
            _player.ResumeGame();   
        }
    }

    private IEnumerator PlaySpawnAnimation()
    {
        _iconAnimator.PlaySpawnAnimation();
        yield return new WaitForSeconds(1);
    }

    private IEnumerator WaitForDelay()
    {
        yield return new WaitForSeconds(2);

        ConversationManager.Instance.StartConversation(_dialog);
        StartCoroutine(PlaySpawnAnimation());
    }
}
