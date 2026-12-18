using UnityEngine;
using UnityEngine.UI;

public class PassiveLine : MonoBehaviour
{
    public PassiveNode from;
    public PassiveNode to;
    public float thickness = 10f;
    Image image;

 
    public void Setup(PassiveNode fromNode, PassiveNode toNode)
    {
        from = fromNode;
        to = toNode;
        image = GetComponent<Image>();

        RectTransform line = (RectTransform)transform;
        RectTransform parent = (RectTransform)line.parent;

        Vector2 a = parent.InverseTransformPoint(from.transform.position);
        Vector2 b = parent.InverseTransformPoint(to.transform.position);
        Vector2 direction = b - a;

        line.pivot = new Vector2(0f, 0.5f);
        line.anchorMin = line.anchorMax = new Vector2(0.5f, 0.5f);
        line.anchoredPosition = a;
        line.sizeDelta = new Vector2(direction.magnitude, thickness);
        line.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
    }

    public void UpdateColor(Color color)
    {
        image.color = color;
    }
}