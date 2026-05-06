using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ToolTipUI : MonoBehaviour
{
    public Text textName;
    public Text textDescription;
    private RectTransform rectTransform;
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }
    private void OnEnable()
    {
        UpdatePosition();
    }
    public void SetUpToolTipUI(Item_SO item_SO)
    {
        textName.text = item_SO.name;
        textDescription.text = item_SO.description;
    }
    private void Update()
    {
        UpdatePosition();
    }
    public void UpdatePosition()
    {
        Vector3 mousePosition = Input.mousePosition;
        Vector3[] corners = new Vector3[4];
        rectTransform.GetWorldCorners(corners);
        float x = corners[3].x - corners[0].x;
        float y = corners[1].y - corners[0].y;
        if(mousePosition.x<x)
        {
            rectTransform.position = mousePosition + Vector3.right*x * 0.7f;
        }
        else if(mousePosition.y<y)
        {
            rectTransform.position = mousePosition + Vector3.up *y* 0.7f;
        }
        else
        {
            rectTransform.position = mousePosition + Vector3.left*x * 0.7f;
        }
    }
}
