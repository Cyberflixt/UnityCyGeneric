using System;
using UnityEngine;
using UnityEngine.UI;

public class UiSelectedGraphicsImages : UiSelectedGraphics
{
    [Serializable]
    public struct ColorPair
    {
        public Image image;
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
                pair.image.color = pair.color;
        }
        else
        {
            foreach (ColorPair pair in onDeselected)
                pair.image.color = pair.color;
        }
    }
}
