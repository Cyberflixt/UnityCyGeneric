using UnityEngine;
using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum ButtonSelectableState
{
    normal,
    hovered,
    pressed,
}

public class ButtonSelectable : UiNavigationInteractBase, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Serializable]
    public struct ButtonImageColors
    {
        public Image image;
        public Color colorNormal;
        public Color colorHovered;
        public Color colorPressed;
    }

    [SerializeField]
    private UnityEvent onClick;

    [SerializeField]
    private ButtonImageColors[] effects;


    public virtual void Click()
    {
        SetState(ButtonSelectableState.pressed);

        if (TryGetComponent(out UiNavigationNode nav))
        {
            UiNavigationHandler.NavigateTo(nav);
        }

        onClick?.Invoke();
    }

    public override void Interact()
    {
        Click();
    }

    public virtual void SetState(ButtonSelectableState state)
    {
        if (state == ButtonSelectableState.normal)
        {
            foreach (ButtonImageColors target in effects)
                target.image.color = target.colorNormal;
        }
        else if (state == ButtonSelectableState.hovered)
        {
            foreach (ButtonImageColors target in effects)
                target.image.color = target.colorHovered;
        }
        else if (state == ButtonSelectableState.pressed)
        {
            foreach (ButtonImageColors target in effects)
                target.image.color = target.colorPressed;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;
        Click();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        SetState(ButtonSelectableState.pressed);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        SetState(ButtonSelectableState.normal);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        SetState(ButtonSelectableState.hovered);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        SetState(ButtonSelectableState.normal);
    }
}

