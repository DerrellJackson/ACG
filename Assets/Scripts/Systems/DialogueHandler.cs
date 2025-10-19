using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// System for displaying and handling dialogue and dialogue options.
/// Used by <see cref="ShopNPC"/> via <see cref="InterfaceManager.dialogueSystem"/> 
/// </summary>
public class DialogueHandler : MonoBehaviour
{
    public UIScreen screen;

    [field: SerializeField] public TMP_Text Namebox { get; private set; }
    [field: SerializeField] public TMP_Text Textbox { get; private set; }
    
    [field: SerializeField] public GameObject OptionsObj { get; private set; }
    [field: SerializeField] public Button[] Options { get; private set; }

    DialogueState state = default;

    void Update()
    {
        if (state.isValid)
        {
            if (state.isLineEnded)
            {
                if (Input.GetButtonDown("Interact"))
                {
                    if ((state.CurrentBlock.options?.Length ?? 0) == 0)
                    {
                        NextLine();
                    }
                }
            }
            else
            {
                if (Input.GetButtonDown("Interact"))
                {
                    Textbox.maxVisibleCharacters = state.CurrentBlock.text.Length;
                    state.isLineEnded = true;
                    SetupOptions();
                }
                else
                {
                    int chars = (int)((Time.time - state.timer) * 20);
                    if (chars != Textbox.maxVisibleCharacters)
                    {
                        Textbox.maxVisibleCharacters = chars;
                        if (chars >= Textbox.text.Length)
                        {
                            state.isLineEnded = true;
                            SetupOptions();
                        }
                    }
                }
            }
        }
    }

    public void StartDialogue(Dialogue dialogue, System.Action onEndDialogue = null)
    {
        UIScreen.Focus(screen);

        state = new DialogueState()
        {
            isValid = true,
            dialogue = dialogue,
            onEndDialogue = onEndDialogue,
            blockIndex = -1,
            isLineEnded = false,
            timer = Time.time
        };

        Namebox.text = dialogue.name;

        NextLine();
    }

    public void DisplayNextSentence() 
    {
        if (state.isValid && state.isLineEnded)
        {
            if ((state.CurrentBlock.options?.Length ?? 0) == 0)
            {
                NextLine();
            }
        }
    }

    void SetupOptions()
    {
        int i;
        int length = state.CurrentBlock.options?.Length ?? 0;
        for (i = 0; i < length; i++)
        {
            Options[i].onClick.RemoveAllListeners();

            Options[i].gameObject.SetActive(true);
            Options[i].GetComponentInChildren<TMP_Text>().text = state.CurrentBlock.options[i].text;

            if (state.CurrentBlock.options[i].action == null)
                Options[i].onClick.AddListener(() => NextLine());
            else
            {
                DialogueOption dialogueOption = state.CurrentBlock.options[i];
                Options[i].onClick.AddListener(() => { dialogueOption.action(this); });
            }
        }
        
        for (; i < Options.Length; i++)
        {
            Options[i].gameObject.SetActive(false);
        }

        OptionsObj.SetActive(length > 0);
    }

    bool NextLine()
    {
        OptionsObj.SetActive(false);

        state.isLineEnded = false;
        state.blockIndex++;
        if (state.blockIndex >= state.dialogue.blocks.Length)
        {
            UIScreen.activeScreen.Back();
            state.onEndDialogue?.Invoke();
            state = default;
            return false;
        }

        Textbox.maxVisibleCharacters = 0;
        Textbox.text = state.CurrentBlock.text;
        state.timer = Time.time;
        
        return true;
    }

    public void SetLine(int index)
    {
        OptionsObj.SetActive(false);

        state.isLineEnded = false;
        state.blockIndex = index;
        state.timer = Time.time;

        Textbox.maxVisibleCharacters = 0;
        Textbox.text = state.CurrentBlock.text;
        state.timer = Time.time;
    }
}

#region Runtime Dialogue

public struct Dialogue
{
    public string name;
    public DialogueBlock[] blocks;
}

public struct DialogueBlock
{
    public string text;
    public DialogueOption[] options;
}

public struct DialogueOption
{
    public string text;
    public OptionAction action;
}

public delegate void OptionAction(DialogueHandler state);

public struct DialogueState
{
    public bool isValid;
    public Dialogue dialogue;
    public System.Action onEndDialogue;

    public int blockIndex;
    public bool isLineEnded;
    public float timer;

    public readonly ref DialogueBlock CurrentBlock => ref dialogue.blocks[blockIndex];
}

#endregion

#region Serialized Dialogue

[System.Serializable]
public class DialogueObject
{
    [SerializeField] string name;
    [SerializeField] DialogueBlock[] dialogueBlocks;

    public Dialogue GetDialogue()
    {
        global::DialogueBlock[] blocks = new global::DialogueBlock[dialogueBlocks.Length];
        for (int i = 0; i < blocks.Length; i++) blocks[i] = dialogueBlocks[i].GetDialogueBlock();

        return new() { name = name, blocks = blocks };
    }


    [System.Serializable]
    public class DialogueBlock
    {
        [SerializeField, TextArea(3, 5)] string text;
        [SerializeField] DialogueOption[] options;

        public global::DialogueBlock GetDialogueBlock()
        {
            global::DialogueOption[] opts = new global::DialogueOption[options.Length];
            for (int i = 0; i < opts.Length; i++) opts[i] = options[i].GetDialogueOption();

            return new() { text = text, options = opts };
        }
    }

    [System.Serializable]
    public class DialogueOption
    {
        [SerializeField] string text;
        [SerializeField] UnityEngine.Events.UnityEvent<DialogueHandler> onSelected;

        public global::DialogueOption GetDialogueOption()
        {
            return new()
            {
                text = text,
                action = onSelected.GetPersistentEventCount() == 0 ? null : state => onSelected.Invoke(state)
            };
        }
    }
}


#endregion