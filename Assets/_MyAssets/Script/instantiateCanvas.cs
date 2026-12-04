using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class instantiateCanvas : MonoBehaviour
{
    [SerializeField]
    Image cherckerExplo;
    [SerializeField]
    Image cherckerSub;
    [SerializeField]
    TextMeshProUGUI alertTxt;
    private void Awake()
    {
        alertTxt.enabled = false;
        cherckerSub.enabled = false;
        cherckerExplo.enabled = false;
    }
}
