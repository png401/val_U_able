using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    // questID → 상태
    // false = 진행 중
    // true  = 완료
    public static QuestManager Instance;

    private Dictionary<string, bool> quests = new Dictionary<string, bool>();

    // 퀘스트 시작 -> 생김(visible)
    public void StartQuest(string questID)
    {
        if (!quests.ContainsKey(questID))
        {
            quests.Add(questID, false);
            Debug.Log($"퀘스트 시작: {questID}"); // questID = "MerchantQuest"(임시)
        }
    }

    // 퀘스트 완료 -> 사라짐(invisible)
    public void CompleteQuest(string questID)
    {
        if (quests.ContainsKey(questID))
        {
            quests[questID] = true;
            Debug.Log($"퀘스트 완료: {questID}");
        }
    }

    // 완료 여부 확인
    public bool IsCompleted(string questID)
    {
        return quests.ContainsKey(questID) && quests[questID];
    }
}
