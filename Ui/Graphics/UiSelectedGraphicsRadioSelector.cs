using UnityEngine;

public class UiSelectedGraphicsRadioSelector : UiNavigationNode
{
    [SerializeField] private UiNavigationNode[] navList;

    private UiNavigationNode activeNavigation;

    public void SelectGraphics(UiNavigationNode selectNav)
    {
        activeNavigation = selectNav;
        foreach (UiNavigationNode nav in navList)
        {
            UiSelectedGraphics graphics = nav.GetComponent<UiSelectedGraphics>();
            graphics.SetSelected(nav == selectNav);
        }
    }

    public override void Selected()
    {
        if (activeNavigation == null)
            UiNavigationHandler.NavigateTo(navList[0]);
        else
            UiNavigationHandler.NavigateTo(activeNavigation);
    }
}
