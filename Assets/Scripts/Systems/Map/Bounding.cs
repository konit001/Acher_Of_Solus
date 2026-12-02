using UnityEngine;
using Unity.Cinemachine;

public class Bounding : MonoBehaviour
{
    public int Priority = 10;
    public bool IsActive;
    public CinemachineCamera roomCam;
    public Transform Tracker;

    [Header("Room Optimization")]
    public GameObject roomContent;

    private CamBounding camBounding;

    void Start()
    {
        camBounding = FindAnyObjectByType<CamBounding>();

        Tracker = GameObject.Find("LockIn").transform;
        roomCam.Follow = Tracker.transform;
    }

    public void SetRoomState(bool active)
    {
        if (roomCam != null)
        {
            roomCam.Priority = active ? 10 : 0;
        }

        if (roomContent != null && roomContent.activeSelf != active)
        {
            roomContent.SetActive(active);
        }
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            IsActive = true;
            camBounding?.UpdateBounding();
        }
    }

    public void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            IsActive = false;
            camBounding?.UpdateBounding();
        }
    }
}