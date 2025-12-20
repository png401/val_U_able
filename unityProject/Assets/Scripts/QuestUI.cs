using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuestUI : MonoBehaviour
{
    [Header("Star UI")]
    public Image[] stars;              // 별 3개
    public Sprite emptyStar;
    public Sprite filledStar;

    [Header("Quest UI")]
    public GameObject questTextObject; // 퀘스트 텍스트 부모
    public TextMeshProUGUI questText;  // 퀘스트 내용

     private List<string> questIDs = new List<string>()
    {
        "MerchantQuest",
        "ChildQuest"
    };
    // Start is called before the first frame update
    void Start()
    {
        UpdateUI();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateUI();
    }
    void UpdateUI()
    {
        UpdateQuestText();
        UpdateStars();
    }
 void UpdateQuestText()
    {
        string currentQuest = GetCurrentQuest();

        if (currentQuest == null)
        {
            questTextObject.SetActive(false);
        }
        else
        {
            questTextObject.SetActive(true);
            questText.text = GetQuestDescription(currentQuest);
        }
    }

    string GetCurrentQuest()
    {
        foreach (string questID in questIDs)
        {
            if (!QuestManager.Instance.IsCompleted(questID))
                return questID;
        }
        return null;
    }

    string GetQuestDescription(string questID)
    {
        switch (questID)
        {
            case "MerchantQuest":
                return "상인의 상자를 찾아 전달하자";
            case "ChildQuest":
                return "아이에게 비스킷을 가져다주자";
            default:
                return "";
        }
    }

    // ---------------------------
    // 별(성취도) 처리
    // ---------------------------
    void UpdateStars()
    {
        bool allCompleted = true;

        foreach (string questID in questIDs)
        {
            if (!QuestManager.Instance.IsCompleted(questID))
            {
                allCompleted = false;
                break;
            }
        }

        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].sprite = allCompleted ? filledStar : emptyStar;
        }
    }

}
