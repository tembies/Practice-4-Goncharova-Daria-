using Godot;
using System;

// Управляет движением, обзором, взаимодействием и инвентарём игрока
[GlobalClass]
public partial class Player : CharacterBody3D
{
    // Получает силу гравитации из настроек проекта
    private float gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();
    // Скорость передвижения игрока
    [Export]
    private float Speed = 5.0f;
    // Чувствительность управления камерой
    [Export]
    private float MouseSensitivity = 0.002f;
    // Урон за одну атаку
    [Export]
    private float damage = 5f;
    // Хранит тексты собранных предметов
    [Export]
    private Godot.Collections.Array<string> Inventory = new Godot.Collections.Array<string>();

    // Флаг блокировки движения, обзора и атаки во время чтения
    private bool isLocked = false;

    // Захватывает курсор мыши при запуске игры
    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector3 velocity = Velocity;
        velocity.Y -= gravity * (float)delta;

        // Получает направление движения по WASD
        Vector2 input = Input.GetVector("left", "right", "forward", "backward");
        // Учитывает поворот игрока при вычислении направления движения
        Vector3 movementDirection = Transform.Basis * new Vector3(input.X, 0, input.Y);
        velocity.X = movementDirection.X * Speed;
        velocity.Z = movementDirection.Z * Speed;

        // Останавливает игрока, пока открыто окно чтения
        if (isLocked) velocity = Vector3.Zero;
        
        Velocity = velocity;
        MoveAndSlide();
    }

    // Узел, в который попал луч из камеры
    private Node collider;
    // Текущая цель взаимодействия через общий интерфейс
    private IInteractable interactable;

    // Проверяет объект под прицелом и обновляет подсказку о взаимодействии
    public override void _Process(double delta)
    {
        Label label = GetNode<Label>("CanvasLayer/CameraLabel");
        RayCast3D rayCast = GetNode<RayCast3D>("Camera3D/RayCast3D");
        rayCast.ForceRaycastUpdate();

        rayCast.ForceRaycastUpdate();
        collider = rayCast.GetCollider() as Node;
        if (collider != null)
        {
            // Проверяет, реализует ли объект общий интерфейс взаимодействия
            if (collider is IInteractable a) {
                label.Text = $"Press 'E' to interact with {collider.Name}";
                interactable = a;
            }
            else
            {
                // Ищет интерактивный объект среди родителей коллайдера
                interactable = collider.GetParentOfType<IInteractable>();
                if (interactable != null)
                {
                    label.Text = "Press 'E' to interact";
                }

                else
                {
                    label.Text = "";
                }
            }
        }
    }

    // Обрабатывает обзор мышью, выход, взаимодействие и атаку
    public override void _Input(InputEvent @event)
    {
        // Разрешает поворот тела и камеры, когда управление разблокировано
        if (@event is InputEventMouseMotion mouseMotion && !(isLocked))
        {
            RotateY(-mouseMotion.Relative.X * MouseSensitivity);

            Camera3D camera = GetNode<Camera3D>("Camera3D");
            camera.RotateX(-mouseMotion.Relative.Y * MouseSensitivity);
            Vector3 cameraRotation = camera.Rotation;
            // Ограничивает вертикальный угол обзора
            cameraRotation.X = Mathf.Clamp(cameraRotation.X, Mathf.DegToRad(-70), Mathf.DegToRad(70));
            camera.Rotation = cameraRotation;
        }
        // Завершает игру при выполнении действия quit
        if (@event.IsActionPressed("quit"))
        {
            GetTree().Quit();
        }

        if (interactable != null)
        {
            if (@event.IsActionPressed("interact"))
            {
                // Вызывает реализацию Interact у текущего объекта
                interactable.Interact();
                // Переключает блокировку движения и обзора при чтении
                if (interactable is IReadable)
                {
                    if (isLocked) isLocked = false;
                    else isLocked = true;
                }

                // Разрешает подбор записки после закрытия окна чтения
                if (!isLocked && interactable is ICollectible item)
                {
                    // Сохраняет предмет, обновляет счётчик и вызывает последствия сбора
                    item.Collect(Inventory, GetNode<Label>("CanvasLayer/LabelItemsNumber"));
                    interactable = null;
                }
            }
            // Разрешает атаку при разблокированном управлении
            if (@event.IsActionPressed("attack") && !isLocked)
            {
                if (interactable is IDamageable d)
                {
                    // Передаёт урон цели через интерфейс IDamageable
                    d.ReceiveDamage(damage);
                }
            }
        }
    }
}
