
// 이동 / 점프 / 방향 전환 / 상호작용까지 포함된 기본형
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class Player : MonoBehaviour
{   
    // 무빙 (좌우, 점프)
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 8f;
    public float originScaleX;
    bool canMove = true;


    // npc, item 상호작용
    [Header("Interaction")]
    [SerializeField] float interactRadius = 1.2f;
    [SerializeField] LayerMask NpcLayer;
    [SerializeField] LayerMask MonsterLayer;

    private Rigidbody2D rb;
    private Animator anim;
    private float moveInput; // -1 (왼쪽), 0 (정지), 1 (오른쪽)

    // 점프 관련
    private bool isGrounded;
    [SerializeField] float coyoteTime = 0.15f;
    float coyoteTimer;
    [SerializeField] float jumpBufferTime = 0.15f;
    float jumpBufferTimer;
    [SerializeField] float wallSlideSpeed = 3f;
    private bool isTouchingWall;


    // 체력
    public float maxHP = 20f;
    public float currentHP;
    public bool isDead = false;
    private SpriteRenderer spriteRenderer;
    private bool isUnBeatTime;
    [SerializeField] float unbeatTime = 2f;

    enum States
    {
        run = 1,
        jump =2,
        idle = 3
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        originScaleX = Mathf.Abs(transform.localScale.x);
        currentHP = maxHP;
        coyoteTimer = coyoteTime;
        isGrounded = true;
    }

    void Update()
    {
        if (currentHP <= 0 && !isDead)
        {
            isDead = true;
            //Dead();
        }
        // 점프 버퍼 타이머
        if (Input.GetKeyDown(KeyCode.Space))
        jumpBufferTimer = jumpBufferTime;

         // 타이머 감소
        jumpBufferTimer -= Time.deltaTime;
        coyoteTimer -= Time.deltaTime;
        
        Interaction();
        Monster_Interaction();
        UpdateAnimation();

    }
    void FixedUpdate()
    {   
        if (isDead) return;

        isGrounded = false;
        isTouchingWall = false;

        Jump();
        Move();

        if (isTouchingWall && !isGrounded && rb.velocity.y < 0)
        {
            rb.velocity = new Vector2(rb.velocity.x, -wallSlideSpeed);
        }
    }

    void Move()
    {
        if (!canMove)
        {
            // 이동 잠금 상태
            rb.velocity = new Vector2(0, rb.velocity.y);
            return;
        }

        moveInput = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);

        // 방향 전환
        if (moveInput != 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = originScaleX * Mathf.Sign(moveInput);
            transform.localScale = scale;
        }
    }
    public void LockMovement(bool lockMove)
    {
        canMove = !lockMove;

        if (lockMove)
            rb.velocity = Vector2.zero;
    }

    void Jump()
    {
        if (jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            
            isGrounded = false;
            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
        }
    }

    void OnCollisionStay2D(Collision2D col)
    {
        if (col.gameObject.layer != LayerMask.NameToLayer("Ground"))
            return;

        foreach (ContactPoint2D contact in col.contacts)
        {
            // 벽 접촉 (좌 / 우)
            if (Mathf.Abs(contact.normal.x) > 0.5f)
            {
                isTouchingWall = true;
            }

            // 바닥 접촉
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                coyoteTimer = coyoteTime;
            }
        }
    }


    void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            isTouchingWall = false;
            isGrounded = false;
        }
    }

    // 상호작용 <<test>>
    void Interaction()
    {
        if (!Input.GetKeyDown(KeyCode.Z)) return;

        Debug.Log("Z눌림");
        Collider2D target = Physics2D.OverlapCircle(
            transform.position,
            interactRadius,
            NpcLayer
        );
        
        if (target == null) {
            Debug.Log("개체 없음");
            return;
        }
        Debug.Log("개체 발견");
        HandleInteraction(target);
    }
    void HandleInteraction(Collider2D col)
    {
        if (col.CompareTag("NPC"))
        {
            NPC npc = col.GetComponent<NPC>();
            npc?.Talk();
        }
        else if (col.CompareTag("Item"))
        {
            Item item = col.GetComponent<Item>();
            item?.PickUp();
        }
    }
    void Monster_Interaction()
    {
        if (!Input.GetKeyDown(KeyCode.LeftControl)) return;

        Debug.Log("Ctrl눌림");
        Collider2D target = Physics2D.OverlapCircle(
            transform.position,
            interactRadius,
            MonsterLayer
        );

        if (target == null) {
            Debug.Log("개체 없음");
            return;
        }
        Debug.Log("개체 발견");
        // ===뮤직 톡톡 이어지는 함수!===
    }
    // 애니메이션 제어(run, jump, idle)
    void UpdateAnimation()
    {
        if (anim == null) return;
        if (!isGrounded && rb.velocity.y > 0.01f)
        {
            anim.SetInteger("AnimationState", (int)States.jump);
        }
        else if (Mathf.Abs(moveInput) > 0)
        {
            anim.SetInteger("AnimationState", (int)States.run);
        }
        else
        {
            anim.SetInteger("AnimationState", (int)States.idle);
        }
    }
    // 공격 받음 <<test>>
    public void TakeDamage(float dmg)
    {
        if (isUnBeatTime) return;
        currentHP -= dmg;
        StartCoroutine(UnBeatTime());
    }

    // 피격 무적 시간 <<test>>
    IEnumerator UnBeatTime()
    {
        isUnBeatTime = true;

        float countTime = 0f;

        while (countTime < unbeatTime)
        {
            // 깜빡임 효과
            spriteRenderer.color = new Color(1f, 1f, 1f, 0.4f);
            yield return new WaitForSeconds(0.1f);

            spriteRenderer.color = new Color(1f, 1f, 1f, 1f);
            yield return new WaitForSeconds(0.1f);
            countTime += 0.2f;
        }

        spriteRenderer.color = Color.white;
        isUnBeatTime = false;
    }
}



