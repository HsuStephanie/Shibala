using UnityEngine;

namespace Shibala
{
    public class SpawnPlayer : MonoBehaviour
    {
       
       [SerializeField] GameObject player;

        void Start()
        {
            player = GameObject.FindGameObjectWithTag("Player");
             if (player == null)
            {
                Debug.LogWarning("SpawnPlayer: no object tagged 'Player' found.");
                return;
            }

            // Disable CharacterController so it doesn't override the teleport
            CharacterController cc = player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            player.transform.SetPositionAndRotation(transform.position, transform.rotation);

            // // Rigidbody: clear leftover motion and sync the physics position
            // Rigidbody rb = player.GetComponent<Rigidbody>();
            // if (rb != null)
            // {
            //     rb.linearVelocity = Vector3.zero;   // use rb.velocity on Unity 2022 and earlier
            //     rb.position = transform.position;
            // }

            // if (cc != null) cc.enabled = true;
            // Physics.SyncTransforms();
        }

    }
}
