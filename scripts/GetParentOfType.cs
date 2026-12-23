using Godot;

// Дополнительные методы для работы с деревом узлов Godot
public static class NodeExtensions
{
    // Ищет ближайшего родителя, соответствующего типу или интерфейсу T
    public static T GetParentOfType<T>(this Node node) where T : class
    {
        // Начинает поиск с родителя переданного узла
        Node current = node.GetParent();

        while (current != null)
        {
            if (current is T typedParent)
            {
                return typedParent;
            }
            // Поднимается на один уровень выше по дереву сцены
            current = current.GetParent();
        }

        // Подходящий родитель отсутствует
        return null;
    }
}