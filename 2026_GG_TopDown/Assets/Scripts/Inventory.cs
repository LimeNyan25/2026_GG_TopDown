using UnityEngine;
using TMPro;
public class Inventory : MonoBehaviour
{
    public int keys = 0;
    public TMP_Text keyText;
    void Start()   // 이 함수를 새로 추가
    {
        keys = GameData.keys;
        keyText.text = "열쇠 " + keys;
    }

    public void AddKey()
    {
        keys += 1;
        GameData.keys = keys;   // 이 줄 추가
        keyText.text = "열쇠 " + keys;
    }

    public void UseKey(int amount)
    {
        keys -= amount ;
        GameData.keys = keys;   // 이 줄 추가
        keyText.text = "열쇠 " + keys;
    }
}
