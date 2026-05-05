using UnityEngine;
using UnityEngine.SceneManagement;

public class SellManager : MonoBehaviour
{
    public void Sell()
    {
        int price = GameData.level * 2000;
        

        GameData.gold += price;

        Debug.Log("판매 완료! +" + price);

        GameData.Reset();

        SceneManager.LoadScene("main1");
    }
}