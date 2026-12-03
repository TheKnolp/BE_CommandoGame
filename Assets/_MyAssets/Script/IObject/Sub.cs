using UnityEngine;

public class Sub : MonoBehaviour, IInteractable
{

    [SerializeField]
    GuardController[] controller;
    public bool CanInteract(GameObject interactor)
    {
        if(interactor.GetComponent<Interaction>().hasExplosive)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void Interact(GameObject interactor)
    {
        for (int i=0;  i < controller.Length; i++)
        {
            controller[i].alarmOn = true;
        }
        print("HasCompletObjective");
        interactor.GetComponent<Interaction>().hasCompletOBJ = true;
    }
}
