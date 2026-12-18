using System.Xml.Serialization;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;

public class MapSelect : MonoBehaviour , IPointerEnterHandler , IPointerExitHandler , IPointerClickHandler
{
    [Header("Alpha Settings")]
    public CanvasGroup _Alpha;
    [Range(0f, 1f)] public float normalAlpha = 0.5f;
    [Range(0f, 1f)] public float hoverAlpha = 1f;

    [Space(20)]
    [Header("Select Settings")]
    public bool _IsSelected = false;

    [Space(20)]
    [Header("Camera Settings")]
    public CinemachineCamera _MapAreaCam;
    public GameObject _Tracker;

    [Space(20)]
    [Header("Page Settings")]
    public GameObject _FullMap;
    public GameObject _AreaMap;

    void Start()
    {
        _Alpha = GetComponent<CanvasGroup>();
        _Alpha.alpha = normalAlpha;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        _Alpha.alpha = hoverAlpha;
        _IsSelected = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _Alpha.alpha = normalAlpha;
        _IsSelected = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        _Alpha.alpha = normalAlpha;
        _IsSelected = false;

        _FullMap.SetActive(false);
        _AreaMap.SetActive(true);
        _MapAreaCam.Follow = _Tracker.transform;
    }

}
