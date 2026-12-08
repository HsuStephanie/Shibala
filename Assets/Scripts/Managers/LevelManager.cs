using UnityEngine;
using UnityEngine.Events;

namespace Shibala
{
    public class LevelManager : MonoBehaviour
    {
        [SerializeField] UnityEvent OnLevelStart;
        [SerializeField] UnityEvent OnLevelEnd;

        //bool
        public bool isLevelStarted;

        public static LevelManager instance;

        void Awake()
        {
             if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            // DontDestroyOnLoad(gameObject);
        }
        void Start()
        {
            isLevelStarted = false;
        }

        public void LevelStart()
        {
            OnLevelStart?.Invoke();
            isLevelStarted = true;
            GameManager.instance.ChangeGameState(GameManager.GameState.LevelStart);

        }
        public void LevelEnd()
        {
            OnLevelEnd?.Invoke();
            isLevelStarted = false;
            GameManager.instance.ChangeGameState(GameManager.GameState.LevelEnd);
        }
    }
}
