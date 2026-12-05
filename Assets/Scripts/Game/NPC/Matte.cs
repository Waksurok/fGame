using UnityEngine;

public class Matte : Npc
{
    [SerializeField] private Transform targetPoint1;
    [SerializeField] private Transform targetPoint2;
    private enum MatteState {FirstMeet, Waiting, TrainingTutorial, ObjectTutorial}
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
                    else return FindDialogueByName(GameState.Instance.GetFlag(Flags.TrainingDollKilled) ? "TrainingDollDied": "TrainingDollMercied");
                }
                return FindDialogueByName("MatteTrainingArea");
            case MatteState.Waiting:
                return FindDialogueByName("MatteWaiting");
            case MatteState.ObjectTutorial:
                return FindDialogueByName("FindMyThings");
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
                    state = MatteState.ObjectTutorial;
                    StartFindingMattesThings();
                }
                break;
            case MatteState.TrainingTutorial:
                if (choice == Choice.Yes){}
                else if (choice == Choice.No)
                {
                    state = MatteState.ObjectTutorial;
                    StartFindingMattesThings();
                }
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
