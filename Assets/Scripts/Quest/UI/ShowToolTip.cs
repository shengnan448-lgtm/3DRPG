using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ShowToolTip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    ItemUI itemUI;
    private void Awake()
    {
        itemUI = GetComponent<ItemUI>();
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        QuestUI.Instance.toolTipUI.gameObject.SetActive(true);
        QuestUI.Instance.toolTipUI.SetUpToolTipUI(itemUI.currentItem_SO);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        QuestUI.Instance.toolTipUI.gameObject.SetActive(false);
    }
}
