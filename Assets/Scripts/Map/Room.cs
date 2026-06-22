using UnityEngine;
using System.Collections.Generic;

public class Room : MonoBehaviour
{
	public Transform doorTop;
	public Transform doorBottom;
	public Transform doorLeft;
	public Transform doorRight;

	[Header("Enemy Spawning")]
	[SerializeField] private Vector2 roomSize = new Vector2(18f, 10f);
	[SerializeField] private int minEnemies = 1;
	[SerializeField] private int maxEnemies = 5;
	[SerializeField] private float minDistanceBetweenEnemies = 2f;
	[SerializeField] private float minDistanceFromPlayer = 3f;

	public List<GameObject> enemies = new List<GameObject>();
	public List<Door> doors = new List<Door>();

	private bool isCleared = false;
	private bool enemiesSpawned = false;
	public bool isActive = false;

	private DecorationSpawner decorationSpawner;

	void Awake()
	{
		decorationSpawner = GetComponent<DecorationSpawner>();
	}

	void Update()
	{
		// Проверяем только если комната еще не зачищена и враги были заспавнены
		if (!isCleared && enemiesSpawned)
		{
			CheckIfRoomCleared();
		}
	}

	void CheckIfRoomCleared()
	{
		// Удаляем null ссылки (уничтоженные объекты)
		enemies.RemoveAll(enemy => enemy == null);

		// Подсчитываем живых врагов
		int aliveEnemies = 0;
		foreach (GameObject enemyObj in enemies)
		{
			if (enemyObj != null)
			{
				var enemy = enemyObj.GetComponent<Assets.Scripts.Enemy.Enemy>();
				if (enemy != null && !enemy.IsDead())
				{
					aliveEnemies++;
				}
			}
		}

		// Если живых врагов нет - зачищаем комнату
		if (aliveEnemies == 0)
		{
			RoomCleared();
		}
	}

	void RoomCleared()
	{
		if (isCleared) return; // Защита от повторного вызова

		isCleared = true;

		// Открываем все двери
		foreach (Door door in doors)
		{
			door.Open();
		}

		Debug.Log($"{gameObject.name} cleared! All doors opened!");
	}

	public void CloseDoors()
	{
		foreach (Door door in doors)
		{
			door.Close();
		}
	}

	public void ActivateRoom()
	{
		isActive = true;
		SetLayerRecursively(gameObject, LayerMask.NameToLayer("CurrentRoom"));

		// Спавним врагов только если они еще не были заспавнены
		if (!enemiesSpawned && !isCleared)
		{
			SpawnEnemies();
		}

		// Если есть живые враги и комната не зачищена - закрываем двери
		if (!isCleared && HasAliveEnemies())
		{
			CloseDoors();
		}
	}

	public void DeactivateRoom()
	{
		isActive = false;
		SetLayerRecursively(gameObject, LayerMask.NameToLayer("OtherRooms"));
	}

	// Проверяем, есть ли живые враги
	private bool HasAliveEnemies()
	{
		foreach (GameObject enemyObj in enemies)
		{
			if (enemyObj != null)
			{
				var enemy = enemyObj.GetComponent<Assets.Scripts.Enemy.Enemy>();
				if (enemy != null && !enemy.IsDead())
				{
					return true;
				}
			}
		}
		return false;
	}

	public void SpawnEnemies()
	{
		if (enemiesSpawned)
			return;

		enemiesSpawned = true;

		GameObject enemyPrefab = LevelGenerator.Instance.GetEnemyPrefab();
		if (enemyPrefab == null)
		{
			Debug.LogWarning("Enemy prefab not found!");
			return;
		}

		int enemiesToSpawn = Random.Range(minEnemies, maxEnemies + 1);

		Vector3 playerPos = Vector3.zero;
		bool hasPlayer = false;
		if (Assets.Scripts.Player.Player.Instance != null)
		{
			playerPos = Assets.Scripts.Player.Player.Instance.transform.position;
			hasPlayer = true;
		}

		List<Vector3> spawnedPositions = new List<Vector3>();
		int attempts = 0;
		int maxAttempts = 50;

		for (int i = 0; i < enemiesToSpawn; i++)
		{
			Vector3 spawnPosition = Vector3.zero;
			bool validPositionFound = false;

			while (!validPositionFound && attempts < maxAttempts)
			{
				attempts++;

				float randomX = Random.Range(-roomSize.x / 2, roomSize.x / 2);
				float randomZ = Random.Range(-roomSize.y / 2, roomSize.y / 2);
				spawnPosition = transform.position + new Vector3(randomX, 0.37f, randomZ);

				if (hasPlayer && Vector3.Distance(spawnPosition, playerPos) < minDistanceFromPlayer)
				{
					continue;
				}

				bool tooCloseToOthers = false;
				foreach (Vector3 existingPos in spawnedPositions)
				{
					if (Vector3.Distance(spawnPosition, existingPos) < minDistanceBetweenEnemies)
					{
						tooCloseToOthers = true;
						break;
					}
				}

				if (!tooCloseToOthers)
				{
					validPositionFound = true;
				}
			}

			if (validPositionFound)
			{
				GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
				enemy.transform.parent = transform;
				enemies.Add(enemy);
				spawnedPositions.Add(spawnPosition);
			}

			attempts = 0;
		}

		Debug.Log($"{gameObject.name} spawned {enemies.Count} enemies");

		if (decorationSpawner != null)
		{
			decorationSpawner.SpawnDecorations();
		}
	}

	void SetLayerRecursively(GameObject obj, int layer)
	{
		obj.layer = layer;
		foreach (Transform child in obj.transform)
		{
			SetLayerRecursively(child.gameObject, layer);
		}
	}

	public bool IsCleared() => isCleared;
	public bool EnemiesSpawned() => enemiesSpawned;

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireCube(transform.position, new Vector3(roomSize.x, 0.1f, roomSize.y));
	}
}