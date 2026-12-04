using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class health : MonoBehaviour
{
    [SerializeField]
    private Slider HealthSlider;
    [SerializeField]
    private UnityEvent onDeath;
    [SerializeField]
    private UnityEvent onTakeDamage;
    [SerializeField]
    private LoseHealthEvent[] loseHealthEvents;
    private float currentHealth;
    private float maxHealth;
    public void SetMaxHealt(float health)
    {
        maxHealth = health;
    }
    public void initialize()
    {
        InitializeLoseHealthEvents();
        currentHealth = maxHealth;
        UpdateHealthSlider();
    }
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            onDeath?.Invoke();
        }
        else
        {
            onTakeDamage?.Invoke();
        }
        UpdateHealthSlider();
        CheckLoseHealthEvents();
    }
        private void UpdateHealthSlider()
        {
            if (HealthSlider == null) return;
            HealthSlider.value = currentHealth / maxHealth;
        }

        private void InitializeLoseHealthEvents()
        {
            foreach (var loseHealthEvent in loseHealthEvents)
            {
                loseHealthEvent.hasTriggered = false;
            }
        }

        private void CheckLoseHealthEvents()
        {
            foreach (var loseHealthEvent in loseHealthEvents)
            {
                if (!loseHealthEvent.hasTriggered &&
                    currentHealth / maxHealth <= loseHealthEvent.healthPercentage)
                {
                    loseHealthEvent.hasTriggered = true;
                    loseHealthEvent.onLoseHealth?.Invoke();
                }
            }
        }
    }

    [System.Serializable]
    public class LoseHealthEvent
    {
        [Range(0, 1f)]
        public float healthPercentage;
        public UnityEvent onLoseHealth;
        [HideInInspector]
        public bool hasTriggered;
    }

