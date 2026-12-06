namespace DryCleaner.Wasm.Components;

public static class OrderStatuses
{
    public static IReadOnlyDictionary<int, string> All { get; } = new Dictionary<int, string>
    {
        [0] = "Принят",
        [1] = "В обработке",
        [2] = "Готов",
        [3] = "Выдан",
        [4] = "Отменён"
    };

    public static string GetName(int status) =>
        All.TryGetValue(status, out var name) ? name : "Неизвестный статус";
}
