using UnityEngine;

public class Door : MonoBehaviour
{
	public bool isOpen = true;

	private Collider doorCollider;
	public GameObject closedVisual;
	public GameObject openVisual;

	public Room connectedRoom;

	private bool isTeleporting = false;

	void Start()
	{
		doorCollider = GetComponent<Collider>();

		if (doorCollider != null)
		{
			doorCollider.isTrigger = true;
		}

		UpdateDoorState();
	}

	public void Open()
	{
		isOpen = true;
		UpdateDoorState();
	}

	public void Close()
	{
		isOpen = false;
		UpdateDoorState();
	}

	void UpdateDoorState()
	{
		if (closedVisual != null)
			closedVisual.SetActive(!isOpen);

		if (openVisual != null)
			openVisual.SetActive(isOpen);
	}

	void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && isOpen && !isTeleporting)
		{
			if (connectedRoom != null)
			{
				isTeleporting = true;

				if (FadeEffect.Instance != null)
				{
					FadeEffect.Instance.FadeOutAndIn(() => TeleportPlayer(other.transform));
				}
				else
				{
					TeleportPlayer(other.transform);
				}
			}
		}
	}

	void TeleportPlayer(Transform player)
	{
		Vector3 targetPos = connectedRoom.transform.position;
		targetPos.y = 0.5f;
		player.position = targetPos;

		// Активуємо кімнату, до якої телепортується гравець
		connectedRoom.ActivateRoom();

		Debug.Log("Player moved to room: " + connectedRoom.name);
		Invoke("ResetTeleport", 0.5f);
	}

	void ResetTeleport()
	{
		isTeleporting = false;
	}
}