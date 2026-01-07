using UnityEngine;

namespace Sneski.GameplayKit.Interfaces
{
    public interface IInteractable
    {
        string Prompt { get; }

        void Interact(GameObject interactor);
    }
}
