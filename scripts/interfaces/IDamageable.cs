using Godot;
using System;

// Интерфейс объектов, которые могут получать урон и уничтожаться
public interface IDamageable : IInteractable
{
	// Получает урон
	void ReceiveDamage(float damage) {}

	// Определяет последствия смерти (здоровье <= 0)
	void Die() {}
}
