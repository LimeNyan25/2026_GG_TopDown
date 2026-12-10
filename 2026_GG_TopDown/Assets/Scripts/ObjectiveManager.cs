
using UnityEngine;
using TMPro;

public class ObjectiveManager : MonoBehaviour
{
    public TMP_Text objectiveText;

    // [추가] 목표 문구 변경 함수
    public void ChangeObjective(string newObjective)
    {
        objectiveText.text = newObjective;
    }
    // [테스트] 목표 문구 변경 확인
    public void TestChangeObjective()
    {
        ChangeObjective("베네딕토와 대화하자");
    }
}

