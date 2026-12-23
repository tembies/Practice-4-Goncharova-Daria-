using Godot;
using System;

// Интерфейс объектов, текст которых можно прочитать
public interface IReadable : IInteractable
{
	// Открывает интерфейс чтения
	void Open() {}

	// Закрывает интерфейс чтения
	void Close() {}
}
