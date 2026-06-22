using UnityEngine;

public class CameraFollow : MonoBehaviour
{
	public Transform player;
	public Vector3 offset = new Vector3(0, 15, -5); // Высота и наклон камеры

	private Room currentRoom;

	void Start()
	{
		if (player == null)
		{
			player = GameObject.FindGameObjectWithTag("Player").transform;
		}
	}

	void LateUpdate()
	{
		// знаходимо кімнату, в якій знаходиться гравець
		Room playerRoom = GetPlayerRoom();

		if (playerRoom != null && playerRoom != currentRoom)
		{
			// ігрок перейшов у нову кімнату, деактивуємо стару і активуємо нову
			if (currentRoom != null)
			{
				currentRoom.DeactivateRoom();
			}

			currentRoom = playerRoom;
			currentRoom.ActivateRoom();

			// Моментально переміщаємо камеру до нової кімнати
			transform.position = currentRoom.transform.position + offset;

			if (MinimapManager.Instance != null)
			{
				MinimapManager.Instance.UpdateCurrentRoom(currentRoom);
			}
		}
	}

	Room GetPlayerRoom()
	{
		// знаходимо всі кімнати в сцені
		Room[] allRooms = FindObjectsOfType<Room>();

		float closestDistance = Mathf.Infinity;
		Room closestRoom = null;

		// шукаємо кімнату, яка найближча до гравця
		foreach (Room room in allRooms)
		{
			float distance = Vector3.Distance(player.position, room.transform.position);

			if (distance < closestDistance)
			{
				closestDistance = distance;
				closestRoom = room;
			}
		}

		return closestRoom;
	}
}