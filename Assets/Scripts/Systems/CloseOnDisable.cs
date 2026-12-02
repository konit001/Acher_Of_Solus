using UnityEngine;

public class CloseOnDisable : MonoBehaviour
{
    void OnDisable() => gameObject.SetActive(false);
}
