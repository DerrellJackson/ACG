using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestItemUI : MonoBehaviour
{
    public Image border, box;
    public GameObject tickObj;
    public Color completeCol;
    public TMP_Text questText;

    [HideInInspector] public Quest quest; //set in Init at runtime

    public QuestItemUI Init(Quest quest)
    {
        this.quest = quest;
        questText.text = quest.DisplayText;
        return this;
    }

    public void MarkCompleted()
    {
        border.color = completeCol;
        questText.color = completeCol;
        border.color = completeCol;
        box.color = completeCol;
        tickObj.SetActive(true);
        AudioManager.Play("successUI", AudioManager.MixerTarget.UI);
    }
}
