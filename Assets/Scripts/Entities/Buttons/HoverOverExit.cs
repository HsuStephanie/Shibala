
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Shibala
{
    public class HoverOverExit : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI exitText;
        [SerializeField] Button exitButton;

        void Update()
        {
            if (exitButton.IsHighlighted())
            {
                exitText.gameObject.SetActive(true);
            }
            else
            exitText.gameObject.SetActive(false);
        }




    }
}
