using System;
using TMPro;
using UnityEngine;

public class UiSelectedGraphicsText : UiSelectedGraphics
{
    [Serializable]
    public struct ColorPair
    {
        public TMP_Text label;
        public Color color;
    }

    [SerializeField] private ColorPair[] onSelected;
    [SerializeField] private ColorPair[] onDeselected;

    public override void SetSelected(bool selected)
    {
        base.SetSelected(selected);
        if (selected)
        {
            foreach (ColorPair pair in onSelected)
                pair.label.color = pair.color;
        }
        else
        {
            foreach (ColorPair pair in onDeselected)
                pair.label.color = pair.color;
        }
    }
}
