using UnityEngine;

public class UiSelectedGraphicsGameObjects : UiSelectedGraphics
{
    [SerializeField] private GameObject[] objSelected;
    [SerializeField] private GameObject[] objDeselected;
    
    public override void SetSelected(bool selected)
    {
        base.SetSelected(selected);
        foreach (GameObject obj in objSelected)
            obj.SetActive(selected);
        foreach (GameObject obj in objDeselected)
            obj.SetActive(!selected);
    }
}
