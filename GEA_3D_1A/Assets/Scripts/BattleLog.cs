using UnityEngine;
using System.Collections.Generic;

public class BattleLog : MonoBehaviour
{
    public int[] damager = { 1200, 3500, 800, 12000, 3500, 950 };

    public int criticalLine = 3000;

    [ContextMenu("전투 기록")]

    void ShowBattleLog()
    {
        int totalDamage = 0;
        List<int> criticals = new List<int>();

        foreach (int i in damager)
        {
            totalDamage += i;

            if (i < criticalLine) continue;
            
            criticals.Add(i);
        }

        Debug.Log("총 데미지 " + totalDamage);
        Debug.Log("치명타" + criticals.Count + "회");

        foreach (int damage in criticals)
        {
            Debug.Log("치명타" +  damage);
        }
    }
}
