using UnityEngine;

namespace Shibala
{
    public abstract class Interactor : MonoBehaviour
    {
        void Update()
        {
            Interact();
        }
        public abstract void Interact();
        
        
    }
}
