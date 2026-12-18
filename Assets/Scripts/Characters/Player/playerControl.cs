using System.Collections;
using Player.Input;
using Unity.Mathematics;
using UnityEngine;

public class playerControl : MonoBehaviour, IMoveSpeedModifiable
{
    public static playerControl instance;
    public Rigidbody2D rb;
    [Header("Components & References")]
    public Transform visualTransform;
    public TrailRenderer trailRenderer;
    public Camera mainCamera;

    [Header("Player Stats & Movement")]
    public playerStatus playerStats;
    public float currentSpeed = 0f;
    public float moveSpeedMultiplier = 1f;

    float IMoveSpeedModifiable.MoveSpeedMultiplier
    {
        get => moveSpeedMultiplier;
        set => moveSpeedMultiplier = value;
    }

    bool IMoveSpeedModifiable.ResistsFullStop => true;

    [Header("Attack")]
    public PlayerAttack attackScript;

    // [Header("Skills")]
    // public SkillCaster skillCaster;

    [Header("Status Flags")]
    public bool isFacingRight;
    public bool canDash { get; private set; }
    public bool isDashing { get; private set; }
    public bool isAttacking => attackScript != null && attackScript.IsBusy;   // อาวุธชนิดไหนก็ได้ที่กำลังโจมตี/คูลดาวน์
    // public bool isCasting => skillCaster != null && skillCaster.isCasting;
    public Vector2 aimDirection { get; private set; } = Vector2.right;

    [Header("Look Settings")]
    public float maxTiltAngle = 25f;
    public float aimRotationSpeed = 8f;
    public float tiltRotationSpeed = 5f;
    public float shootAimHoldTime = 0.25f;

    private float currentVisualZ = 0f;
    private float shootHoldTimer = 0f;
    private bool wasAttacking = false;
    private bool isAiming = false;

    [Header("Speed Stats")]
    public float acceleration = 6f;
    public float maxSpeed = 12f;
    public float deceleration = 2f;

    [Space(10)]
    [Header("Dash")]
    public float dashSpeed = 45f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 0.4f;
    public AudioClip dashSfx;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }
    public void Start()
    {
        canDash = true;
        ApplyFacingScale();
    }

    private void Update()
    {
        UpdateAimState();
        if (isAiming) FaceAimDirection();

        Rotate();

        if (isDashing) return;

        if (userInput.instance.dashInput && canDash)
        {
            StartCoroutine(dash());
        }
    }

    private void FixedUpdate()
    {
        if (isDashing) return; move();
        if (!isAiming) flip();
    }

    public void move()
    {
        Vector2 inputDir = userInput.instance.moveInput.normalized;

        if (inputDir.sqrMagnitude > 0.01f)
        {
            Vector2 targetVelocity = inputDir * maxSpeed * moveSpeedMultiplier;
            float t = 1f - Mathf.Exp(-acceleration * Time.fixedDeltaTime);
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, targetVelocity, t);
            rb.linearDamping = 0f;
        }
        else
        {
            rb.linearDamping = deceleration;
        }

        currentSpeed = rb.linearVelocity.magnitude;
    }

    public void flip()
    {
        float x = userInput.instance.moveInput.x;
        if (Mathf.Abs(x) <= 0.1f) return;

        SetFacing(x > 0);
    }

    public void FaceAimDirection()
    {
        if (Mathf.Abs(aimDirection.x) <= 0.01f) return;

        SetFacing(aimDirection.x > 0f);
    }

    public void SetFacing(bool faceRight)
    {
        if (faceRight == isFacingRight) return;

        isFacingRight = faceRight;
        ApplyFacingScale();

        currentVisualZ = -currentVisualZ;
    }

    private void ApplyFacingScale()
    {
        if (visualTransform == null) return;

        Vector3 scale = visualTransform.localScale;
        scale.x = Mathf.Abs(scale.x) * (isFacingRight ? 1f : -1f);
        visualTransform.localScale = scale;
    }

    private void Rotate()
    {
        if (visualTransform == null) return;

        float targetZ;

        if (isAiming)
        {
            float aimAngle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
            targetZ = isFacingRight ? aimAngle : aimAngle - 180f;
        }
        else
        {
            float speedRatio = Mathf.Clamp01(rb.linearVelocity.magnitude / maxSpeed);
            float verticalInput = rb.linearVelocity.y;

            float faceDirectionMultiplier = isFacingRight ? 1f : -1f;
            targetZ = Mathf.Clamp(verticalInput, -1f, 1f) * maxTiltAngle * speedRatio * faceDirectionMultiplier;
        }

        float rotSpeed = isAiming ? aimRotationSpeed : tiltRotationSpeed;
        currentVisualZ = Mathf.LerpAngle(currentVisualZ, targetZ, rotSpeed * Time.deltaTime);

        visualTransform.localRotation = Quaternion.Euler(0f, 0f, currentVisualZ);
    }

    private void UpdateAimState()
    {
        // เพิ่งโจมตีเสร็จ: ค้างท่าเล็งต่ออีกครู่
        if (wasAttacking && !isAttacking)
        {
            shootHoldTimer = shootAimHoldTime;
        }
        wasAttacking = isAttacking;

        if (shootHoldTimer > 0f)
        {
            shootHoldTimer -= Time.deltaTime;
        }

        // isCasting ยังไม่รวม เพราะสกิลยังไม่ได้เขียนใหม่
        isAiming = isAttacking || shootHoldTimer > 0f;

        if (isAiming || mainCamera == null) return;

        Vector3 mouseScreenPos = userInput.instance.lookInput;
        mouseScreenPos.z = mainCamera.WorldToScreenPoint(transform.position).z;
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(mouseScreenPos);

        Vector2 dir = (Vector2)(mouseWorldPos - transform.position);
        if (dir.sqrMagnitude > 0.0001f)
        {
            aimDirection = dir.normalized;
        }
    }

    public IEnumerator dash()
    {
        canDash = false;
        isDashing = true;
        audioManager.Instance?.PlayeSFX(dashSfx);

        float originGravity = rb.gravityScale;
        rb.gravityScale = 0f;

        int playerLayer = LayerMask.NameToLayer("Player");
        int monsterLayer = LayerMask.NameToLayer("Enemy");
        Physics2D.IgnoreLayerCollision(playerLayer, monsterLayer, true);

        Vector2 dashVelocity;
        if (userInput.instance.moveInput != Vector2.zero)
        {
            dashVelocity = new Vector2(userInput.instance.moveInput.x * dashSpeed,
                userInput.instance.moveInput.y * dashSpeed);
        }
        else
        {
            dashVelocity = new Vector2((isFacingRight ? 1f : -1f) * dashSpeed, 0f);
        }

        rb.linearVelocity = dashVelocity;
        trailRenderer.emitting = true;

        float elapsed = 0f;
        while (elapsed < dashDuration)
        {
            elapsed += Time.fixedDeltaTime;
            float decay = 1f - Mathf.Exp(-deceleration * Time.fixedDeltaTime * 0.5f);
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, dashVelocity * 0.2f, decay);
            yield return new WaitForFixedUpdate();
        }

        Physics2D.IgnoreLayerCollision(playerLayer, monsterLayer, false);
        trailRenderer.emitting = false;
        isDashing = false;
        rb.gravityScale = originGravity;

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

}