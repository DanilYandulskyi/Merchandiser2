using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

public class DialogCreationTool : MonoBehaviour
{
    [Header("Assign your player dialog lists here:")]
    [SerializeField]
    StatementList playerStatements;
    [SerializeField]
    QuestionList playerQuestions;

    [Header("Player Statements and Questions")]
    [SerializeField]
    InputField instanceNamePlayer;
    [SerializeField]
    Dropdown listDropDownPlayer;
    [SerializeField]
    InputField dialogPlayer;
    [SerializeField]
    Toggle saveToList;
    [SerializeField]
    Toggle createConditions;

    [Header("NPC Replies")]
    [SerializeField]
    InputField instanceNameNPC;
    [SerializeField]
    Dropdown listDropDownNPC;
    [SerializeField]
    InputField dialogNPC;
    [SerializeField]
    Text conditions;
    [SerializeField]
    Dropdown conditionDropDown;

    [Header("Pop Ups")]
    [SerializeField]
    GameObject newNPCPopUp;
    [SerializeField]
    InputField newNPCName;
    [SerializeField]
    GameObject errorPopUp;
    [SerializeField]
    Text errorText;

    List<Condition> allConditions = new List<Condition>();
    Dictionary<string, Condition> conditionsSelected = new Dictionary<string, Condition>();

    List<Dialog> allDialogs = new List<Dialog>();

    List<ReplyList> NPCs;

    string conditionPath = "Conditions/";
    string dialogPath = "";
    string npcPath = "ReplyLists/";

    private void Start()
    {
        LoadConditions();
        LoadNPCs();
    }

    public void LoadConditions()
    {
        allConditions = new List<Condition>();
        allConditions.AddRange(Resources.LoadAll<Condition>(conditionPath));

        conditionDropDown.options.Clear();
        foreach (Condition c in allConditions)
        {
            conditionDropDown.options.Add(new Dropdown.OptionData() { text = c.name });
        }
        conditionDropDown.options.Add(new Dropdown.OptionData() { text = "clear all" });
        conditionDropDown.options.Add(new Dropdown.OptionData() { text = "cancel" });

        conditionDropDown.RefreshShownValue();
        conditionDropDown.value = conditionDropDown.options.Count - 1;
    }

    public void LoadNPCs()
    {
        NPCs = new List<ReplyList>();
        NPCs.AddRange(Resources.LoadAll<ReplyList>(dialogPath));

        listDropDownNPC.options.Clear();

        foreach (ReplyList replyList in NPCs)
        {
            listDropDownNPC.options.Add(new Dropdown.OptionData() { text = replyList.name });
        }
        listDropDownNPC.options.Add(new Dropdown.OptionData() { text = "new NPC" });
        listDropDownNPC.options.Add(new Dropdown.OptionData() { text = "none" });

        listDropDownNPC.RefreshShownValue();
        listDropDownNPC.value = listDropDownNPC.options.Count - 1;
    }

    public void ButtonSaveNPC()
    {
        //create new replyList named for npc popup
        ReplyList rl = ScriptableObject.CreateInstance<ReplyList>();
        rl.replies = new List<Reply>();
        //save it in NPCPath
        string path = "Assets/AskTellDialogSystem/Resources/ReplyLists/" + newNPCName.text + ".asset";
        //save
        AssetDatabase.CreateAsset(rl, path);
        AssetDatabase.SaveAssets();
        //reload NPCs
        LoadNPCs();
    }

    public void ButtonNewPlayerDialog()
    {
        instanceNamePlayer.text = "";
        dialogPlayer.text = "";
    }

    public void ButtonNewNPCDialog()
    {
        instanceNameNPC.text = "";
        dialogNPC.text = "";
        conditions.text = "";
        conditionsSelected.Clear();
    }

    public void OnSelectCondition()
    {
        if (conditionDropDown.value == conditionDropDown.options.Count - 1)
            return;

        if (conditionDropDown.value == conditionDropDown.options.Count - 2)
        {
            conditionsSelected.Clear();
            UpdateText();
            conditionDropDown.value = conditionDropDown.options.Count - 1;
            return;
        }

        if (conditionDropDown.value > allConditions.Count)
        {
            print("ERROR! dropdown value exceepds condition count");
            print(conditionDropDown.value + " / " + allConditions.Count);
            return;
        }

        //add
        if (!conditionsSelected.ContainsValue(allConditions[conditionDropDown.value]))
        {
            conditionsSelected.Add(allConditions[conditionDropDown.value].name, allConditions[conditionDropDown.value]);
        }
        //remove
        else
        {
            conditionsSelected.Remove(allConditions[conditionDropDown.value].name);
        }

        UpdateText();
        conditionDropDown.value = conditionDropDown.options.Count - 1;
    }

    public void OnSelectNPCList()
    {
        //if select new NPC
        if (listDropDownNPC.value == listDropDownNPC.options.Count - 2)
        {
            newNPCPopUp.SetActive(true);
            listDropDownNPC.value = listDropDownNPC.options.Count - 1;
        }
    }

    public void UpdateText()
    {
        conditions.text = "";
        foreach (KeyValuePair<string, Condition> entry in conditionsSelected)
        {
            conditions.text += entry.Key + "\n";
        }
    }

    public void ButtonSavePlayerDialog()
    {
        if (instanceNamePlayer.text.CompareTo("") == 0)
        {
            errorPopUp.SetActive(true);
            errorText.text = "Enter Player Dialog Instance Name!";
            return;
        }

        switch (listDropDownPlayer.value)
        {
            case 0://statement
                //create dialog instance
                Statement s = ScriptableObject.CreateInstance<Statement>();
                //set text
                s.text = dialogPlayer.text;
                //path
                string statementPath = "Assets/AskTellDialogSystem/Resources/Statements/" + instanceNamePlayer.text + ".asset";
                //save
                AssetDatabase.CreateAsset(s, statementPath);
                AssetDatabase.SaveAssets();
                //add to statement list
                if (saveToList.isOn)
                    playerStatements.statements.Add(s);

                if (!createConditions.isOn)
                    break;
                //create condition
                ConditionTold ct = ScriptableObject.CreateInstance<ConditionTold>();
                ct.told = s;
                //save
                string toldPath = "Assets/AskTellDialogSystem/Resources/Conditions/told" + instanceNamePlayer.text + ".asset";
                AssetDatabase.CreateAsset(ct, toldPath);
                AssetDatabase.SaveAssets();

                ct = ScriptableObject.CreateInstance<ConditionTold>();
                ct.told = s;
                ct.inverted = true;
                //save
                toldPath = "Assets/AskTellDialogSystem/Resources/Conditions/notTold" + instanceNamePlayer.text + ".asset";
                AssetDatabase.CreateAsset(ct, toldPath);
                AssetDatabase.SaveAssets();

                //reload conditions
                LoadConditions();
                break;
            case 1://question
                //create dialog instance
                Question q = ScriptableObject.CreateInstance<Question>();
                //set text
                q.text = dialogPlayer.text;
                //save
                string questionPath = "Assets/AskTellDialogSystem/Resources/Questions/" + instanceNamePlayer.text + ".asset";
                AssetDatabase.CreateAsset(q, questionPath);
                AssetDatabase.SaveAssets();
                //add to question list
                if (saveToList.isOn)
                    playerQuestions.questions.Add(q);

                if (!createConditions.isOn)
                    break;
                //create condition
                ConditionAsked ca = ScriptableObject.CreateInstance<ConditionAsked>();
                ca.asked = q;
                //save
                string askedPath = "Assets/AskTellDialogSystem/Resources/Conditions/asked" + instanceNamePlayer.text + ".asset";
                AssetDatabase.CreateAsset(ca, askedPath);
                AssetDatabase.SaveAssets();

                ca = ScriptableObject.CreateInstance<ConditionAsked>();
                ca.asked = q;
                ca.inverted = true;
                //save
                askedPath = "Assets/AskTellDialogSystem/Resources/Conditions/notAsked" + instanceNamePlayer.text + ".asset";
                AssetDatabase.CreateAsset(ca, askedPath);
                AssetDatabase.SaveAssets();
                //reload conditions
                LoadConditions();
                break;
            default:
                break;
        }
    }

    public void ButtonSaveNPCDialog()
    {
        if (instanceNameNPC.text.CompareTo("") == 0)
        {
            errorPopUp.SetActive(true);
            errorText.text = "Enter Dialog Instance Name!";
            return;
        }

        //create dialog instance
        Reply r = ScriptableObject.CreateInstance<Reply>();
        //set text
        r.text = dialogNPC.text;
        //save conditions
        r.conditions = new List<Condition>();
        if (conditionsSelected.Count > 0)
            r.conditions.AddRange(conditionsSelected.Values);
        string replyPath = "Assets/AskTellDialogSystem/Resources/Replies/" + instanceNameNPC.text + ".asset";
        //save
        AssetDatabase.CreateAsset(r, replyPath);
        AssetDatabase.SaveAssets();

        //add to NPC
        if (listDropDownNPC.value != listDropDownNPC.options.Count - 1)
            NPCs[listDropDownNPC.value].replies.Add(r);
    }
}