using UnityEngine;
using System;

namespace Shibala
{
    public interface ISelectable
    {
        public void OnSelect();
        public void OnHoverEnter();
        public void OnHoverExit();
    }
}
