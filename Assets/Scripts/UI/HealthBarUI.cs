using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public Transform healthBarTransform;
    public GameObject healthBarPrefab;
    private GameObject healthBar;
    private Transform mainCamera;
    [Header("是否持续可见")]
    public bool alawysVisiable;
    public const float timer = 2f;
    private float lastTime;
    private void OnEnable()
    {
        mainCamera = Camera.main.transform;
        foreach (var item in FindObjectsOfType<Canvas>())
        {
            if (item.renderMode == RenderMode.WorldSpace)
            {
                healthBar = Instantiate(healthBarPrefab, item.transform);
                healthBar.transform.GetChild(0).GetComponent<Image>().fillAmount = 1;
            }
        }
        healthBar.SetActive(alawysVisiable);
        lastTime = timer;
    }
    public void UpdateHealthBar(int damage, int maxHealth)
    {
        if (damage <= 0)
        {
            Destroy(healthBar);
            return;
        }
        lastTime = timer;
        healthBar.SetActive(true);
        healthBar.transform.GetChild(0).GetComponent<Image>().fillAmount = (float)damage / maxHealth;
    }
    private void LateUpdate()
    {
        if (healthBar != null)
        {
            healthBar.transform.position = healthBarTransform.position;
            healthBar.transform.forward = mainCamera.forward;
            if (lastTime <= 0 && !alawysVisiable)
            {
                healthBar.SetActive(false);
            }
            else
                lastTime -= Time.deltaTime;

        }
    }
}
