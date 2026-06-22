using UnityEngine;
using System.Collections.Generic;

public class DecorationSpawner : MonoBehaviour
{
	[Header("Decoration Types")]
	[SerializeField] private List<DecorationData> decorationTypes = new List<DecorationData>();

	[Header("Room Bounds")]
	[SerializeField] private Vector2 roomSize = new Vector2(18f, 10f);

	private List<GameObject> spawnedDecorations = new List<GameObject>();
	private Room room;

	void Awake()
	{
		room = GetComponent<Room>();
	}

	/// <summary>
	/// Генерує декорації в кімнаті, враховуючи правила розміщення та відстані
	/// </summary>
	public void SpawnDecorations()
	{
		if (decorationTypes.Count == 0)
		{
			Debug.LogWarning($"{room.gameObject.name}: No decoration types assigned!");
			return;
		}

		// збираємо всі зайняті позиції (вороги + двері)
		List<Vector3> occupiedPositions = GetOccupiedPositions();

		// генеруємо декорації для кожного типу
		foreach (DecorationData data in decorationTypes)
		{
			if (Random.value > data.spawnChance)
				continue; // не спавнимо цей тип декорації

			int count = Random.Range(data.minCount, data.maxCount + 1);
			SpawnDecorationType(data, count, occupiedPositions);
		}

		Debug.Log($"{room.gameObject.name} spawned {spawnedDecorations.Count} decorations");
	}

	/// <summary>
	/// збирає всі позиції, які вже зайняті ворогами та дверима, щоб уникнути колізій при спавні декорацій
	/// </summary>
	private List<Vector3> GetOccupiedPositions()
	{
		List<Vector3> positions = new List<Vector3>();

		// Додаємо позиції ворогів
		foreach (GameObject enemy in room.enemies)
		{
			if (enemy != null)
			{
				positions.Add(enemy.transform.position);
			}
		}

		// Додаємо позиції дверей
		if (room.doorTop != null) positions.Add(room.doorTop.position);
		if (room.doorBottom != null) positions.Add(room.doorBottom.position);
		if (room.doorLeft != null) positions.Add(room.doorLeft.position);
		if (room.doorRight != null) positions.Add(room.doorRight.position);

		return positions;
	}

	/// <summary>
	/// Спавнить декорації певного типу, враховуючи правила розміщення та відстані
	/// </summary>
	private void SpawnDecorationType(DecorationData data, int count, List<Vector3> occupiedPositions)
	{
		int maxAttempts = 50;

		for (int i = 0; i < count; i++)
		{
			Vector3 spawnPosition;
			bool validPosition = false;
			int attempts = 0;

			while (!validPosition && attempts < maxAttempts)
			{
				attempts++;
				spawnPosition = GetRandomPositionInRoom(data);

				if (IsValidPosition(spawnPosition, data, occupiedPositions))
				{
					GameObject decoration = Instantiate(data.prefab, spawnPosition, GetRandomRotation());
					decoration.transform.parent = transform;
					spawnedDecorations.Add(decoration);

					occupiedPositions.Add(spawnPosition);

					validPosition = true;
				}
			}

			if (!validPosition)
			{
				Debug.LogWarning($"Failed to spawn {data.prefab.name} after {maxAttempts} attempts");
			}
		}
	}

	/// <summary>
	/// Генерує випадкову позицію в межах кімнати, враховуючи розмір кімнати та висоту спавну
	/// </summary>
	private Vector3 GetRandomPositionInRoom(DecorationData data)
	{
		float randomX = Random.Range(-roomSize.x / 2, roomSize.x / 2);
		float randomZ = Random.Range(-roomSize.y / 2, roomSize.y / 2);

		// Y береться з даних декорації (spawnHeight), щоб декорації могли мати різну висоту
		return transform.position + new Vector3(randomX, data.spawnHeight, randomZ);
	}

	/// <summary>
	/// Перевіряє, чи є позиція валідною для спавну декорації, враховуючи відстані від стін, дверей, ворогів та інших декорацій
	/// </summary>
	private bool IsValidPosition(Vector3 position, DecorationData data, List<Vector3> occupiedPositions)
	{
		// 1. Перевірка відстані від стін кімнати
		if (!IsWithinRoomBounds(position, data.minDistanceFromWalls))
			return false;

		// 2. Перевірка відстані від дверей кімнати
		if (!IsFarEnoughFromDoors(position, data.minDistanceFromDoors))
			return false;

		// 3. Перевірка відстані від ворогів
		if (!IsFarEnoughFromEnemies(position, data.minDistanceFromEnemies))
			return false;

		// 4. Перевірка відстані від інших декорацій
		if (!IsFarEnoughFromOccupied(position, occupiedPositions, data.minDistanceBetweenDecorations))
			return false;

		return true;
	}

	/// <summary>
	/// Перевіряє, чи знаходиться позиція всередині меж кімнати з урахуванням відступу (margin)
	/// </summary>
	private bool IsWithinRoomBounds(Vector3 position, float margin)
	{
		Vector3 localPos = position - transform.position;

		float halfWidth = (roomSize.x / 2) - margin;
		float halfHeight = (roomSize.y / 2) - margin;

		return Mathf.Abs(localPos.x) <= halfWidth && Mathf.Abs(localPos.z) <= halfHeight;
	}

	/// <summary>
	/// Перевіряє, чи знаходиться позиція на достатній відстані від дверей кімнати
	/// </summary>
	private bool IsFarEnoughFromDoors(Vector3 position, float minDistance)
	{
		Transform[] doors = { room.doorTop, room.doorBottom, room.doorLeft, room.doorRight };

		foreach (Transform door in doors)
		{
			if (door != null)
			{
				float distance = Vector3.Distance(position, door.position);
				if (distance < minDistance)
					return false;
			}
		}

		return true;
	}

	/// <summary>
	/// Перевіряє, чи знаходиться позиція на достатній відстані від ворогів
	/// </summary>
	private bool IsFarEnoughFromEnemies(Vector3 position, float minDistance)
	{
		foreach (GameObject enemy in room.enemies)
		{
			if (enemy != null)
			{
				float distance = Vector3.Distance(position, enemy.transform.position);
				if (distance < minDistance)
					return false;
			}
		}

		return true;
	}

	/// <summary>
	/// Перевіряє, чи знаходиться позиція на достатній відстані від уже зайнятих позицій
	/// </summary>
	private bool IsFarEnoughFromOccupied(Vector3 position, List<Vector3> occupiedPositions, float minDistance)
	{
		foreach (Vector3 occupied in occupiedPositions)
		{
			float distance = Vector3.Distance(position, occupied);
			if (distance < minDistance)
				return false;
		}

		return true;
	}

	/// <summary>
	/// випадкова ротація для декорацій, щоб вони не виглядали однаково
	/// </summary>
	private Quaternion GetRandomRotation()
	{
		return Quaternion.Euler(0, Random.Range(0f, 360f), 0);
	}

	/// <summary>
	/// Очистка спавнених декорацій у кімнаті (видаляє всі об'єкти, які були створені)
	/// </summary>
	public void ClearDecorations()
	{
		foreach (GameObject decoration in spawnedDecorations)
		{
			if (decoration != null)
				Destroy(decoration);
		}
		spawnedDecorations.Clear();
	}
}