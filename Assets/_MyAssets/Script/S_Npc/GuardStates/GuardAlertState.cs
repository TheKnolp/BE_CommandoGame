using UnityEngine;
using UnityEngine.SceneManagement;

public class GuardAlertState : GuardBaseState
{
    public GuardAlertState(GuardController guard) : base(guard)
    {
    }

    public override void Enter()
    {
        Debug.Log("I need to check position");
        Guard.lastKnownPosition = Guard.Target.position;
    }

    public override void Exit()
    {
        Debug.Log("It was prbly nothing");
    }

    public override void Tick()
    {
        Guard.GoToLastPlPosition();
    }
}
