using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager instance { get; private set; }

    public EnergyBar health;
    public EnergyBar bossHealth;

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
