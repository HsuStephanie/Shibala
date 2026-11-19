using Unity.Mathematics;
using UnityEngine;

namespace Shibala
{
    public class FollowPlayer : MonoBehaviour
    {
        [SerializeField] Transform player;
        [SerializeField] float turnSpeed = 5f;
        [SerializeField]float autoRotateMax = 90f;
        [SerializeField] float playerRange = 15f;

        bool _playerInRange = false;
        Quaternion _startRotation;


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _startRotation = transform.rotation;
            if (player != null) return;
            {
                GameObject found = GameObject.FindGameObjectWithTag("Player");
                if (found != null)
                player = found.transform;
                _playerInRange = false;
            }
        }

        // Update is called once per frame
        void Update()
        {
            if (player == null) return;
              _playerInRange = Vector3.Distance(transform.position, player.position) <= playerRange;

            if (_playerInRange)
            {
                TurnToLookAtPlayer();
            }
            else 
            AutoRotate();
            
        }

        void TurnToLookAtPlayer()
        {
            Vector3 direction = player.position - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.00001f) return;

            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }

        void AutoRotate()
        {
            float angle =  Mathf.Sin(Time.time * turnSpeed) * autoRotateMax;
            Quaternion targetRotation = _startRotation * Quaternion.Euler(0f, angle, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }

    }
}
