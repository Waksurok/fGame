using UnityEngine;

public class Matte : Npc
{
    [SerializeField] private Transform targetPoint1;
    private enum MatteState {FirstMeet, None, Waiting, TrainingTutorial}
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
        }
        return null;
    }
    protected override void OnDialogueFinished()
    {
        if (GameState.Instance.choosedState == Choosed.Yes)
        {
            Consts.backgroundSettings.RunTransition(() => {
                    gameObject.transform.position = targetPoint1.transform.position;
                    state = MatteState.TrainingTutorial;
                });
            GameState.Instance.choosedState = Choosed.None;
        }
        if (GameState.Instance.choosedState == Choosed.No)
        {
            state = MatteState.Waiting;
            GameState.Instance.choosedState = Choosed.None;
        }
        GameState.Instance.SetFlag("DiedByTrainingDoll", false);
    }
    }
