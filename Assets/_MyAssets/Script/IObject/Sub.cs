using UnityEngine;
using UnityEngine.UI;

public class Sub : MonoBehaviour, IInteractable
{

    [SerializeField]
    GuardController[] controller;
    [SerializeField]
    Image check;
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
        check.enabled = true;
        print("HasCompletObjective");
        interactor.GetComponent<Interaction>().hasCompletOBJ = true;
    }
}
