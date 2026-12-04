using UnityEngine;
using UnityEngine.UI;

public class Explo : MonoBehaviour, IInteractable
{
    [SerializeField]
    Image check;
    public bool CanInteract(GameObject interactor)
    {
        return true;
    }

    public void Interact(GameObject interactor)
    {
        print("Has grab Explosive");
        check.enabled =true;
        Destroy(this.gameObject);
    }
}
