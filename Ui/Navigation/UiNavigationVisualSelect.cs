using UnityEngine;


public enum VisualSelect
{
    none,
    brackets,
}

public class UiNavigationVisualSelect : MonoBehaviour
{
    public VisualSelect visuals = VisualSelect.brackets;
}
