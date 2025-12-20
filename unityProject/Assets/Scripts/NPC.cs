using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPC : MonoBehaviour
{
    [Header("NPC Info")]
    public int npcID;
    [Header("Dialogue")]
    [TextArea] public string[] mch_Dialogue={
        "아이고 깜짝이야, 처음 보는 얼굴이네.",
        "혹시 부탁 하나 들어주겠나?",
        "저-기 선착장 근처 상자에 오늘 팔아야 할 물건들이 가득 담겨 있단다. 가져오면 내가 사례를 두둑이 해주지.",
        // 해결 후
        "너무 고맙구나. 덕분에 오늘 장사를 할 수 있겠어.",
        "보답으로 이 비스킷을 주마. 배가 고플 때 도움이 될 거야."
        };
    [TextArea] public string[] chd_Dialogue ={
        "...",
        "배가 너무 고파요... 사 먹을 돈이 없어서 이틀째 아무것도 먹지 못했어요...",
        // 해결 후
        "진짜요? 감사해요…",
        "(보라색 물약을 내민다)",
        "저희 집에서 오래전부터 내려온 건데 아마 귀한 술 같아요."
    };
    public void Talk()
    {
        if (npcID == 0) // 상인
        {
            Debug.Log("상인NPC와 대화 시작");
            StartCoroutine(Talk_Merchant());
        }
        else if (npcID == 1) // 아이
        {
            Debug.Log("아이NPC와 대화 시작");
            StartCoroutine(Talk_Child());
        }
    }
    
    IEnumerator Talk_Merchant()
    {
        Player player = FindObjectOfType<Player>();

        if (!QuestManager.Instance.IsCompleted("MerchantQuest"))
        {
            player.LockMovement(true);

            Debug.Log(mch_Dialogue[0]);
            yield return new WaitForSeconds(2f);
            Debug.Log(mch_Dialogue[1]);
            yield return new WaitForSeconds(2f);

            player.LockMovement(false);

            QuestManager.Instance.StartQuest("MerchantQuest"); // 퀘스트 시작
        }
        // 상인_도전과제 해결 -> correct = true 변경
        else if(QuestManager.Instance.IsCompleted("MerchantQuest")) //== 에러 방지용==
        //else if (Inventory.Instance.HasItem("Box", 1)) // (임시)인벤토리에 박스가 있으면
        {
            QuestManager.Instance.CompleteQuest("MerchantQuest"); // 퀘스트 완료
            player.LockMovement(true);

            Debug.Log(mch_Dialogue[2]);
            yield return new WaitForSeconds(2f);
            Debug.Log(mch_Dialogue[3]);
            yield return new WaitForSeconds(2f);
            Debug.Log("비스킷 5개를 획득했다!");
            // 인벤토리에 비스킷 추가
            player.LockMovement(false);
        }
        else // 이미 완료한 후 <- 굳이 싶긴 함
        {
            Debug.Log("상인은 바쁘게 움직이고 있다.");
        } 
    }
    IEnumerator Talk_Child()
    {   
        Player player = FindObjectOfType<Player>();
        if (!QuestManager.Instance.IsCompleted("ChildQuest") 
        //&& Inventory.Instance.HasItem("Biscuit", 1)
        ) // (임시)
        {
            player.LockMovement(true);
            QuestManager.Instance.StartQuest("ChildQuest"); // 퀘스트 시작
            Debug.Log(chd_Dialogue[0]);
            yield return new WaitForSeconds(2f);
            Debug.Log(chd_Dialogue[1]);
            yield return new WaitForSeconds(2f);

            // 인벤토리에서 비스킷 5개 제거
            QuestManager.Instance.CompleteQuest("ChildQuest"); // 퀘스트 완료

            Debug.Log(chd_Dialogue[2]);
            yield return new WaitForSeconds(2f);
            Debug.Log(chd_Dialogue[3]);
            yield return new WaitForSeconds(2f);
            Debug.Log(chd_Dialogue[4]);
            yield return new WaitForSeconds(2f);

            Debug.Log("파란색 물약을 획득했다! (마시면 좋은 일이 생길지도?)");
            // 인벤토리에 파란색 물약 추가

            player.LockMovement(false);
        }
        else // 이미 완료한 후 <- 굳이 싶긴 함
        {
            Debug.Log("아이는 행복한 미소를 짓고 있다.");
        }       
    }
}