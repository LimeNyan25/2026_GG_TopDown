
using UnityEngine;

public class AutoMove : MonoBehaviour
{
    // [추가] 이동할 목적지
    public Transform target;

    // [추가] 플레이어가 범위에 들어왔을 때 실행
    void OnTriggerEnter2D(Collider2D other)
    {
        // [추가] 플레이어인지 확인
        if (other.CompareTag("Player"))
        {
            // [추가] 같은 씬 안에서 위치 이동
            other.transform.position = target.position;
        }
    }
}
