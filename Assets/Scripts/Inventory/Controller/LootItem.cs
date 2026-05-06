using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LootItem : MonoBehaviour
{
    [System.Serializable]
     public class LootGameObject
    {
        public GameObject item;
        [Range(0, 1)]
        public float weight;
    }
    public LootGameObject[] lootGameObjects;
    /// <summary>
    /// 生成战利品 依次循环每个物品 当成功后立即退出
    /// </summary>
    public void SpawnLoot()
    {
        float rangeWeight = Random.value;
        for (int i = 0; i < lootGameObjects.Length; i++)
        {
            if (rangeWeight < lootGameObjects[i].weight)
            {
                Instantiate(lootGameObjects[i].item, transform.position + Vector3.up * 2f, Quaternion.identity);
                break;
            }
        }
    }
}
