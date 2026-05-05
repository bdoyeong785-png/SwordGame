using UnityEngine;
using TMPro;

public class ShowUI : MonoBehaviour
{
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI attackText;
    public TextMeshProUGUI goldText;

    void Update()
    {
        levelText.text = "현재 레벨: " + GameData.level;
        attackText.text = "공격력: " + GameData.attack;
        goldText.text = "골드: " + GameData.gold;
    }
}
