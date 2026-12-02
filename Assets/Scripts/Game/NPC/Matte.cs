using UnityEngine;

public class Matte : Npc
{
    [SerializeField] private BackgroundSettings backgroundSetting;
    [SerializeField] private Transform targetPoint;
    private bool moved;
    protected override DialogueData GetDialogue()
    {
        if(dialogueDatas.Length == 0) return null;
        if(hasTalked && dialogueDatas.Length > 2)
        {
            if (moved) return dialogueDatas[3];
            if(GameState.Instance.mattesTutorial) return dialogueDatas[1];
            else return dialogueDatas[2];
        }
        return dialogueDatas[0];
    }
    protected override void OnDialogueFinished()
    {
        if (!GameState.Instance.mattesTutorial || moved) return;
        moved = true;
        backgroundSetting.RunTransition(() => transform.position = targetPoint.position);
        
    }
    }
