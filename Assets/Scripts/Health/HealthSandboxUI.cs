using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

public class HealthSandboxUI : MonoBehaviour
{
    [SerializeField] private Text healthText;
    [SerializeField] private RectTransform healthBarFill;
    [SerializeField] private Text stateText;
    [SerializeField] private InputField amountInput;
    [SerializeField] private Text deathCountText;
    [SerializeField] private Text feedbackText;
    [SerializeField] private Text operationLog;
    [SerializeField] private ScrollRect operationScroll;

    private HealthSystem health;
    private int deathCount;

    private void Awake()
    {
        health = new HealthSystem();
        health.OnDeath += CountDeath;
        UpdateDisplay();
    }

    private void OnDestroy()
    {
        health.OnDeath -= CountDeath;
    }

    public void TakeDamage()
    {
        ApplyOperation("Take Damage", health.TakeDamage);
    }

    public void Heal()
    {
        ApplyOperation("Heal", health.Heal);
    }

    public void ResetHealth()
    {
        int previousHealth = health.CurrentHealth;
        health.Reset();
        deathCount = 0;
        feedbackText.text = "Health and death count reset.";
        RecordOperation("Reset", "-", "completed (void)", previousHealth);
    }

    private void ApplyOperation(string operation, Func<int, bool> apply)
    {
        string input = amountInput.text;
        int previousHealth = health.CurrentHealth;
        if (!int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int amount))
        {
            feedbackText.text = "Operation rejected. Enter a valid 32-bit integer.";
            RecordOperation(operation, FormatInput(input), "rejected (invalid input)", previousHealth);
            return;
        }

        bool accepted = apply(amount);
        feedbackText.text = accepted ? "Operation accepted." : "Operation rejected.";
        RecordOperation(operation, FormatInput(input), accepted ? "true" : "false", previousHealth);
    }

    private static string FormatInput(string input)
    {
        return "\"" + input.Replace("\"", "\\\"") + "\"";
    }

    private void RecordOperation(string operation, string input, string result, int previousHealth)
    {
        string entry = $"{operation}  |  input: {input}  |  result: {result}  |  HP: {previousHealth} -> {health.CurrentHealth}";
        operationLog.text = string.IsNullOrEmpty(operationLog.text) ? entry : entry + "\n" + operationLog.text;
        UpdateDisplay();
        Canvas.ForceUpdateCanvases();
        operationScroll.StopMovement();
        operationScroll.verticalNormalizedPosition = 1f;
    }

    private void UpdateDisplay()
    {
        healthText.text = $"{health.CurrentHealth} / {health.MaxHealth} HP";
        healthBarFill.anchorMax = new Vector2((float)health.CurrentHealth / health.MaxHealth, 1f);
        stateText.text = health.IsDead ? "Dead" : "Alive";
        stateText.color = health.IsDead
            ? new Color32(255, 155, 155, 255)
            : new Color32(131, 224, 185, 255);
        deathCountText.text = $"OnDeath calls: {deathCount}";
    }

    private void CountDeath()
    {
        deathCount++;
    }
}
