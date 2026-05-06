using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class MouseManager : MonoBehaviour
{
    public static MouseManager Instance;
    public event Action<Vector3> eventCursorOnClicked;
    public event Action<GameObject> eventAttackEnemyClicked;
    RaycastHit hitInfo;

    public Texture2D point,Doorway,Attack,target,arrow;
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this);
    }
    private void Update()
    {
        SetCursorTexture();
        if (EventSystem.current.IsPointerOverGameObject()) return;
        MouseControl();
    }

    /// <summary>
    /// 更换贴纸
    /// </summary>
    private void SetCursorTexture()
    {
        if(EventSystem.current.IsPointerOverGameObject())
        {
            Cursor.SetCursor(arrow, Vector2.zero, CursorMode.Auto);
            return;
        }
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if(Physics.Raycast(ray ,out hitInfo))
        {
            switch (hitInfo.collider.tag)
            {
                case "Ground":
                    Cursor.SetCursor(target, new Vector2(16, 16), CursorMode.Auto);
                    break;
                case "Enemy":
                    Cursor.SetCursor(Attack, new Vector2(16, 16), CursorMode.Auto);
                    break;
                case "Teleport":
                    Cursor.SetCursor(Doorway, new Vector2(16, 16), CursorMode.Auto);
                    break;
                case "Item":
                    Cursor.SetCursor(point, new Vector2(16, 16), CursorMode.Auto);
                    break;
                default:
                    Cursor.SetCursor(arrow, new Vector2(16, 16), CursorMode.Auto);
                    break;
            }
        }
    }
     private void MouseControl()
    {
         if(Input.GetMouseButton(0)&&hitInfo.collider!=null)
        {
            if(hitInfo.collider.gameObject.CompareTag("Ground"))
            { 
                eventCursorOnClicked?.Invoke(hitInfo.point);
            }
            if (hitInfo.collider.gameObject.CompareTag("Enemy"))
            {
                eventAttackEnemyClicked?.Invoke(hitInfo.collider.gameObject);
            }
            if (hitInfo.collider.gameObject.CompareTag("Rock"))
            {
                eventAttackEnemyClicked?.Invoke(hitInfo.collider.gameObject);
            }
            if (hitInfo.collider.gameObject.CompareTag("Teleport"))
            {
                eventCursorOnClicked?.Invoke(hitInfo.point);
            }
            if (hitInfo.collider.gameObject.CompareTag("Item"))
            {
                eventCursorOnClicked?.Invoke(hitInfo.point);
            }
        }
    }
}
