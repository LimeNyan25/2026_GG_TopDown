
using UnityEngine;
using System.Collections.Generic;

public class FollowerPath : MonoBehaviour
{
    // [추가] 플레이어가 지나간 위치와 시간 기록
    private struct PathPoint
    {
        public Vector2 position;
        public float time;

        public PathPoint(Vector2 pos, float t)
        {
            position = pos;
            time = t;
        }
    }

    private List<PathPoint> path = new List<PathPoint>();

    // [추가] 위치 기록 간격
    public float sampleInterval = 0.1f;

    private float sampleTimer = 0f;

    void Start()
    {
        // [추가] 처음 시작 위치 기록
        path.Add(new PathPoint(transform.position, Time.time));
    }

    void Update()
    {
        sampleTimer += Time.deltaTime;

        if (sampleTimer >= sampleInterval)
        {
            sampleTimer = 0f;

            // [추가] 현재 플레이어 위치 기록
            path.Add(new PathPoint(transform.position, Time.time));
        }

        // [추가] 오래된 기록 정리
        while (path.Count > 2 && path[0].time < Time.time - 10f)
        {
            path.RemoveAt(0);
        }
    }

    // [추가] 일정 시간 전 플레이어의 위치 가져오기
    public Vector2 GetPositionAtDelay(float delay)
    {
        if (path.Count == 0)
        {
            return transform.position;
        }

        float targetTime = Time.time - delay;

        if (targetTime <= path[0].time)
        {
            return path[0].position;
        }

        for (int i = 1; i < path.Count; i++)
        {
            if (path[i].time >= targetTime)
            {
                PathPoint before = path[i - 1];
                PathPoint after = path[i];

                float t = Mathf.InverseLerp(
                    before.time, after.time, targetTime
                );

                return Vector2.Lerp(
                    before.position, after.position, t
                );
            }
        }

        return path[path.Count - 1].position;
    }

    // [추가] 방 이동 등으로 경로를 초기화할 때 사용
    public void ResetPath()
    {
        path.Clear();
        path.Add(new PathPoint(transform.position, Time.time));
    }
}
