using UnityEngine;
using TMPro;
using System.Collections;

namespace Shibala
{
    
    public class ChangeColor : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI text;
         // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
        
        }
        
        IEnumerator TimeForColorChange()
        {
            
            yield return new WaitForSeconds(1f);
            text.color = Color.blue;
        }
    }
}
