using UnityEngine;
using UnityEngine.Events;

public class UiNavigationInteractEvent : UiNavigationInteractBase
{
    public UnityEvent onInteract;

    public override void Interact()
    {
        onInteract?.Invoke();
    }
}
