using UnityEngine;
using System.Collections.Generic;

public class LevelGenerator : MonoBehaviour
{
	public static LevelGenerator Instance { get; private set; }

	public GameObject roomPrefab;
	public GameObject doorPrefab;

	[Header("Enemy Settings")]
	public GameObject meleeEnemyPrefab;

	[Header("Level Settings")]
	public int numberOfRooms = 10;
	public float roomWidth = 20f;
	public float roomHeight = 12f;

	private List<Room> rooms = new List<Room>();
	private List<Vector2Int> roomPositions = new List<Vector2Int>();

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
		else
		{
			Destroy(gameObject);
		}
	}

	void Start()
	{
		GenerateLevel();

		if (MinimapManager.Instance != null)
		{
			MinimapManager.Instance.InitializeMinimap(rooms, roomPositions);
		}

		if (MinimapUI.Instance != null)
		{
			MinimapUI.Instance.CreateMinimapUI();
		}
	}

	void GenerateLevel()
	{
		Vector2Int startPos = Vector2Int.zero;
		roomPositions.Add(startPos);
		CreateRoom(startPos);

		for (int i = 1; i < numberOfRooms; i++)
		{
			Vector2Int newRoomPos = GetRandomAdjacentPosition();
			if (newRoomPos != Vector2Int.zero)
			{
				roomPositions.Add(newRoomPos);
				CreateRoom(newRoomPos);
			}
		}

		CreateDoorsBetweenRooms();

		// Все комнаты изначально на слое OtherRooms
		foreach (Room room in rooms)
		{
			room.DeactivateRoom();
		}
	}

	Vector2Int GetRandomAdjacentPosition()
	{
		Vector2Int basePos = roomPositions[Random.Range(0, roomPositions.Count)];
		Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
		List<Vector2Int> availablePositions = new List<Vector2Int>();

		foreach (Vector2Int dir in directions)
		{
			Vector2Int newPos = basePos + dir;
			if (!roomPositions.Contains(newPos))
			{
				availablePositions.Add(newPos);
			}
		}

		if (availablePositions.Count > 0)
		{
			return availablePositions[Random.Range(0, availablePositions.Count)];
		}
		return Vector2Int.zero;
	}

	void CreateRoom(Vector2Int gridPos)
	{
		Vector3 worldPos = new Vector3(gridPos.x * roomWidth, 0, gridPos.y * roomHeight);
		GameObject roomObj = Instantiate(roomPrefab, worldPos, Quaternion.identity);
		roomObj.name = "Room_" + gridPos.x + "_" + gridPos.y;
		Room room = roomObj.GetComponent<Room>();
		rooms.Add(room);
	}

	void CreateDoorsBetweenRooms()
	{
		foreach (Vector2Int pos in roomPositions)
		{
			Room currentRoom = GetRoomAtPosition(pos);
			if (roomPositions.Contains(pos + Vector2Int.up))
			{
				Room neighborRoom = GetRoomAtPosition(pos + Vector2Int.up);
				CreateDoor(currentRoom, currentRoom.doorTop, neighborRoom);
			}
			if (roomPositions.Contains(pos + Vector2Int.down))
			{
				Room neighborRoom = GetRoomAtPosition(pos + Vector2Int.down);
				CreateDoor(currentRoom, currentRoom.doorBottom, neighborRoom);
			}
			if (roomPositions.Contains(pos + Vector2Int.right))
			{
				Room neighborRoom = GetRoomAtPosition(pos + Vector2Int.right);
				CreateDoor(currentRoom, currentRoom.doorRight, neighborRoom);
			}
			if (roomPositions.Contains(pos + Vector2Int.left))
			{
				Room neighborRoom = GetRoomAtPosition(pos + Vector2Int.left);
				CreateDoor(currentRoom, currentRoom.doorLeft, neighborRoom);
			}
		}
	}

	void CreateDoor(Room room, Transform doorPoint, Room connectedRoom)
	{
		if (doorPoint == null) return;
		GameObject doorObj = Instantiate(doorPrefab, doorPoint.position, doorPoint.rotation);
		doorObj.transform.parent = room.transform;
		Door door = doorObj.GetComponent<Door>();
		door.connectedRoom = connectedRoom;
		room.doors.Add(door);
	}

	Room GetRoomAtPosition(Vector2Int gridPos)
	{
		Vector3 worldPos = new Vector3(gridPos.x * roomWidth, 0, gridPos.y * roomHeight);
		foreach (Room room in rooms)
		{
			if (Vector3.Distance(room.transform.position, worldPos) < 0.1f)
			{
				return room;
			}
		}
		return null;
	}

	// Метод для получения префаба врага (пока один тип)
	public GameObject GetEnemyPrefab()
	{
		return meleeEnemyPrefab;
	}
}