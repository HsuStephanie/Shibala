using UnityEngine;

namespace Shibala
{
    public class Dice : MonoBehaviour
    {
        [SerializeField] Rigidbody rigidbody;
        public int rolledValue;
        private struct DiceFace
        {
            public int value;
            public Vector3 localDirection;
            public DiceFace(int value, Vector3 localDirection)
            {
                this.value = value;
                this.localDirection = localDirection;
            }
        }

        DiceFace[] diceFaces;
        

        void Start()
        {
            rigidbody = GetComponent<Rigidbody>();
            diceFaces = new DiceFace[]
            {
                new DiceFace(1, Vector3.up), //Top face
                new DiceFace(6, Vector3.down),     // Bottom face
                new DiceFace(2, Vector3.forward),  // Front face
                new DiceFace(5, Vector3.back),     // Back face
                new DiceFace(3, Vector3.left),     // Left face
                new DiceFace(4, Vector3.right)     // Right face

            };
        }
        void Update()
        {
            DiceScore();
        }

        public bool DiceAtRest()
        {
            return rigidbody.linearVelocity.sqrMagnitude < 0.01f && rigidbody.angularVelocity.sqrMagnitude < 0.1f;
        }

        public int GetUpwardFace()
        {
            int bestValue = -1;
            float maxDot = -2f;
            foreach (var face in diceFaces)
            {
                Vector3 worldFaceDirection = transform.TransformDirection(face.localDirection);
                float dotProduct = Vector3.Dot(worldFaceDirection, Vector3.up);
                if (dotProduct > maxDot)
                {
                    maxDot = dotProduct;
                    bestValue = face.value;
                }
            }
            return bestValue;
        }
        public void DiceScore()
        {
            if (DiceAtRest())
            {
                rolledValue = GetUpwardFace();
                Debug.Log($"The dice landed on {rolledValue}");
            }

        }



    }
}
