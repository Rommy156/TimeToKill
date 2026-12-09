using UnityEngine;
using UnityEngine.Events;

public class UnsavedChangesEnabler : MonoBehaviour
{
    public UnityEvent OnRectEnable;

    private void OnEnable()
    {
        OnRectEnable?.Invoke();
    }
}
