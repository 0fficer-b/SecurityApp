namespace SecurityApp.Models;

/// <summary>
/// Причина вызова
/// </summary>
public enum CallReason
{
    FalseAlarm, //ложное срабатывание
    DisarmViolation, //нарушение правил отключения
    Intrusion //проникновение посторонних
}