using UnityEngine;

public class StartDialog : MonoBehaviour
{
    [SerializeField]
    private GameObject dialogUI;
    [SerializeField]
    private PlayerInput playerInput;
    ConversationAgent agent;

    private void Start()
    {
        dialogUI.SetActive(false);
        agent = GetComponent<ConversationAgent>();
    }

    public void ButtonOpenDialogUI()
    {
        playerInput.speakingTo = agent;
        dialogUI.SetActive(true);
        //playerInput.Speak(playerInput.greeting);
    }
}