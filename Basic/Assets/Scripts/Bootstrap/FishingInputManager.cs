using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FishingClicker
{
    public class FishingInputManager : MonoBehaviour
    {
        public static FishingInputManager Instance { get; private set; }

        public event Action OnLeftClickPerformed;

        private InputAction _leftClickAction;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            _leftClickAction = new InputAction(
                name: "FishLeftClick",
                type: InputActionType.Button,
                binding: "<Mouse>/leftButton"
            );
            _leftClickAction.performed += HandleLeftClick;
        }

        private void OnEnable()
        {
            _leftClickAction?.Enable();
        }

        private void OnDisable()
        {
            _leftClickAction?.Disable();
        }

        private void OnDestroy()
        {
            if (_leftClickAction != null)
            {
                _leftClickAction.performed -= HandleLeftClick;
                _leftClickAction.Dispose();
            }
        }

        private void HandleLeftClick(InputAction.CallbackContext ctx)
        {
            OnLeftClickPerformed?.Invoke();
        }
    }
}
