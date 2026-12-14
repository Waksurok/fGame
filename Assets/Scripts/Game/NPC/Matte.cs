using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Matte : Npc
{
    [SerializeField] private Chest[] chests = new Chest[5];
    [SerializeField] private List<ItemData> items = new List<ItemData>();
    [SerializeField] private Transform targetPoint1;
    [SerializeField] private Transform targetPoint2;
    [SerializeField] private GameObject temporaryBarrier;
    private enum MatteState {FirstMeet, Waiting, TrainingTutorial, HelpMatte, FindItems}
    private MatteState state = MatteState.FirstMeet;
    
    protected override DialogueData GetDialogue()
    {
        switch (state)
        {
            case MatteState.FirstMeet:
                return FindDialogueByName("MatteFirstMeet");
            case MatteState.TrainingTutorial:
                if (GameState.Instance.GetFlag("BattleWithTrainingDoll"))
                {
                    if (GameState.Instance.GetFlag("DiedByTrainingDoll"))
                        {
                            return FindDialogueByName("DiedByTrainingDoll");
                        }
                    if (GameState.Instance.GetFlag(Flags.TrainingDollKilled))
                    {
                        GameState.Instance.chosenState = Choice.No;
                        return FindDialogueByName("TrainingDollDied");
                    }
                    if (!GameState.Instance.GetFlag(Flags.TrainingDollKilled)) return FindDialogueByName("TrainingDollMercied");
                }
                return FindDialogueByName("MatteTrainingArea");
            case MatteState.Waiting:
                return FindDialogueByName("MatteWaiting");
            case MatteState.HelpMatte:
                foreach (var item in chests)
                {
                    item.canInteract = true;
                }
                state = MatteState.FindItems;
                return FindDialogueByName("FindMyThings");
            case MatteState.FindItems:
                List<ItemData> _items = new List<ItemData>();
                for (int i = 0; i < items.Count; i++)
                {
                    if (GameState.Instance.inventory.TryRemove(items[i]))
                    {
                        _items.Add(items[i]);
                    }
                }
                foreach (var item in _items)
                {
                    items.Remove(item);
                }
                DialogueData dialogueData = FindDialogueByName("MatteThanking");
                dialogueData.lines[0].text = $"Осталось еще {items.Count}. Спасибо, что помогаешь)";
                if (items.Count <= 1)
                {
                    temporaryBarrier.SetActive(false);
                }
                return dialogueData;
        }
        return null;
    }
    protected override void OnDialogueFinished()
    {
        var choice = GameState.Instance.chosenState;
        GameState.Instance.chosenState = Choice.None;
        switch (state)
        {
            case MatteState.FirstMeet:
                if (choice == Choice.Yes) StartTraining();
                else if (choice == Choice.No) state = MatteState.Waiting;
                break;
            case MatteState.Waiting:
                if (choice == Choice.Yes) StartTraining();
                else if (choice == Choice.No) 
                {
                    state = MatteState.HelpMatte;
                    StartFindingMattesThings();
                }
                break;
            case MatteState.TrainingTutorial:
                if (choice == Choice.Yes){}
                else if (choice == Choice.No)
                {
                    state = MatteState.HelpMatte;
                    StartFindingMattesThings();
                }
                break;
            case MatteState.HelpMatte:
                break;
        }
        GameState.Instance.SetFlag(Flags.DiedByTrainingDoll, false);
    }

    private void StartTraining()
    {
        Consts.backgroundSettings.RunTransition(() =>
        {
            transform.position = targetPoint1.position;
            state = MatteState.TrainingTutorial;
        });
    }
    private void StartFindingMattesThings()
    {
        Consts.backgroundSettings.RunTransition(() =>
        {
            transform.position = targetPoint2.transform.position;
        });
    }
}
