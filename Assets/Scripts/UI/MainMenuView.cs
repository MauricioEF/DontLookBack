using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class MainMenuView : MonoBehaviour
{
    [SerializeField] private CanvasGroup menuButtonsGroup;
    [SerializeField] private Selectable firstSelected;

    public void HideButtons()
    {
        menuButtonsGroup.interactable = false;
        menuButtonsGroup.blocksRaycasts = false;
        menuButtonsGroup.alpha = 0f;

        ClearSelection();
    }

    public void ShowButtons()
    {
        menuButtonsGroup.alpha = 1f;
        menuButtonsGroup.interactable = true;
        menuButtonsGroup.blocksRaycasts = true;

        SelectInitialElement();
    }

    private void SelectInitialElement()
    {
        if (EventSystem.current == null ||
            firstSelected == null ||
            !firstSelected.isActiveAndEnabled ||
            !firstSelected.IsInteractable())
        {
            return;
        }

        EventSystem.current.SetSelectedGameObject(
            firstSelected.gameObject
        );
    }

    private void ClearSelection()
    {
        EventSystem eventSystem = EventSystem.current;

        if (eventSystem == null)
            return;

        GameObject selected =
            eventSystem.currentSelectedGameObject;

        if (selected != null &&
            selected.transform.IsChildOf(
                menuButtonsGroup.transform))
        {
            eventSystem.SetSelectedGameObject(null);
        }
    }
}