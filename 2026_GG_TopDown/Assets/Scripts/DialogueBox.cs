
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class DialogueBox : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text nameText;
    public TMP_Text bodyText;

    // 요한의 초상화
    public Image playerPortraitImage;
    public Image portraitImage;

    public GameObject choicePanel;
    public TMP_Text choiceText1;
    public TMP_Text choiceText2;

    public bool isOpen = false;
    public Talk nearTalk;
    public Door nearDoor;

    private Talk current;
    private int index = 0;
    private bool choosing = false;

    // 타자 효과 설정
    [Header("타자 효과 설정")]
    public float typingSpeed = 0.04f;
    private Coroutine typingCoroutine;
    private bool isTyping = false;

    void Update()
    {
        Keyboard kb = Keyboard.current;

        if (kb == null) return;

        if (choosing)
        {
            if (kb.digit1Key.wasPressedThisFrame)
                Choose(1);
            else if (kb.digit2Key.wasPressedThisFrame)
                Choose(2);
        }
        else if (kb.eKey.wasPressedThisFrame)
        {
            if (isOpen)
                Next();
            else if (nearTalk != null)
                nearTalk.Say();
            else if (nearDoor != null)
                nearDoor.Use();
        }
    }

    public void Open(Talk talk)
    {
        current = talk;
        index = 0;
        isOpen = true;

        panel.SetActive(true);

        ShowLine();
    }

    void ShowLine()
    {
        nameText.text = current.lines[index].speaker;

        // 타자 효과 시작
        bodyText.text = "";

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(
            TypeText(current.lines[index].text)
        );

        // [수정] 초상화가 있으면 표시, 없으면 숨기기
        if (current.lines[index].portrait != null)
        {
            portraitImage.sprite = current.lines[index].portrait;
            portraitImage.gameObject.SetActive(true);
        }
        else
        {
            portraitImage.gameObject.SetActive(false);
        }

        bool last = index == current.lines.Length - 1;

        if (last && current.choice1 != "")
        {
            ShowChoices();
        }
    }

    // 한 글자씩 대사 출력
    IEnumerator TypeText(string text)
    {
        isTyping = true;

        foreach (char letter in text)
        {
            bodyText.text += letter;

            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        typingCoroutine = null;
    }

    void Next()
    {
        // 타자 효과 도중 E를 누르면 전체 대사 표시
        if (isTyping)
        {
            if (typingCoroutine != null)
                StopCoroutine(typingCoroutine);

            bodyText.text = current.lines[index].text;

            isTyping = false;
            typingCoroutine = null;

            return;
        }

        index += 1;

        if (index < current.lines.Length)
        {
            ShowLine();
        }
        else
        {
            Talk endedTalk = current;

            Close();

            endedTalk.onDialogueEnd.Invoke();
        }
    }

    void ShowChoices()
    {
        choosing = true;

        choiceText1.text = "1. " + current.choice1;
        choiceText2.text = "2. " + current.choice2;

        choicePanel.SetActive(true);
    }

    void Choose(int number)
    {
        Talk chosen = current;

        Close();

        if (number == 1)
            chosen.onChoice1.Invoke();
        else
            chosen.onChoice2.Invoke();
    }

    void Close()
    {
        // 대화 종료 시 타자 효과 정지
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        isTyping = false;

        choosing = false;
        isOpen = false;

        panel.SetActive(false);
        choicePanel.SetActive(false);
    }
}
