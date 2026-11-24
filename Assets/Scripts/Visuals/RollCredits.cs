using System.Collections;
using TMPro;
using UnityEngine;


namespace Shibala
{
    public class RollCredits : MonoBehaviour
    {
        [SerializeField] Vector3 endPosition = new Vector3(0f, 572f, 0f);
        [SerializeField] float speed = 1f;
        [SerializeField] Transform currentPos;

        //Fade
        [SerializeField] TextMeshProUGUI text;
        Color _color;
        float _fadeDuration = 3f;
        bool _fading;


        void Awake()
        {
            currentPos.localPosition = gameObject.transform.localPosition;
            _color = text.color;
            _fading = false;

        }

        void OnEnable()
        {
            MoveTowardsEndPoint();
        }

        void MoveTowardsEndPoint()
        {

            Vector3 pos = currentPos.localPosition;

            if (pos.y >= endPosition.y)
            {
                pos.y = endPosition.y;
                currentPos.localPosition = pos;

                if (!_fading)
                {
                    _fading = true;
                    StartCoroutine(FadeOut());
                }
                return;
            }

            pos.y = Mathf.MoveTowards(pos.y, endPosition.y, speed * Time.deltaTime);
            currentPos.localPosition = pos;
        }

        IEnumerator FadeOut()
        {
            yield return new WaitForSeconds(2f);

            Color c = text.color;
            float elapsed = 0f;

            while (elapsed < _fadeDuration)
            {
                elapsed += Time.deltaTime;
                c.a = Mathf.Lerp(1f, 0f, elapsed / _fadeDuration);
                text.color = c;
                yield return null;
            }

            c.a = 0f;
            text.color = c;
        }

    }
}
