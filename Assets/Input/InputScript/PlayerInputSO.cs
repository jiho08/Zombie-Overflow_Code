using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Input.InputScript
{
    [CreateAssetMenu(fileName = "PlayerInputSO", menuName = "SO/Input/PlayerInput", order = 0)]
    public class PlayerInputSO : ScriptableObject, Controls.IPlayerActions
    {
        private Controls _controls;
        public Vector2 MoveInput { get; private set; }
        public Vector2 LastMoveInput { get; private set; }

        private Vector3 _screenMouseInput;
        private Vector3 _lookInput;

        public Action OnDodgePressed;
        public Action OnShootPressed;
        public Action<bool> OnSkillPressed;
        public Action OnReloadPressed;

        private Camera _mainCamera;

        private Plane _lookPlane;

        private void OnEnable()
        {
            if (_controls == null)
            {
                _controls = new Controls();
                _controls.Player.SetCallbacks(this);
            }

            _controls.Player.Enable();

            _mainCamera = Camera.main;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene arg0, LoadSceneMode arg1)
        {
            _mainCamera = Camera.main;
        }

        private void OnDisable()
        {
            _controls.Disable();
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
        
        public void ToggleInput(bool isEnabled)
        {
            if (isEnabled)
            {
                _controls.Player.Enable();
            }
            else
            {
                _controls.Player.Disable();
            }
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            MoveInput = context.ReadValue<Vector2>();

            if (MoveInput != Vector2.zero)
            {
                LastMoveInput = MoveInput;
            }
        }

        public void OnLook(InputAction.CallbackContext context)
        {
            _screenMouseInput = context.ReadValue<Vector2>();
        }

        public void OnShoot(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnShootPressed?.Invoke();
            }
        }

        public void OnSkill(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnSkillPressed?.Invoke(true);
            }
            else if (context.canceled)
            {
                OnSkillPressed?.Invoke(false);
            }
        }

        public void OnReload(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnReloadPressed?.Invoke();
            }
        }

        public void OnDodge(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnDodgePressed?.Invoke();
            }
        }

        public void SetPlaneHeight(float height)
        {
            _lookPlane = new Plane(Vector3.up, new Vector3(0, height, 0));
        }

        public Vector3 GetLookInput()
        {
            var ray = _mainCamera.ScreenPointToRay(_screenMouseInput);
            if (_lookPlane.Raycast(ray, out float distance))
            {
                var hitPoint = ray.GetPoint(distance);
                _lookInput = hitPoint;
            }

            return _lookInput;
        }

        public bool GetLookInput(LayerMask layer, out Vector3 hitPoint, out Collider hitCollider)
        {
            var ray = _mainCamera.ScreenPointToRay(_screenMouseInput);
            var distance = _mainCamera.farClipPlane;
            if (Physics.Raycast(ray, out RaycastHit hitInfo, distance, layer))
            {
                hitPoint = hitInfo.point;
                hitCollider = hitInfo.collider;
                return true;
            }

            hitPoint = Vector3.zero;
            hitCollider = null;
            return false;
        }

        public Vector3 GetDirectionBasedOnCamera(Vector2 input)
        {
            if (_mainCamera == null) return Vector3.zero;
            var forward = _mainCamera.transform.forward;
            var right = _mainCamera.transform.right;

            forward.y = 0;
            right.y = 0;

            return (forward * input.y + right * input.x).normalized;
        }
    }
}