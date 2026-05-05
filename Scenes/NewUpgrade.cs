using UnityEngine;
using UnityEngine.SceneManagement;

public class NewUpgrade : MonoBehaviour
{
    public string nextSceneName;

    public void TryUpgrade()
    {
        int baseCost = GameData.level * 500;
        int totalCost = baseCost - 500;

        if (GameData.gold < totalCost)
        {
            Debug.Log("골드 부족!");
            return;
        }

        GameData.gold -= totalCost;

        float successRate = 0.95f - (GameData.level * 0.05f);
        float rand = Random.value;

        if (rand <= successRate)
        {
            Debug.Log("강화 성공!");

            GameData.Upgrade();
            GameData.Save();

            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.Log("강화 실패...");
            GameData.Save();
        }
    }
}