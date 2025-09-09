using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "new Question List", menuName = "ScriptableObjects/DialogLists/QuestionList")]
public class QuestionList : ScriptableObject
{
    public List<Question> questions;
}
