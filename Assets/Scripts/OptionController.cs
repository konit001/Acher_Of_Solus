using UnityEngine;

public class OptionController : MonoBehaviour
{
    [SerializeField] private CanvasGroup optionCanvas;
    [SerializeField] private GameObject optionPanel;
    [SerializeField] private GameObject audioPanel;
    [SerializeField] private GameObject gameOptionPanel;

    private void Start()
    {
        optionCanvas.alpha = 0;
        optionCanvas.blocksRaycasts = false;

    }
    public void Open()
    {
        optionCanvas.alpha = 1;
        optionCanvas.blocksRaycasts = true;
        ShowPanel(optionPanel);
    }

    public void ShowPanel(GameObject panel)
    {
        optionPanel.SetActive(panel == optionPanel);
        audioPanel.SetActive(panel == audioPanel);
        gameOptionPanel.SetActive(panel == gameOptionPanel);
    }

    public void Back()
    {
        if (optionPanel.activeSelf)
        {
            optionCanvas.alpha = 0;
            optionCanvas.blocksRaycasts = false;
        }

        else ShowPanel(optionPanel);
    }
}
