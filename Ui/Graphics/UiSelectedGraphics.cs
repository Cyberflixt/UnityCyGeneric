using UnityEngine;

public abstract class UiSelectedGraphics : MonoBehaviour
{
    [Tooltip("Automatically select by navigation nodes?")]
    public bool automatic = true;
    [SerializeField] private bool deselectByDefault = true;

    private bool modified = false;
    public virtual void SetSelected(bool selected)
    {
        modified = true;
    }

    private void Start()
    {
        if (deselectByDefault && !modified)
            SetSelected(false);
    }
}
