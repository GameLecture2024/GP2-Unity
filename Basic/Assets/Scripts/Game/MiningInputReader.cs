using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MiningGame
{
    public class MiningInputReader : MonoBehaviour
    {
        private InputAction _pointAction;
        private InputAction _clickAction;

        public Vector2 ScreenPosition { get; private set; }
        public event Action<Vector2> OnLeftClick;

        private void Awake()
        {
            _pointAction = new InputAction("Point", InputActionType.Value, "<Pointer>/position");
            _clickAction = new InputAction("Click", InputActionType.Button, "<Mouse>/leftButton");

            _pointAction.performed += ctx => ScreenPosition = ctx.ReadValue<Vector2>();
            _clickAction.performed += ctx => OnLeftClick?.Invoke(ScreenPosition);
        }

        private void OnEnable()
        {
            _pointAction?.Enable();
            _clickAction?.Enable();
        }

        private void OnDisable()
        {
            _pointAction?.Disable();
            _clickAction?.Disable();
        }

        private void OnDestroy()
        {
            _pointAction?.Dispose();
            _clickAction?.Dispose();
        }
    }
}
