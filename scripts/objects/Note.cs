using Godot;
using System;
using System.Data.Common;
using System.Threading.Tasks;

// Записка, которую можно прочитать и подобрать в инвентарь
[GlobalClass]
public partial class Note : StaticBody3D, IReadable, ICollectible
{
	// Текст записки
	[Export]
	private string Text;
	// Слой интерфейса чтения
	[Export]
	CanvasLayer canvasLayer;
	// Хранит состояние окна чтения
	private bool isOpen = false;

	// Скрывает окно при запуске и передаёт текст в RichTextLabel
	public override void _Ready()
	{
		if (canvasLayer != null)
		{
			canvasLayer.Visible = false;
			RichTextLabel label = canvasLayer.GetNode<RichTextLabel>("RichTextLabel");
			label.Text = Text;
		}
		else
		{
			GD.Print("CanvasLayer dead, not sugoi!!!");
		}
	}

	// Открывает или закрывает окно при взаимодействии
	public void Interact()
	{
		if (!isOpen)
		{
			Open();
		}
		else
		{
			Close();
		}
		isOpen = !isOpen;
	}

	// Показывает интерфейс с текстом
	public void Open()
	{
		canvasLayer.Visible = true;
	}

	// Скрывает интерфейс с текстом
	public void Close()
	{
		canvasLayer.Visible = false;
	}

	// Возвращает текст записки для сохранения в инвентаре
	public string ItemText => Text;

	// Удаляет записку со сцены после её подбора
	public void OnCollect()
	{
		QueueFree();
	}
}
