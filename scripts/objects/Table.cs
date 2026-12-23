using Godot;
using System;
using System.ComponentModel;

// Разрушаемый стол, реализующий IDamageable
[GlobalClass]
public partial class Table : StaticBody3D, IDamageable
{
	// Запас здоровья стола
	[Export]
	private float health = 10f;
	// Узел для воспроизведения анимаций стола
	[Export]
	AnimationPlayer animationPlayer;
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
	// Запускает анимацию уничтожения объекта
	public void Die()
	{
		animationPlayer.Play("Destroy");
	}
}
	
