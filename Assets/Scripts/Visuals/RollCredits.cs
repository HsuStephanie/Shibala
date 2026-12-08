using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms;


namespace Shibala
{
    public class RollCredits : MonoBehaviour
    {
        [SerializeField] Vector3 endPosition = new Vector3(0f, 572f, 0f);
        [SerializeField] float speed = 50f;
        [SerializeField] Transform currentPos;
        [SerializeField] TextMeshProUGUI creditText;

        Vector3 _startPos;

        //Fade

        Color _color;
        float _fadeDuration = 3f;
        bool _fading;
        bool _creditsPaused;
        Coroutine _fadeRoutine;



        void Awake()
        {
            if (currentPos == null) currentPos = transform;
            _startPos = currentPos.localPosition; // capture VALUE, not reference
            _color = creditText.color;

            FillText();
        }

        void OnEnable()
        {
            ResetCredit();

        }
        void Update()
        {
            MoveTowardsEndPoint();
        }

        public void PauseCredits()
        {
            if (!_creditsPaused)
            {
                _creditsPaused = true;
                Time.timeScale = 0;
            }
            else
            {
                _creditsPaused = false;
                Time.timeScale = 1;
            }
        }
        void MoveTowardsEndPoint()
        {
            Debug.Log("Credits moving");
            Vector3 pos = currentPos.localPosition;

            if (pos.y >= endPosition.y)
            {
                pos.y = endPosition.y;
                currentPos.localPosition = pos;

                if (!_fading)
                {
                    _fading = true;
                    _fadeRoutine = StartCoroutine(FadeOut());

                }
                return;
            }

            pos.y = Mathf.MoveTowards(pos.y, endPosition.y, speed * Time.deltaTime);
            currentPos.localPosition = pos;
        }

        IEnumerator FadeOut()
        {
            yield return new WaitForSeconds(2f);

            Color c = creditText.color;
            float elapsed = 0f;

            while (elapsed < _fadeDuration)
            {
                elapsed += Time.deltaTime;
                c.a = Mathf.Lerp(1f, 0f, elapsed / _fadeDuration);
                creditText.color = c;
                yield return null;
            }

            c.a = 0f;
            creditText.color = c;
        }

        void ResetCredit()
        {
            if (_fadeRoutine != null) StopCoroutine(_fadeRoutine);
            _fading = false;
            currentPos.localPosition = _startPos;
            creditText.color = _color;
            _creditsPaused = false;
        }

        void FillText()
        {
            creditText.text =

@"Shibala was made by Stephanie Hsu

Shibala rules made with assistance by my parents Liwan and Joey Hsu

Visuals
Font Lacquer Designed by Niki Polyocan, Eli Block
Main Menu image CC0 licensed photo by Mohammad Adil Morshed from the WordPress Photo Directory.


Music and Audio
City Center Sound Effects by Joel Suarez from Pixabay
Birds Sound Effect by Jurij from Pixabay
Taipei MRT Broadcast Sound Effect by Peter Lin from Pixabay
Sunsides by Mykhailo Kyryliuk from Pixabay

Additional Sound effects
Dice sound by u_qpfzpydtro from Pixabay
Buttons by Rich, Shapeforms Audio


Game testers
Jonathan S, Cristina M, Liam F, Sean M, Kimberly M


This game was made with assistance from claude.ai

Special Thanks
My life partner, Jonathan
Sesame, our furbaby, for emotional support




Thanks for playing!";
        }

    }
}
