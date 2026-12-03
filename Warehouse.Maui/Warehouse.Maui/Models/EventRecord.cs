namespace Warehouse.Maui.Models;

/// <summary>Запись журнала событий.</summary>
public class EventRecord
{
    public DateTime Time { get; init; } = DateTime.Now;
    public string Text { get; init; } = "";
    public bool IsWarning { get; init; }

    public string TimeText => Time.ToString("dd.MM.yyyy HH:mm");
    public string Icon => IsWarning ? "⚠️" : "🔔";
}
