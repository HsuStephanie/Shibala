using System.Collections;
using UnityEngine;

namespace Shibala
{
    [RequireComponent(typeof(Light))]
    public class LightFlicker : MonoBehaviour
    {
        [SerializeField] float maxEmission = 50f;
        [SerializeField] float minEmission = 25f;
        
        // Update is called once per frame
        void Start()
        {
            StartCoroutine(RandomFlicker());
        }

        IEnumerator RandomFlicker()
        {
            gameObject.GetComponent<Light>().intensity = Random.Range(minEmission, maxEmission);
            yield return new WaitForSeconds(.1f);
            gameObject.GetComponent<Light>().intensity = Random.Range(minEmission, maxEmission);
            yield return new WaitForSeconds(.2f);
            gameObject.GetComponent<Light>().intensity = Random.Range(minEmission, maxEmission);
            yield return new WaitForSeconds(1f);

            StartCoroutine(RandomFlicker());
            


        }
    }
}
