using UnityEngine;
using DG.Tweening;

public class SwitchBetweenPanels : MonoBehaviour
{
    [SerializeField] private GameObject[] panels;
    [SerializeField] private float transitionDuration = 0.5f;
    [SerializeField] private float lookHeightOffset = 0.5f;

    private int currentPanelIndex = 0;

    public void ShowMainMenuPanel()
    {
        ShowPanel(0);
    }

    public void ShowSettingsPanel()
    {
        ShowPanel(1);
    }

    public void ShowCreditsPanel()
    {
        ShowPanel(2);
    }

    private void Start()
    {
        Time.timeScale = 1f;
        ShowMainMenuPanel();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private CanvasGroup GetOrAddCanvasGroup(GameObject panel)
    {
        CanvasGroup cg = panel.GetComponent<CanvasGroup>();
        if (cg == null)
            cg = panel.AddComponent<CanvasGroup>();
        return cg;
    }

    private void ShowPanel(int panelIndex)
    {
        if (panelIndex < 0 || panelIndex >= panels.Length)
            return;

        if (currentPanelIndex != panelIndex)
        {
            int previousIndex = currentPanelIndex;
            CanvasGroup previousCg = GetOrAddCanvasGroup(panels[previousIndex]);
            previousCg.DOFade(0, transitionDuration).OnComplete(() =>
            {
                panels[previousIndex].SetActive(false);
            });
        }

        panels[panelIndex].SetActive(true);
        CanvasGroup nextCg = GetOrAddCanvasGroup(panels[panelIndex]);
        nextCg.DOFade(1, transitionDuration);
        Vector3 lookTargetPosition = panels[panelIndex].transform.position + Vector3.up * lookHeightOffset;
        transform.DOLookAt(lookTargetPosition, transitionDuration);
        currentPanelIndex = panelIndex;
    }
}
