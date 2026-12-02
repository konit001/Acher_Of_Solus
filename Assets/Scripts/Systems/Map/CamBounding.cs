using UnityEngine;
using System.Collections.Generic;
using Unity.Cinemachine;

public class CamBounding : MonoBehaviour
{
    public List<Bounding> BoundingList = new List<Bounding>();
    public List<Bounding> ActiveList = new List<Bounding>();
    
    private Bounding currentActiveRoom;

    void Awake()
    {
        UpdateList();
    }

    void Start()
    {
        foreach (Bounding Bound in BoundingList)
        {
            Bound.SetRoomState(false);
        }
    }

    public void UpdateList()
    {
        BoundingList.Clear();
        BoundingList.AddRange(FindObjectsByType<Bounding>(FindObjectsSortMode.None));
    }

    public void UpdateBounding()
    {
        ActiveList.Clear();
        Bounding highestBounding = null;

        foreach (Bounding Bound in BoundingList)
        {
            if (Bound.IsActive)
            {
                ActiveList.Add(Bound);
                if (highestBounding == null || Bound.Priority > highestBounding.Priority)
                {
                    highestBounding = Bound;
                }
            }
        }

        if (highestBounding != null && highestBounding != currentActiveRoom)
        {
            currentActiveRoom = highestBounding;

            foreach (Bounding Bound in BoundingList)
            {
                Bound.SetRoomState(Bound == currentActiveRoom);
            }
        }
    }
}