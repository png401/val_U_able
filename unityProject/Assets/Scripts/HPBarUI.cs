using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HPBarUI : MonoBehaviour
{

    public Slider slider;

    public int maxHP = 100;
    public int currentHP;

    // Start is called before the first frame update
    void Start()
    {
        currentHP = maxHP;
        slider.minValue = 0;
        slider.maxValue = maxHP;
        slider.value = currentHP;
    }

    public void TakeDamage(int dmg)
    {
        //최솟값~최댓값 사이로 제한해줌 hp
        currentHP = Mathf.Clamp(currentHP - dmg, 0, maxHP);
        slider.value = currentHP;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
