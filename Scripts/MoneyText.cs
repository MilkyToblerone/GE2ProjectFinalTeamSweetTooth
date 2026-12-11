using System.Collections;
using TMPro;
using UnityEngine;
public class MoneyText : MonoBehaviour
{
    [SerializeField] private float countDuration = 0.6f;
    [SerializeField] private string prefix = "Money = ";
    [SerializeField] private string format = "F2";
    [SerializeField] private float punchScale = 1.2f;   

    public TMP_Text text;
    private float displayedMoney;
    private Coroutine countRoutine;
    void Start()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        displayedMoney = GameManager.Instance.Money;
        SetText(displayedMoney);
        GameManager.Instance.MoneyChanged += OnMoneyChanged;
    }

    private void OnMoneyChanged(float newMoney)
    {
        if (countRoutine != null)
            StopCoroutine(countRoutine);

        countRoutine = StartCoroutine(CountTo(newMoney));
    }

    private IEnumerator CountTo(float target)
    {
        float start = displayedMoney;
        float duration = Mathf.Max(countDuration, 0.01f);
        float t = 0f;

        while (t < 1f)
        {
            t = Mathf.Min(t + Time.unscaledDeltaTime / duration, 1f);
            float eased = 1f - Mathf.Pow(1f - t, 3f);

            displayedMoney = Mathf.Lerp(start, target, eased);
            SetText(displayedMoney);
            yield return null;
        }

        displayedMoney = target;
        SetText(displayedMoney);
        countRoutine = null;
    }

    private void SetText(float value)
    {
        text.text = prefix + value.ToString(format);
    }
}