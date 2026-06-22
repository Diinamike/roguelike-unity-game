using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Визуальное представление одной клетки на мини-карте
/// </summary>
public class MinimapCellUI : MonoBehaviour
{
	private MinimapCell cellData;

	// UI элементы
	private Image roomImage;
	private Image topDoor;
	private Image bottomDoor;
	private Image leftDoor;
	private Image rightDoor;

	// Цвета
	private Color unexploredColor;
	private Color exploredColor;
	private Color currentRoomColor;
	private Color doorColor;

	/// <summary>
	/// Инициализация клетки
	/// </summary>
	public void Initialize(MinimapCell cell, float cellSize, float doorWidth)
	{
		cellData = cell;

		// Создаём основной квадрат комнаты
		GameObject roomObj = new GameObject("Room");
		roomObj.transform.SetParent(transform, false);
		roomImage = roomObj.AddComponent<Image>();

		RectTransform roomRect = roomObj.GetComponent<RectTransform>();
		roomRect.anchorMin = new Vector2(0.5f, 0.5f);
		roomRect.anchorMax = new Vector2(0.5f, 0.5f);
		roomRect.pivot = new Vector2(0.5f, 0.5f);
		roomRect.sizeDelta = new Vector2(cellSize * 0.8f, cellSize * 0.8f);
		roomRect.anchoredPosition = Vector2.zero;

		// Создаём двери (проходы)
		if (cell.hasTopDoor)
			topDoor = CreateDoor("TopDoor", new Vector2(0, cellSize * 0.4f), new Vector2(doorWidth, cellSize * 0.2f));

		if (cell.hasBottomDoor)
			bottomDoor = CreateDoor("BottomDoor", new Vector2(0, -cellSize * 0.4f), new Vector2(doorWidth, cellSize * 0.2f));

		if (cell.hasLeftDoor)
			leftDoor = CreateDoor("LeftDoor", new Vector2(-cellSize * 0.4f, 0), new Vector2(cellSize * 0.2f, doorWidth));

		if (cell.hasRightDoor)
			rightDoor = CreateDoor("RightDoor", new Vector2(cellSize * 0.4f, 0), new Vector2(cellSize * 0.2f, doorWidth));
	}

	/// <summary>
	/// Создание двери (прохода)
	/// </summary>
	private Image CreateDoor(string name, Vector2 position, Vector2 size)
	{
		GameObject doorObj = new GameObject(name);
		doorObj.transform.SetParent(transform, false);
		Image doorImage = doorObj.AddComponent<Image>();

		RectTransform doorRect = doorObj.GetComponent<RectTransform>();
		doorRect.anchorMin = new Vector2(0.5f, 0.5f);
		doorRect.anchorMax = new Vector2(0.5f, 0.5f);
		doorRect.pivot = new Vector2(0.5f, 0.5f);
		doorRect.sizeDelta = size;
		doorRect.anchoredPosition = position;

		return doorImage;
	}

	/// <summary>
	/// Установка цветов
	/// </summary>
	public void SetColors(Color unexplored, Color explored, Color current, Color door)
	{
		unexploredColor = unexplored;
		exploredColor = explored;
		currentRoomColor = current;
		doorColor = door;
	}

	/// <summary>
	/// Обновление визуала клетки
	/// </summary>
	public void UpdateVisual()
	{
		// 🔥 ДОБАВЛЯЕМ ПРОВЕРКИ НА NULL
		if (cellData == null) return;
		if (roomImage == null) return;

		// Определяем цвет комнаты
		Color roomColor;
		if (cellData.isCurrentRoom)
		{
			roomColor = currentRoomColor;
		}
		else if (cellData.isExplored)
		{
			roomColor = exploredColor;
		}
		else
		{
			roomColor = unexploredColor;
		}

		roomImage.color = roomColor;

		// Двери видны только если комната разведана
		bool showDoors = cellData.isExplored;

		// 🔥 ПРОВЕРКИ НА NULL ДЛЯ КАЖДОЙ ДВЕРИ
		if (topDoor != null && topDoor.gameObject != null)
		{
			topDoor.gameObject.SetActive(showDoors);
			if (showDoors)
				topDoor.color = doorColor;
		}

		if (bottomDoor != null && bottomDoor.gameObject != null)
		{
			bottomDoor.gameObject.SetActive(showDoors);
			if (showDoors)
				bottomDoor.color = doorColor;
		}

		if (leftDoor != null && leftDoor.gameObject != null)
		{
			leftDoor.gameObject.SetActive(showDoors);
			if (showDoors)
				leftDoor.color = doorColor;
		}

		if (rightDoor != null && rightDoor.gameObject != null)
		{
			rightDoor.gameObject.SetActive(showDoors);
			if (showDoors)
				rightDoor.color = doorColor;
		}
	}

	// 🔥 ДОБАВЛЯЕМ ОЧИСТКУ ПРИ УНИЧТОЖЕНИИ
	void OnDestroy()
	{
		cellData = null;
		roomImage = null;
		topDoor = null;
		bottomDoor = null;
		leftDoor = null;
		rightDoor = null;
	}
}