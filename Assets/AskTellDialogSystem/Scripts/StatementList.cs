using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "new Statement List", menuName = "ScriptableObjects/DialogLists/StatementList")]
public class StatementList : ScriptableObject
{
    public List<Statement> statements;
}
