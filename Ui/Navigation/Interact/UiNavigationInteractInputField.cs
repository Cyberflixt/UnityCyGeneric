using TMPro;
using UnityEngine;

public class UiNavigationInteractInputField : UiNavigationInteractBase
{
    public static bool focused = false;
    [SerializeField] private TMP_InputField inputField;

    public override void Interact()
    {
        inputField.ActivateInputField();
        OnSelect();
    }

    public void OnEditEnd()
    {
        focused = false;
    }

    public void OnSelect()
    {
        focused = true;
        UiNavigationHandler.NavigateTo(GetComponent<UiNavigationNode>());
    }
}
