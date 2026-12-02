using UnityEngine;

public abstract class AbstractWindow : MonoBehaviour
{
    [SerializeField] protected CanvasGroup Group;

    public virtual void Show()
    {
        Group.alpha = 1f;
        Group.interactable = true;
        Group.blocksRaycasts = true;
    }

    public virtual void Hide()
    {
        Group.alpha = 0f;
        Group.interactable = false;
        Group.blocksRaycasts = false;
    }
}