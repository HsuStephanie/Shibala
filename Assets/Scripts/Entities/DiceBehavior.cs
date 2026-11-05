using UnityEngine;


namespace Shibala
{
    public class DiceBehavior : MonoBehaviour
    {
        [SerializeField] Vector3 moveDirection;
        [SerializeField] float speed;
        Rigidbody _rigidBody;
        bool _stopMoving;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _rigidBody = GetComponent<Rigidbody>();

        }

        // Update is called once per frame
        void Update()
        {
            if (!_stopMoving)
            {
                moveDirection = _rigidBody.position * speed * Time.deltaTime;
                _rigidBody.AddForce(moveDirection);
            }

        }

        void OnCollisionEnter(Collision other)
        {
            if (other.gameObject.CompareTag("Table"))
            {
                _stopMoving = true;
            }
        }


    }
}
