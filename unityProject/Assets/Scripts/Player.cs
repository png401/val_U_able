using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
   [Header("Move")]
    public float moveSpeed = 6f;

    [Header("Jump")]
    public float jumpPower = 10f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;

    [Header("Layers")]
    public LayerMask groundOnlyMask; // Ground만 넣기
    public string platformLayerName = "Platform"; // 플랫폼 레이어 이름

    [Header("Platform landing check")]
    public float feetCheckDistance = 0.25f;
    public Vector2 feetBoxSize = new Vector2(0.6f, 0.1f);

    private Rigidbody2D rb;

    int playerLayer;
    int platformLayer;
    bool ignorePlatform = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;

        playerLayer = LayerMask.NameToLayer("Player");
        platformLayer = LayerMask.NameToLayer(platformLayerName);

        // 기본은 플랫폼 통과
        SetIgnorePlatform(true);
    }

    void Update()
    {
        // 좌우 이동
        float x = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(x * moveSpeed, rb.velocity.y);

        bool groundedOnGround = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundOnlyMask);

        // 플랫폼 위에 "서 있는 상태"면 grounded로 인정
        // (단, ignorePlatform이 false = 플랫폼 충돌이 켜진 상태여야만)
        bool groundedOnPlatform = (!ignorePlatform) && IsPlatformUnderFeet();

        bool isGrounded = groundedOnGround || groundedOnPlatform;

        // 점프: 점프 시작할 땐 플랫폼 다시 통과로 돌려두는 게 안전
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            SetIgnorePlatform(true); // 점프 순간엔 통과 상태로 복구
            rb.velocity = new Vector2(rb.velocity.x, jumpPower);
        }

        HandlePlatformCollision();

        if (Input.GetKeyDown(KeyCode.Space)) Debug.Log("SPACE pressed");

        groundedOnGround = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundOnlyMask);
        bool platformUnder = IsPlatformUnderFeet();

//Debug.Log($"groundedOnGround={groundedOnGround}, platformUnder={platformUnder}, ignorePlatform={ignorePlatform}, vy={rb.velocity.y}");

    }

    void HandlePlatformCollision()
{
    // 올라가는 중이면 무조건 통과
    if (rb.velocity.y > 0.01f)
    {
        SetIgnorePlatform(true);
        return;
    }

    // 플랫폼 감지
    Collider2D platform = GetPlatformUnderFeet();
    if (platform == null)
    {
        SetIgnorePlatform(true);
        return;
    }

    float platformTopY = platform.bounds.max.y;
    float playerFeetY = groundCheck.position.y;

    // ⭐ 핵심 조건
    // 발이 플랫폼 윗면보다 위에 있으면 → 딛기 허용
    if (playerFeetY >= platformTopY - 0.02f)
        SetIgnorePlatform(false);
    else
        SetIgnorePlatform(true);
}

    bool IsPlatformUnderFeet()
    {
        LayerMask platformMask = 1 << platformLayer;

        RaycastHit2D hit = Physics2D.BoxCast(
            (Vector2)groundCheck.position,
            feetBoxSize,
            0f,
            Vector2.down,
            feetCheckDistance,
            platformMask
        );

        return hit.collider != null;
    }

    void SetIgnorePlatform(bool ignore)
    {
        if (ignorePlatform == ignore) return;
        Physics2D.IgnoreLayerCollision(playerLayer, platformLayer, ignore);
        ignorePlatform = ignore;
    }

    Collider2D GetPlatformUnderFeet()
{
    LayerMask platformMask = 1 << platformLayer;

    RaycastHit2D hit = Physics2D.BoxCast(
        (Vector2)groundCheck.position,
        feetBoxSize,
        0f,
        Vector2.down,
        feetCheckDistance,
        platformMask
    );

    return hit.collider;
}


    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);

        // 플랫폼 발밑 체크 박스(디버그)
        Gizmos.DrawWireCube((Vector2)groundCheck.position + Vector2.down * feetCheckDistance, feetBoxSize);
    }
}

