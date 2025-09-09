Ask/Tell Dynamic Dialog
      Version 2.0	 

This is the Ask Tell Dynamic Dialog Asset for unity, it is for creating dynamic dialog in your games.
This is a treeless dialog system, the input is based on an Ask/Tell input system. The replies are condition based
like the bark system in left4dead. Combining those two systems creates a simple to use dialog system you can add
to your games. 

 
Create Condition Script

To make your own custom conditions you need to make a new script that inherits from condition and the virtual
Verify method must be overridden, that is where you code your condition. To create a new condition script you
make a new C# script and change it from inheriting from MonoBehaviour to Condition. This makes it a Condition
and also a Scriptable Object. You must add a create asset menu header to allow you to create an scriptable object
instance.
[CreateAssetMenu(fileName = "new Condition", menuName = "ScriptableObjects/Conditions/YourConditionName")]
where YourCondtionName is the name you want to use to select this condition from the create menu.
The Condition must override the the virtual method bool Verify(GameObject p_gameObject) in this method is where
you put your code for varifying the condition, setting the isTrue bool, and it must return isTrue.
To allow conditions to be inverted you must add in the lines:

if(inverted)
    isTrue=!isTrue;

right before you return isTrue. That will allow you to set the inverted bool in the inspector to invert your
conditions so you do not need to make opposite conditions.	Conditions

Conditions have a verify method that returns a bool, so they can be almost anything. There are a lot of conditions
defined already to get you started but you can extend and add in any condition you could need. Condition is an
abstract class inheriting from ScriptableObject, this means that all conditions are scriptable objects. Conditions
have two boolean variables isTrue and inverted, and one method bool Verify(GameObject p_gameObject).
You can make a condition for having low health or possessing a particular item, make one for the time of day or
anything relevant to your game.

 
Create Condition ScriptableObject instance

To make a new condition from an existing script just navigate to the folder you want to keep your scriptable
objects in, then right click right click in the project window and select Create, then ScriptableObject, then
Condition, then pick the condition you want to create from the list,then you just need to name it. You can invert
the condition by selecting inverted in the inspector.


Drag Condition into Condition List

Replies all have condition lists attached to them. Go in the inspector and expand Conditions if needed you select
how many conditions you want then drag and drop the conditions in the slots. You can add as many Conditions to a
reply as you want.


Dialogues

Dialog is an abstract class that inherits from ScriptableObject and contains a string used for a line of dialog.
Dialogs are for player input and come in two types questions and statements. Questions are for asking and
Statements are for telling. To make a new question or statement just right click in the project window and
select ScriptableObject from the menu and then Dialog and then Question or Statement. Then you just need to name
it and fill in the text. They can both generate a reply.


Question

Questions inherit from Dialog. You can make an instance of Question and add to your player's Questions list.


Dialog Lists

There are ScriptableObject lists for Statements, Questions and Replies. These lists allow for organizing and
separating Dialogs for different characters. StatementLists and QuestionLists are used for player dialog and
ReplyLists are for NPC dialog. A ConversationalAgent has a spot to drag in a ReplyList. The PlayerInput script
has spots for one StatementList and one QuestionList.


CoversationAgent

This is the MonoBehaviour used to house all the components. A ConversationAgent has a list of Replies a list for
short term memory and long term memory. It also contains a few methods for managing it all.
Short and Long Term Memory are both just a list of dialogs. Short term memory takes care of the current
conversation and long term memory is where short term memories are sent after conversations. Using conditions,
you can make use them to create interesting conversations. like you could have an NPC say one reply when asked
a question, and another reply if asked the same question for a second time, or if they made a particular statement
earlier in that conversation.


Statement

Statements inherit from Dialog. You can make an instance of statement and add to your player's Statements list.


Replies

Reply is an abstract class that inherits from ScriptableObject and contains a string used for a line
of dialog. Dialogs are for NPC output in response to player input, or lack of input if using time-based
input. You can make an instance of Reply and add to your NPC's Replies list.
Replies have a list of conditions which must be met to for the reply to be selected.
The list of replies is sorted by the most conditions to ensure the most appropriate reply is selected.
To make a new reply just right click in the project window and select ScriptableObject from the menu 
and then Reply. Then you just need to name it, fill in the text and the conditions. All replies should 
have at least one condition except for one default reply, if needed.


GetReply

GetReply is the method that selects the appropriate reply by comparing each of the conditions of a reply, all
conditions must be true to return a match and the method returns the 1st successful match. The replies are
sorted by the number of conditions, you can also use this behaviour to set up a default reply with no conditions,
that way when nothing matches it will fall to the default dialog. When two or more dialogs have the same number
of conditions and are all true then whichever dialog is 1st in the list will be the one selected. This means
that if you use only a few conditions than you might not get the results you want, however, the more conditions
you add the more accurate the replies, so if you are having issues like this you just need to add in more
conditions to your replies.


PlayerInput

The PlayerInput script holds the dialog lists for the player, one QuestionList and one StatementList. It also has
the Speak method for executing dialog as well as all the UI for conversations. The PlayerInput script is a great
template for implementing your own system or to use as is if it fits your needs. 


Dialog Creation Tool

Version 2.0 now includes the Dialog Creation Tool. This tool is designed to automate the process of creating
dialogs and some corresponding conditions. It also adds the newly created dialog to an appropriate dialog list.
Scriptable Objects for conditions and dialog have been moved to the resources folder so that they can be dynamically
accessed and created by the Dialog Creation Tool.
To access the dialog creation tool navigate to the DialogCreationTool folder and open the DialogCreationTool scene.
There are two sections of the Dialog Creation Tool, Player Dialog and NPC Replies.

The Player Dialog section has a Dialog Instance Name to input the name of the dialog instance, names must be unique,
if there is no Dialog Instance Name an error message will pop up, if you use a name that is already in use than the
new one will overwrite the old one when saving. A Dialog Type drop down to select the dialog type between statement
and question and under Dialog a large input field for the dialog the player will be saying. There are two toggles,
the Add to Dialog List one is to indicate if it will be automatically added to the appropriate dialog list when saved,
the Create Conditions one indicates if conditions will be automatically generated for it. Last there is a Save Dialog
button to create the new dialog and any of the asked/told conditions relative to the type of dialog selected, then
adds it to the appropriate DialogList is the Add to Dialog List toggle is selected.

The NPC Replies section is for creating replies for NPCs, the NPC dropdown is to select the reply list to add the
reply to. You can select new in the menu to create a new ReplyList and none to create the reply without adding it
to a ReplyList. The Dialog Instance Name is where you name the Instance, names must be unique, if there is no Dialog
Instance Name an error message will pop up, if you use a name that is already in use than the new one will overwrite
the old one when saving. Under Dialog a large input field for the dialog the NPC will be saying. Last there is a Save
Dialog button to create the new dialog and add it to the selected ReplyList.


For questions or bug reports you can email: logicandchaosAssets@gmail.com