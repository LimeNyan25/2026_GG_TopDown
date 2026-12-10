
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float chaseRange = 5f;
    public Transform player;
    public DialogueBox dialogueBox;
    private Rigidbody2D rb;

    // [추가] 플레이어 게임오버 기능
    private PlayerStats playerStats;

    public Sprite[] downSprites;
    public Sprite[] upSprites;
    public Sprite[] leftSprites;
    public Sprite[] rightSprites;
    private Sprite[] currentSprites;
    private float frameTimer = 0f;
    private int frameIndex = 0;
    public float frameTime = 0.15f;
    private SpriteRenderer sr;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        currentSprites = downSprites;

        // [추가] 플레이어의 PlayerStats 가져오기
        playerStats = player.GetComponent<PlayerStats>();
    }

    void Update()
    {
        Vector2 toPlayer = player.position - transform.position;

        if (dialogueBox.isOpen || toPlayer.magnitude > chaseRange)
        {
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            rb.linearVelocity = toPlayer.normalized * moveSpeed;

            if (rb.linearVelocity.y > 1f) { currentSprites = upSprites; }
            else if (rb.linearVelocity.y < -1f) { currentSprites = downSprites; }
            else if (rb.linearVelocity.x < 0) { currentSprites = leftSprites; }
            else { currentSprites = rightSprites; }
        }

        if (rb.linearVelocity != Vector2.zero)
        {
            frameTimer -= Time.deltaTime;

            if (frameTimer <= 0f)
            {
                frameTimer = frameTime;
                frameIndex += 1;

                if (frameIndex >= currentSprites.Length)
                {
                    frameIndex = 0;
                }
            }
        }
        else
        {
            frameIndex = 0;
        }

        sr.sprite = currentSprites[frameIndex];
    }

    // [추가] 플레이어와 접촉하면 게임오버
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("적 트리거 감지!");

        if (other.CompareTag("Player"))
        {
            Debug.Log("플레이어 확인!");

            if (playerStats != null)
            {
                playerStats.GameOver();
            }
            else
            {
                Debug.LogError("PlayerStats를 찾을 수 없습니다!");
            }
        }
    }
}
