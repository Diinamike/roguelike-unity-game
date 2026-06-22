using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Управляет данными мини-карты и синхронизацией с игрой
/// </summary>
public class MinimapManager : MonoBehaviour
{
	public static MinimapManager Instance { get; private set; }

	[Header("Settings")]
	[SerializeField] private float roomWidth = 20f;
	[SerializeField] private float roomHeight = 12f;

	private Dictionary<Vector2Int, MinimapCell> minimapCells = new Dictionary<Vector2Int, MinimapCell>();
	private MinimapCell currentCell;

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
			DontDestroyOnLoad(gameObject); // 🔥 Защита от уничтожения
			Debug.Log("MinimapManager Awake - Protected from destroy");
		}
		else
		{
			Destroy(gameObject);
		}
	}

	/// <summary>
	/// Инициализация карты после генерации уровня
	/// </summary>
	public void InitializeMinimap(List<Room> rooms, List<Vector2Int> roomPositions)
	{
		minimapCells.Clear();

		// Создаём клетки для всех комнат
		for (int i = 0; i < rooms.Count; i++)
		{
			Vector2Int gridPos = roomPositions[i];
			MinimapCell cell = new MinimapCell(gridPos, rooms[i]);

			// Определяем наличие дверей
			cell.hasTopDoor = roomPositions.Contains(gridPos + Vector2Int.up);
			cell.hasBottomDoor = roomPositions.Contains(gridPos + Vector2Int.down);
			cell.hasLeftDoor = roomPositions.Contains(gridPos + Vector2Int.left);
			cell.hasRightDoor = roomPositions.Contains(gridPos + Vector2Int.right);

			minimapCells.Add(gridPos, cell);
		}

		Debug.Log($"Minimap initialized with {minimapCells.Count} rooms");
	}

	/// <summary>
	/// Обновление текущей комнаты игрока
	/// </summary>
	public void UpdateCurrentRoom(Room room)
	{
		if (room == null) return;

		// 🔥 ПРОВЕРЯЕМ ЧТО СЛОВАРЬ ИНИЦИАЛИЗИРОВАН
		if (minimapCells == null || minimapCells.Count == 0)
		{
			Debug.LogWarning("Minimap cells not initialized!");
			return;
		}

		// Сбрасываем предыдущую текущую комнату
		if (currentCell != null)
		{
			currentCell.isCurrentRoom = false;
		}

		// Находим клетку по комнате
		Vector2Int gridPos = GetGridPositionFromRoom(room);

		if (minimapCells.TryGetValue(gridPos, out MinimapCell cell))
		{
			cell.isCurrentRoom = true;
			cell.isExplored = true;
			currentCell = cell;

			// Уведомляем UI об обновлении
			if (MinimapUI.Instance != null)
			{
				MinimapUI.Instance.UpdateMinimap();
			}
		}
		else
		{
			Debug.LogWarning($"Room at position {gridPos} not found in minimap!");
		}
	}

	/// <summary>
	/// Получить позицию на сетке по комнате
	/// </summary>
	private Vector2Int GetGridPositionFromRoom(Room room)
	{
		Vector3 worldPos = room.transform.position;
		int gridX = Mathf.RoundToInt(worldPos.x / roomWidth);
		int gridY = Mathf.RoundToInt(worldPos.z / roomHeight);

		return new Vector2Int(gridX, gridY);
	}

	/// <summary>
	/// Получить все клетки карты
	/// </summary>
	public Dictionary<Vector2Int, MinimapCell> GetMinimapCells()
	{
		return minimapCells;
	}

	/// <summary>
	/// Получить текущую клетку
	/// </summary>
	public MinimapCell GetCurrentCell()
	{
		return currentCell;
	}
}