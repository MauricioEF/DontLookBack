using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(EventSystem), typeof(InputSystemUIInputModule))]
public sealed class UIInputAdapter : MonoBehaviour
{
    private InputSystemUIInputModule inputModule;

    private readonly List<InputActionReference> references = new();

    public void Initialize(InputActions actions)
    {
        inputModule = GetComponent<InputSystemUIInputModule>();

        inputModule.enabled = false;
        inputModule.UnassignActions();

        inputModule.actionsAsset = actions.asset;

        inputModule.move = CreateReference(actions.UI.Navigation);
        inputModule.submit = CreateReference(actions.UI.Submit);
        inputModule.cancel = CreateReference(actions.UI.Cancel);
        inputModule.point = CreateReference(actions.UI.Point);
        inputModule.leftClick = CreateReference(actions.UI.Click);
        inputModule.scrollWheel = CreateReference(actions.UI.Scroll);

        inputModule.deselectOnBackgroundClick = false;
    }

    public void SetInputEnabled(bool enabled)
    {
        inputModule.enabled = enabled;
    }

    private InputActionReference CreateReference(InputAction action)
    {
        InputActionReference reference = InputActionReference.Create(action);

        references.Add(reference);

        return reference;
    }

    private void OnDestroy()
    {
        if (inputModule != null)
        {
            inputModule.enabled = false;
            inputModule.UnassignActions();
        }
        foreach (InputActionReference reference in references)
        {
            if (reference != null)
                Destroy(reference);
        }
        references.Clear();
    }
}
