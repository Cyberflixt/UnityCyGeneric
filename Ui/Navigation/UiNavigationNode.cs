using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class UiNavigationNode : MonoBehaviour
{
    public string soundName;

    public virtual void Selected()
    {
        UiNavigationHandler.NavigateTo(this);
        if (soundName != "")
            Sounds.PlayAudioFlat(SoundsType.SFX, soundName, 1, .1f);

        foreach (UiSelectedGraphics graphics in GetComponents<UiSelectedGraphics>())
        {
            if (graphics.automatic)
                graphics.SetSelected(true);
        }

        if (TryGetComponent(out UiNavigationVisualSelect visualTracker))
            VisualSelectTracker.MoveTrackersTo(GetComponent<RectTransform>(), visualTracker.visuals);
        else
            VisualSelectTracker.MoveTrackersOutTo(GetComponent<RectTransform>());
    }

    public virtual void Deselected()
    {
        foreach (UiSelectedGraphics graphics in GetComponents<UiSelectedGraphics>())
        {
            if (graphics.automatic)
                graphics.SetSelected(false);
        }
    }

    private void OnDisable()
    {
        UiNavigationHandler.UndoUntilNotNull();
    }
}
