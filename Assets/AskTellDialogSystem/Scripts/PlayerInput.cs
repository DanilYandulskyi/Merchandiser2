using UnityEngine;
using UnityEngine.UI;

public class PlayerInput : MonoBehaviour
{
    [Header("Name")]
    public string playerName;
    [Header("Player Questions")]
    public QuestionList questions;
    [Header("Player Statements")]
    public StatementList statements;

    [Header("Player Input")]
    //buttons
    [SerializeField]
    private Button ask;
    [SerializeField]
    private Button tell;
    [SerializeField]
    private Button dismiss;
    //menues
    public Transform askMenu;
    public Transform tellMenu;
    //dialog
    public Text conversation;

    [HideInInspector]
    public ConversationAgent speakingTo;

    GameObject dialogUI;

    [Header("Player Dialog Definitions")]
    [SerializeField]
    private Sprite dialogImage;
    [SerializeField]
    private Font dialogFont;
    [SerializeField]
    private Color dialogColor;
    [SerializeField]
    private int dialogMinTextSize;
    [SerializeField]
    private int dialogMaxTextSize;
    [SerializeField]
    private bool useNames;
    [SerializeField]
    private bool clearDialog;

    private void Start()
    {
        askMenu.gameObject.SetActive(false);
        tellMenu.gameObject.SetActive(false);

        //print(questions.questions.Count);
        foreach (Question q in questions.questions)
        {
            GameObject go = new GameObject();
            go.name = "question";
            go.transform.SetParent(askMenu);
            go.AddComponent<LayoutElement>();

            VerticalLayoutGroup vg = go.AddComponent<VerticalLayoutGroup>();
            vg.padding.top = 5;
            vg.padding.left = 5;
            vg.padding.right = 5;
            vg.padding.bottom = 5;

            Image image = go.AddComponent<Image>();
            image.sprite = dialogImage;

            Button button = go.AddComponent<Button>();
            button.onClick.AddListener(delegate { Speak(q); });

            GameObject goText = new GameObject();
            Text text = goText.AddComponent<Text>();
            text.transform.SetParent(go.transform);
            text.text = q.text;
            text.font = dialogFont;
            text.color = dialogColor;
            text.alignment = TextAnchor.UpperLeft;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = dialogMinTextSize;
            text.resizeTextMaxSize = dialogMaxTextSize;
        }

        print(statements.statements.Count);
        foreach (Statement s in statements.statements)
        {
            GameObject go = new GameObject();
            go.name = "statement";
            go.transform.SetParent(tellMenu);
            go.AddComponent<LayoutElement>();

            VerticalLayoutGroup vg = go.AddComponent<VerticalLayoutGroup>();
            vg.padding.top = 5;
            vg.padding.left = 5;
            vg.padding.right = 5;
            vg.padding.bottom = 5;

            Image image = go.AddComponent<Image>();
            image.sprite = dialogImage;

            Button button = go.AddComponent<Button>();
            button.onClick.AddListener(delegate { Speak(s); });

            GameObject goText = new GameObject();
            Text text = goText.AddComponent<Text>();
            text.transform.SetParent(go.transform);
            text.text = s.text;
            text.font = dialogFont;
            text.color = dialogColor;
            text.alignment = TextAnchor.UpperLeft;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = dialogMinTextSize;
            text.resizeTextMaxSize = dialogMaxTextSize;
        }

        dialogUI = transform.parent.gameObject;
    }

    public void ButtonAsk()
    {
        //bring up questions
        askMenu.gameObject.SetActive(true);
    }
    public void ButtonTell()
    {
        //bring up things to say
        tellMenu.gameObject.SetActive(true);
    }
    public void ButtonDismiss()
    {
        dialogUI.SetActive(false);
        conversation.text = "";
        if (speakingTo == null)
            return;
        speakingTo.MoveToLongTerm();
        speakingTo = null;
    }
    public void Speak(Dialog p_dialog)
    {
        if (clearDialog)
            conversation.text = "";
        conversation.text += "\n";
        if (useNames)
            conversation.text += playerName + ": ";
        conversation.text += p_dialog.text + "\n";
        speakingTo.shortTermMemory.Add(p_dialog);
        askMenu.gameObject.SetActive(false);
        tellMenu.gameObject.SetActive(false);
        //get reply
        if (speakingTo.replies.replies.Count > 0)
        {
            Reply reply = speakingTo.GetReply();
            conversation.text += "\n";
            if (useNames)
                conversation.text += speakingTo.agentName + ": ";
            conversation.text += reply.text + "\n";
        }
        conversation.text += "\n";
    }
}