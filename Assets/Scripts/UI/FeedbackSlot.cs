using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class FeedbackSlot : MonoBehaviour
{
    public Image icon; 
    public TextMeshProUGUI nameText;    
    public TextMeshProUGUI amountText; 

    private CanvasGroup group;
    private Coroutine fadeCoroutine;
    private int amount;

    public BaseItemData Item { get; private set; }

    void Awake() => group = GetComponent<CanvasGroup>();

    public void Show(BaseItemData item, float holdTime, float fadeTime)
    {
        amount = (Item == item) ? amount + 1 : 1;
        Item = item;

        icon.sprite = item.itemImage;
        icon.color = Color.white;
        nameText.text = item.itemName;
        amountText.text = "x" + amount;

        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        group.alpha = 1f;
        fadeCoroutine = StartCoroutine(HoldThenFade(holdTime, fadeTime));
    }

    public void Hide()
    {
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = null;
        Item = null;
        gameObject.SetActive(false);
    }

    private IEnumerator HoldThenFade(float holdTime, float fadeTime)
    {
        yield return new WaitForSecondsRealtime(holdTime);

        float elapsed = 0f;
        while (elapsed < fadeTime)
        {
            elapsed += Time.unscaledDeltaTime;
            group.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeTime);
            yield return null;
        }

        Hide();
    }
}
