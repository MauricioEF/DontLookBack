using UnityEngine;
using UnityEngine.EventSystems;

[DisallowMultipleComponent]
public sealed class MenuInputScope : MonoBehaviour
{

    private InputModeLease inputLease;

    private void OnEnable()
    {
        if (CoreRuntime.Instance == null)
        {
            Debug.LogError(
                "CoreRuntime has not been initialized.",
                this
            );

            return;
        }

        if (EventSystem.current == null)
        {
            Debug.LogError(
                "No active EventSystem was found.",
                this
            );

            return;
        }

        inputLease = CoreRuntime.Instance.ModeManager
            .AcquireMode(InputMode.UI);

    }

    private void OnDisable()
    {
        if (inputLease == null)
            return;

        ClearSelection();

        inputLease.Dispose();
        inputLease = null;
    }


    private void ClearSelection()
    {
        EventSystem eventSystem = EventSystem.current;

        if (eventSystem == null)
            return;

        GameObject selected =
            eventSystem.currentSelectedGameObject;

        if (selected != null &&
            selected.transform.IsChildOf(transform))
        {
            eventSystem.SetSelectedGameObject(null);
        }
    }
}