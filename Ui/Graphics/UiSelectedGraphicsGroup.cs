
using UnityEngine;

public class UiSelectedGraphicsGroup : UiSelectedGraphics
{
    public UiSelectedGraphics[] graphics;

    public override void SetSelected(bool selected)
    {
        base.SetSelected(selected);
        foreach (UiSelectedGraphics c in graphics)
        {
            c.SetSelected(selected);
        }
    }
}
