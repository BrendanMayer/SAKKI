using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager instance { get; private set; }

    [SerializeField] private EnergyBar health;
    [SerializeField] private EnergyBar bossHealth;

    [SerializeField] private float maxHealth = 100f;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        
    }

    private void Start()
    {
        health.SetMaxPoints(maxHealth);
        health.SetPoints(maxHealth);
        
        bossHealth.SetMaxPoints(maxHealth);
        bossHealth.SetPoints(maxHealth);
    }
}
