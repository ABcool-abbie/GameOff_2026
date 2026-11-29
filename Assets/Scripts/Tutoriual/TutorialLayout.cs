using UnityEngine;
using UnityEngine.UI;

public class TutorialLayout : MonoBehaviour
{
    #region SETTINGS
    [SerializeField] private GameObject dim;
    [SerializeField] private int liftedSortingOrder = 500;
    #endregion

    #region STATE
    private GameObject lifted;
    private Canvas addedCanvas;
    private GraphicRaycaster addedRaycaster;
    #endregion

    #region UNITY
    private void Awake()
    {
        if (dim != null) dim.SetActive(false);
    }

    private void OnDestroy()
    {
        Clear();
    }
    #endregion

    public void Show(RectTransform target)
    {
        Clear();
        if (dim != null) dim.SetActive(true);
        if (target == null) return;

        lifted = target.gameObject;

        if (lifted.GetComponent<Canvas>() == null)
        {
            addedCanvas = lifted.AddComponent<Canvas>();
            addedCanvas.overrideSorting = true;
            addedCanvas.sortingOrder = liftedSortingOrder;
        }

        if (lifted.GetComponent<GraphicRaycaster>() == null)
            addedRaycaster = lifted.AddComponent<GraphicRaycaster>();
    }

    public void Hide()
    {
        Clear();
        if (dim != null) dim.SetActive(false);
    }

    private void Clear()
    {
        if (addedRaycaster != null) Destroy(addedRaycaster);
        if (addedCanvas != null) Destroy(addedCanvas);
        addedRaycaster = null;
        addedCanvas = null;
        lifted = null;
    }
}