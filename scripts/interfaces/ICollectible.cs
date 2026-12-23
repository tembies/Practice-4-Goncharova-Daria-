using Godot;

// Интерфейс предметов, которые можно добавить в инвентарь
public interface ICollectible : IInteractable
{
    // Предоставляет данные предмета для сохранения в массиве
    string ItemText { get; }

    // Сохраняет содержимое до удаления предмета со сцены
    void Collect(Godot.Collections.Array<string> inventory, Label counter)
    {
        // Добавляет текст предмета в инвентарь игрока
        inventory.Add(ItemText);
        // Обновляет счётчик собранных предметов на экране
        counter.Text = inventory.Count.ToString();
        // Вызывает последствия подбора у предмета
        OnCollect();
    }

    // Определяет поведение предмета после добавления в инвентарь
    void OnCollect();
}
