using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Linq;


public enum PassiveNodeStatus { Locked, Unlocked }
public enum NodeType { Main, Sub, Normal }

public class PassiveNode : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    PassiveManager PassiveManager;
    LevelSystem levelSystem;
    public PassiveNodeData nodePassive;
    public PassiveNodeStatus NodeState;

    [Header("UI")]
    public Image nodeImage;
    public Color lockedColor = Color.gray;
    public Color unlockedColor = Color.white;

    [Header("Hold to Unlock")]
    public Image progressImage;
    public float holdTime = 1f;
    private float holdTimer;
    public bool isHolding;
    Coroutine holdRoutine;
    Coroutine drainRoutine;
    public float drainSpeed = 2f;

    void Awake()
    {
        PassiveManager = FindFirstObjectByType<PassiveManager>();
        levelSystem = FindFirstObjectByType<LevelSystem>();
        progressImage.gameObject.SetActive(false);
    }

    void Start()
    {
        UpdateImage();
    }

    public void UpdateImage()
    {
        if (nodeImage == null || PassiveManager == null) return;
        nodeImage.color = PassiveManager.IsNodeActive(nodePassive) ? unlockedColor : lockedColor;
    }
    IEnumerator HoldToUnlock()
    {
        isHolding = true;
        holdTimer = 0f;
        progressImage.gameObject.SetActive(true);

        while (holdTimer < holdTime)
        {
            holdTimer += Time.unscaledDeltaTime;
            progressImage.fillAmount = holdTimer / holdTime;
            yield return null;
        }

        // Unlock the node after holding for the required time
        if (NodeState == PassiveNodeStatus.Locked && levelSystem.skillPoints >= nodePassive.cost)
        {
            levelSystem.skillPoints -= nodePassive.cost;
            NodeState = PassiveNodeStatus.Unlocked;
            UpdateImage();
            PassiveManager.UpdateNodeLists(this);
        }

        progressImage.gameObject.SetActive(false);
    }

    IEnumerator ResetProgress()
    {
        // Reduce a progress bar
        while  (holdTimer > 0f)
        {
            holdTimer -= Time.unscaledDeltaTime * drainSpeed;
            progressImage.fillAmount = holdTimer / holdTime;

            if (holdTimer <= 0f)
            {
                progressImage.gameObject.SetActive(false);
                yield break;
            }

            yield return null;
        }
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        // Show Information
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            // if (!CheckRequirements()) return;
            // if (NodeState == PassiveNodeStatus.Locked)
            // {
            //     if (levelSystem.skillPoints >= nodePassive.cost)
            //     {
            //         NodeState = PassiveNodeStatus.Unlocked;
            //         UpdateImage();
            //         PassiveManager.UpdateNodeLists(this);
            //     }

            // }
        }

    }
    public void OnPointerDown(PointerEventData eventData)
    {
        if (NodeState == PassiveNodeStatus.Unlocked) return;
        if(levelSystem.skillPoints < nodePassive.cost) return;

        if (holdRoutine != null) StopCoroutine(holdRoutine);
        if (drainRoutine != null) StopCoroutine(drainRoutine);
        
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (!CheckRequirements()) return;
            holdRoutine = StartCoroutine(HoldToUnlock());
        }
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        if (holdRoutine != null) StopCoroutine(holdRoutine);
        if (drainRoutine != null) StopCoroutine(drainRoutine);
        drainRoutine = StartCoroutine(ResetProgress());
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if (holdRoutine != null) StopCoroutine(holdRoutine);
        if (drainRoutine != null) StopCoroutine(drainRoutine);
        drainRoutine = StartCoroutine(ResetProgress());
    }

    // IF THE NODE NEED A REQUIREMENT, CHECK IF THE REQUIREMENT IS UNLOCKED FIRST
    bool CheckRequirements()
    {
        foreach (var requirement in nodePassive.requirements)
        {
            if (!PassiveManager.IsUnlocked(requirement))
            {
                return false;
            }
        }
        return true;
    }
}
