using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts.Player
{
	public class GameInput : MonoBehaviour
	{
		public static GameInput Instance { get; private set; }
		private PlayerInput playerInput;

		private void Awake()
		{
			Instance = this;
			playerInput = new PlayerInput();
			playerInput.Enable();
		}

		public Vector2 GetMovementVector()
		{
			Vector2 inputVector = playerInput.Player.Movement.ReadValue<Vector2>();
			return inputVector;
		}

		// ????????, ?????? ?? ?????? ????????
		public bool IsFireButtonPressed()
		{
			return playerInput.Player.Fire.IsPressed();
		}

		// ??? ?????????? ??????? (???? ???????????)
		public bool WasFireButtonPressedThisFrame()
		{
			return playerInput.Player.Fire.WasPressedThisFrame();
		}

		public static Vector3 GetMousePosition()
		{
			Vector3 mousePosition = Mouse.current.position.ReadValue();
			return mousePosition;
		}

		// ???????? ??????????? ?? ?????? ? ??????? ????
		public static Vector3 GetMouseWorldPosition()
		{
			Vector3 mouseScreenPos = Mouse.current.position.ReadValue();
			Ray ray = Camera.main.ScreenPointToRay(mouseScreenPos);

			// ??????? ????????? ?? ?????? ?????? (Y = 0 ??? Y ??????)
			Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

			if (groundPlane.Raycast(ray, out float distance))
			{
				return ray.GetPoint(distance);
			}

			return Vector3.zero;
		}
	}
}