using Godot;
using System;
using System.Data.Common;
using System.Threading.Tasks;

// Читаемая книга с отдельным текстом для каждого экземпляра
[GlobalClass]
public partial class Book : StaticBody3D, IReadable
{
	// Текст конкретного экземпляра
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

}
