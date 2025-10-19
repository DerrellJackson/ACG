using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestsHandler : MonoBehaviour
{
    public UIScreen screen;
    public Transform questItemHolder;
    public Quest[] quests;

    readonly Dictionary<InventoryItem, Quest> activeQuestDict = new();
    readonly Dictionary<Quest, QuestItemUI> questUIsDict = new();

    public void Init(Inventory inventory)
    {
        questItemHolder.DestroyChildren();
        activeQuestDict.Clear();
        questUIsDict.Clear();

        foreach (var q in quests)
        {
            activeQuestDict.Add(q.QuestItem, q);
            questUIsDict.Add(q, Instantiate(ResourcesManager.instance.questItemUIPrefab, questItemHolder).Init(q));
        }
        inventory.OnItemAdded += InventoryItemAddedCallback;
    }

    public void InventoryItemAddedCallback(InventoryItem item)
	{
        if (activeQuestDict.TryGetValue(item, out Quest quest))
        {
            if (questUIsDict.TryGetValue(quest, out QuestItemUI ui))
            {
                ui.MarkCompleted();
            }
            activeQuestDict.Remove(item);
        }
	}
}
