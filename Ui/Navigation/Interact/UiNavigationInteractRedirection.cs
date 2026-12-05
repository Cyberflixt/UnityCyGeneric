
public class UiNavigationInteractRedirection : UiNavigationInteractBase
{
    public UiNavigationNode navigateTo;

    public override void Interact()
    {
        UiNavigationHandler.SaveCheckpoint("ItemSlots");
        UiNavigationHandler.NavigateTo(navigateTo);
    }
}
