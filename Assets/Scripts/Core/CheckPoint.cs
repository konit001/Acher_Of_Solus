using UnityEngine;

public class CheckPoint : MonoBehaviour, IInteractable
{
    [SerializeField] private GameSaver gameSaver;

    private void Awake()
    {
        gameSaver = FindAnyObjectByType<GameSaver>();
    }

    public void OnInteract(GameObject interactor)
    {
        gameSaver.save();
    }
}