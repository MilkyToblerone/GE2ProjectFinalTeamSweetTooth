using System;
using UnityEngine;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private float money;
    [SerializeField] public StaminaController StaminaController;
    public ObjectGrabber objectGrabber;
    public int multi;
    [SerializeField] public GameObject player;
    public float Money => money;
    public event Action<float> MoneyChanged;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void AddMoney(float amount)
    {
        if (amount <= 0f)
            return;

        money = Mathf.Round((money + amount) * 100f) / 100f * multi;
        MoneyChanged?.Invoke(money);
    }
    public bool SpendMoney(float amount)
    {
        if (amount < 0f || money < amount)
            return false;

        money = Mathf.Round((money - amount) * 100f) / 100f;
        MoneyChanged?.Invoke(money);
        return true;
    }
}
