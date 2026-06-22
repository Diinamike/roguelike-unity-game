using UnityEngine;

/// <summary>
/// Данные об одной комнате на мини-карте
/// </summary>
public class MinimapCell
{
	public Vector2Int gridPosition;  // Позиция на сетке
	public Room room;                // Ссылка на комнату
	public bool isExplored;          // Разведана ли комната
	public bool isCurrentRoom;       // Текущая комната игрока

	// Соседние комнаты (для отрисовки проходов)
	public bool hasTopDoor;
	public bool hasBottomDoor;
	public bool hasLeftDoor;
	public bool hasRightDoor;

	public MinimapCell(Vector2Int pos, Room room)
	{
		this.gridPosition = pos;
		this.room = room;
		this.isExplored = false;
		this.isCurrentRoom = false;
	}
}