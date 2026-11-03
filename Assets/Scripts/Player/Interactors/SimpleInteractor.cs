
using UnityEngine;

namespace Shibala
{
    public class SimpleInteractor : Interactor
    {
        [SerializeField] Camera cam;
        [SerializeField] LayerMask interactionLayer;
        [SerializeField] float interactionDistance;

        RaycastHit _raycastHit;
        ISelectable _iSelectable;

        public override void Interact()
        {
            Ray ray = cam.ScreenPointToRay(new Vector3(Screen.width/2, Screen.height/2, 0));
            if (Physics.Raycast(ray, out _raycastHit, interactionDistance, interactionLayer))
            {
                _iSelectable = _raycastHit.transform.GetComponent<ISelectable>();
                if (_iSelectable != null)
                {
                    _iSelectable.OnHoverEnter();
                    if (PlayerInput.instance.activatePressed)
                    {
                        _iSelectable.OnSelect();
                    }
                }
            }
            if (_raycastHit.transform == null && _iSelectable != null)
            {
                _iSelectable.OnHoverExit();
                _iSelectable = null;
            }
        }
    }
}
