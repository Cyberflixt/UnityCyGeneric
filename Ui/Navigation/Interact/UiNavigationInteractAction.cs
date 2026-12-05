using System;

public class UiNavigationInteractAction : UiNavigationInteractBase
{
    public Action onInteract;

    public override void Interact()
    {
        onInteract?.Invoke();
    }
}
