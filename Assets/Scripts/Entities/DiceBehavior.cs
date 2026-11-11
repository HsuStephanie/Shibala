using UnityEngine;


namespace Shibala
{
    public class DiceBehavior : MonoBehaviour
    {
        [SerializeField] Vector3 moveDirection;
        [SerializeField] float speed;
        [SerializeField] Transform aimPoint;

        Rigidbody _rigidBody;


        void Awake()
        {
            _rigidBody = GetComponent<Rigidbody>();

        }


        void AddForceToDice()
        {
            Vector3 relativePos = aimPoint.position - gameObject.transform.position;
            _rigidBody.AddForce(speed * relativePos);

        }

        void OnEnable()
        {
            ResetPosition();
            AddForceToDice();
        }

        void ResetPosition()
        {
            gameObject.transform.position = transform.parent.position;
            gameObject.transform.rotation = transform.parent.rotation;
        }

    }
}
