using SecurityApp.Data;
using SecurityApp.Models;

namespace SecurityApp.UI;

/// <summary>
/// Общие методы для окон: сообщения об ошибках, номера новых объектов, русские названия перечислений.
/// </summary>
public static class UiHelper
{
    public static void ShowError(string message)
    {
        
        MessageBox.Show(message.Split(" (Parameter")[0], "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    /// <summary>Следующий свободный номер: самый большой номер в хранилище + 1.</summary>
    public static int NextId<T>(Repository<T> repository) where T : class, IEntity
    {
        int max = 0;
        foreach (var item in repository.GetAll())
        {
            if (item.Id > max) max = item.Id;
        }
        return max + 1;
    }

    public static string ToText(CallReason? reason)
    {
        switch (reason)
        {
            case CallReason.FalseAlarm: return "ложное срабатывание";
            case CallReason.DisarmViolation: return "нарушение правил отключения";
            case CallReason.Intrusion: return "проникновение посторонних";
            default: return "не установлена";
        }
    }

    public static string ToText(HouseType type)
    {
        return type == HouseType.Brick ? "кирпичный" : "панельный";
    }

    public static string ToText(DoorType type)
    {
        switch (type)
        {
            case DoorType.Metal: return "металлическая";
            case DoorType.Wooden: return "деревянная";
            default: return "другая";
        }
    }

    public static string ToText(BalconyType type)
    {
        switch (type)
        {
            case BalconyType.Separate: return "отдельный";
            case BalconyType.Combined: return "совмещённый";
            default: return "нет";
        }
    }
}
