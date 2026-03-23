using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System;


public class HealthBar : MonoBehaviour
{
    [SerializeField] Image healthSlider;
    [SerializeField] float maxHealth = 100;
    [SerializeField] float currentHealth;
    [SerializeField] LevelSelection levelSelection;
    private float lerpSpeed = 0.02f;



    void Start()
    {
        currentHealth = maxHealth;
    }

    void Update()
    {
        if (healthSlider.fillAmount != currentHealth/maxHealth)
        {
            healthSlider.fillAmount = currentHealth/maxHealth;
        }
        CheckDamage();
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        Debug.Log("Damage Taken");
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }

    public void CheckDamage()
    {
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        levelSelection.LoadScene("LoadingScene");
        levelSelection.SelectedLevelInt(1);
    }

    public void ResetHP()
    {
        currentHealth = 10;
    }
}