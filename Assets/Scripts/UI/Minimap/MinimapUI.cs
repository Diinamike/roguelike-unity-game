using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// ????????? ????-????? ? UI
/// </summary>
public class MinimapUI : MonoBehaviour
{
	public static MinimapUI Instance { get; private set; }

	[Header("UI References")]
	[SerializeField] private RectTransform minimapContainer; // ????????? ??? ??????
	[SerializeField] private GameObject cellPrefab;          // ?????? ??????

	[Header("Visual Settings")]
	[SerializeField] private float cellSize = 40f;           // ?????? ?????? ? ????????
	[SerializeField] private float doorWidth = 8f;           // ?????? ???????

	[Header("Colors")]
	[SerializeField] private Color unexploredColor = new Color(0.2f, 0.2f, 0.2f, 0.5f);
	[SerializeField] private Color exploredColor = new Color(0.6f, 0.6f, 0.6f, 1f);
	[SerializeField] private Color currentRoomColor = new Color(0.2f, 0.8f, 0.2f, 1f);
	[SerializeField] private Color doorColor = Color.white;

	private Dictionary<Vector2Int, MinimapCellUI> cellUIs = new Dictionary<Vector2Int, MinimapCellUI>();

	void Awake()
	{
		Debug.Log("=== MinimapUI Awake START ===");
		Debug.Log($"This GameObject: {gameObject.name}");
		Debug.Log($"minimapContainer field value: {(minimapContainer != null ? minimapContainer.name : "NULL")}");

		if (Instance == null)
		{
			Instance = this;
			Debug.Log("MinimapUI Instance set");

			// Проверяем контейнер
			if (minimapContainer == null)
			{
				Debug.LogError("MinimapContainer is NULL in MinimapUI!");

				// Пытаемся найти
				Transform found = transform.Find("MinimapContainer");
				if (found != null)
				{
					minimapContainer = found.GetComponent<RectTransform>();
					Debug.Log("Found MinimapContainer as child!");
				}
				else
				{
					// Проверяем есть ли вообще дочерние объекты
					Debug.Log($"Children count: {transform.childCount}");
					for (int i = 0; i < transform.childCount; i++)
					{
						Debug.Log($"Child {i}: {transform.GetChild(i).name}");
					}
				}
			}
			else
			{
				Debug.Log($"MinimapContainer OK: {minimapContainer.name}");
			}

			// Защита Canvas
			Canvas canvas = GetComponentInParent<Canvas>();
			if (canvas != null)
			{
				DontDestroyOnLoad(canvas.gameObject);
				Debug.Log("Canvas protected from destroy");
			}
			else
			{
				Debug.LogWarning("Canvas not found in parents!");
			}
		}
		else
		{
			Debug.Log("MinimapUI duplicate found, destroying");
			Destroy(gameObject);
		}

		Debug.Log("=== MinimapUI Awake END ===");
	}

	/// <summary>
	/// Создаёт правильный UI префаб программно
	/// </summary>
	private GameObject CreateUICellPrefab()
	{
		GameObject prefab = new GameObject("MinimapCellPrefab");
		prefab.AddComponent<RectTransform>();
		prefab.AddComponent<CanvasRenderer>();
		return prefab;
	}

	/// <summary>
	/// Создание UI элементов карты
	/// </summary>
	public void CreateMinimapUI()
	{
		if (MinimapManager.Instance == null) return;

		// 🔥 ПРАВИЛЬНАЯ ОЧИСТКА СТАРЫХ ЭЛЕМЕНТОВ
		if (minimapContainer != null)
		{
			// Удаляем все дочерние объекты
			foreach (Transform child in minimapContainer)
			{
				Destroy(child.gameObject);
			}
		}

		// 🔥 ОЧИЩАЕМ СЛОВАРЬ
		cellUIs.Clear();

		Dictionary<Vector2Int, MinimapCell> cells = MinimapManager.Instance.GetMinimapCells();

		if (cells == null || cells.Count == 0)
		{
			Debug.LogWarning("No minimap cells to display!");
			return;
		}

		// Находим границы карты для центрирования
		Vector2Int min = new Vector2Int(int.MaxValue, int.MaxValue);
		Vector2Int max = new Vector2Int(int.MinValue, int.MinValue);

		foreach (Vector2Int pos in cells.Keys)
		{
			min.x = Mathf.Min(min.x, pos.x);
			min.y = Mathf.Min(min.y, pos.y);
			max.x = Mathf.Max(max.x, pos.x);
			max.y = Mathf.Max(max.y, pos.y);
		}

		Vector2 offset = new Vector2(
			-(min.x + max.x) * cellSize * 0.5f,
			-(min.y + max.y) * cellSize * 0.5f
		);

		// Создаём UI клетки
		foreach (var kvp in cells)
		{
			Vector2Int gridPos = kvp.Key;
			MinimapCell cell = kvp.Value;

			GameObject cellObj = Instantiate(cellPrefab, minimapContainer);

			// 🔥 ПРОВЕРЯЕМ СОЗДАНИЕ
			if (cellObj == null)
			{
				Debug.LogError("Failed to instantiate cell prefab!");
				continue;
			}

			RectTransform rectTransform = cellObj.GetComponent<RectTransform>();
			if (rectTransform == null)
			{
				rectTransform = cellObj.AddComponent<RectTransform>();
			}

			// Позиционирование (Y инвертирован для UI)
			Vector2 uiPosition = new Vector2(
				gridPos.x * cellSize + offset.x,
				gridPos.y * cellSize + offset.y
			);
			rectTransform.anchoredPosition = uiPosition;
			rectTransform.sizeDelta = new Vector2(cellSize, cellSize);

			// Создаём компонент UI клетки
			MinimapCellUI cellUI = cellObj.GetComponent<MinimapCellUI>();
			if (cellUI == null)
			{
				cellUI = cellObj.AddComponent<MinimapCellUI>();
			}

			cellUI.Initialize(cell, cellSize, doorWidth);
			cellUI.SetColors(unexploredColor, exploredColor, currentRoomColor, doorColor);

			cellUIs.Add(gridPos, cellUI);
		}

		UpdateMinimap();
	}

	/// <summary>
	/// Обновление визуала карты
	/// </summary>
	public void UpdateMinimap()
	{
		// 🔥 ДОБАВЛЯЕМ ПРОВЕРКУ
		if (cellUIs == null || cellUIs.Count == 0)
			return;

		foreach (var cellUI in cellUIs.Values)
		{
			// 🔥 ПРОВЕРЯЕМ ЧТО ОБЪЕКТ НЕ УНИЧТОЖЕН
			if (cellUI != null && cellUI.gameObject != null)
			{
				cellUI.UpdateVisual();
			}
		}
	}

	void OnDestroy()
	{
		// Очищаем при уничтожении компонента
		if (cellUIs != null)
		{
			cellUIs.Clear();
		}
	}
}