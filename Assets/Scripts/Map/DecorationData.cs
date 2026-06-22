using UnityEngine;

[CreateAssetMenu(fileName = "DecorationData", menuName = "Level/Decoration Data")]
public class DecorationData : ScriptableObject
{
	[Header("Prefab Settings")]
	public GameObject prefab;

	[Header("Spawn Settings")]
	[Range(0f, 1f)]
	public float spawnChance = 0.5f; // Вірогідність появи декорації (0 = ніколи, 1 = завжди)

	[Range(0, 20)]
	public int minCount = 1; // Мінімальна кількість декорацій, які можуть з'явитися в кімнаті

	[Range(0, 20)]
	public int maxCount = 5; // Максимальна кількість декорацій, які можуть з'явитися в кімнаті

	[Range(0, 20)]
	public float spawnHeight = 0.12f;

	[Header("Placement Rules")]
	public float minDistanceFromWalls = 1.5f; // відстань від стін кімнати
	public float minDistanceFromDoors = 2.5f; // відстань від дверей кімнати
	public float minDistanceFromEnemies = 2f; // відстань від ворогів
	public float minDistanceBetweenDecorations = 1f; // Між декораціями

	[Header("Size (для расчёта коллизий)")]
	public float radius = 0.5f; // Радіус декорації для перевірки колізій з іншими об'єктами
}