using Godot;
using System;

// Дверь поддерживает взаимодействие и получение урона через интерфейсы
[GlobalClass]
public partial class Door : Node3D, IDamageable
{
	// Запас здоровья двери
	[Export]
	private float health = 50f;
	// Узел для воспроизведения анимаций двери
	[Export]
	private AnimationPlayer animationPlayer;
	// Хранит состояние двери (открыта или закрыта)
	private bool isOpen = false;

	// Переключает состояние двери и воспроизводит анимацию открытия
	public void Interact()
	{
		if (isOpen)
		{
			// Закрывает дверь обратным воспроизведением анимации
			animationPlayer.PlayBackwards("Open");
			isOpen = false;
		}
		else
		{
			animationPlayer.Play("Open");
			isOpen = true;
		}
	}

	// Уменьшает здоровье и запускает анимацию удара или уничтожения
	public void ReceiveDamage(float damage)
	{
		health -= damage;
		if (health <= 0)
		{
			Die();
		}
		else
		{
			animationPlayer.Play("Hit");

		}
	}

	// Запускает анимацию уничтожения двери
	public void Die()
	{
		animationPlayer.Play("Destroy");
	}
}
