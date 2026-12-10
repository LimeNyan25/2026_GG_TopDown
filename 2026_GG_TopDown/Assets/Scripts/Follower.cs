
using UnityEngine;

public class Follower : MonoBehaviour
{
    [Header("따라갈 대상")]
    public FollowerPath playerPath;

    [Header("이동 설정")]
    public float moveSpeed = 3f;
    public float followDelay = 0.8f;
    public float stopDistance = 0.5f;

    [Header("애니메이션")]
    public Sprite[] downSprites;
    public Sprite[] upSprites;
    public Sprite[] leftSprites;
    public Sprite[] rightSprites;
    public float frameTime = 0.15f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private Sprite[] currentSprites;
    private int frameIndex = 0;
    private float frameTimer = 0f;
    // [추가] 마지막으로 바라본 방향 저장
    private Vector2 facingDirection = Vector2.down;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        currentSprites = downSprites;

        // [추가] 플레이어와 아군의 충돌 무시
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            Collider2D playerCollider =
                player.GetComponent<Collider2D>();

            Collider2D followerCollider =
                GetComponent<Collider2D>();

            if (playerCollider != null && followerCollider != null)
            {
                Physics2D.IgnoreCollision(
                    playerCollider,
                    followerCollider
                );
            }
        }
    }

    void FixedUpdate()
    {
        if (playerPath == null || rb == null) return;

        Vector2 playerPosition = playerPath.transform.position;
        float distance = Vector2.Distance(rb.position, playerPosition);

        // [추가] 플레이어 근처에 도착하면 물리 이동 정지
        if (distance <= stopDistance)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.Sleep();
            return;
        }

        // [추가] 거리가 멀어지면 물리 이동 다시 활성화
        if (!rb.simulated)
            rb.simulated = true;

        rb.WakeUp();

        Vector2 targetPosition = playerPath.GetPositionAtDelay(followDelay);
        Vector2 direction = targetPosition - rb.position;

        if (direction.magnitude > 0.15f)
            rb.linearVelocity = direction.normalized * moveSpeed;
        else
            rb.linearVelocity = Vector2.zero;
    }

    void Update()
    {
        if (rb == null || sr == null) return;

        Vector2 movement = rb.linearVelocity;

        // [수정] 실제 이동 중일 때만 바라보는 방향 갱신
        if (movement.magnitude > 0.1f)
        {
            if (Mathf.Abs(movement.x) > Mathf.Abs(movement.y))
            {
                facingDirection = movement.x < 0 ? Vector2.left : Vector2.right;
            }
            else
            {
                facingDirection = movement.y < 0 ? Vector2.down : Vector2.up;
            }
        }

        // [수정] 마지막으로 바라본 방향의 스프라이트 선택
        if (facingDirection == Vector2.up)
            currentSprites = upSprites;
        else if (facingDirection == Vector2.down)
            currentSprites = downSprites;
        else if (facingDirection == Vector2.left)
            currentSprites = leftSprites;
        else
            currentSprites = rightSprites;

        // [수정] 이동 중일 때만 걷기 애니메이션
        if (movement.magnitude > 0.1f &&
            currentSprites != null &&
            currentSprites.Length > 0)
        {
            frameTimer -= Time.deltaTime;

            if (frameTimer <= 0f)
            {
                frameTimer = frameTime;
                frameIndex++;

                if (frameIndex >= currentSprites.Length)
                    frameIndex = 0;
            }
        }
        else
        {
            // [추가] 멈추면 해당 방향의 첫 번째 프레임 표시
            frameIndex = 0;
            frameTimer = frameTime;
        }

        if (currentSprites != null && currentSprites.Length > 0)
        {
            sr.sprite = currentSprites[frameIndex];
        }
    }
}