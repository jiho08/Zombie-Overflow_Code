using System;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "UIInputSO", menuName = "SO/Input/UIInput", order = 0)]
public class UIInputSO : ScriptableObject, Controls.IUIActions
{
    private Controls _controls;

    public Action OnEscapePressed;

    private void OnEnable()
    {
        if (_controls == null)
        {
            _controls = new Controls();
            _controls.UI.SetCallbacks(this);
        }
        
        _controls.Enable();
    }

    private void OnDisable()
    {
        _controls.Disable();
    }

    public void OnEscape(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnEscapePressed?.Invoke();
    }
    
    #region defaultUI

    public void OnNavigate(InputAction.CallbackContext context)
    {
    }

    public void OnSubmit(InputAction.CallbackContext context)
    {
    }

    public void OnCancel(InputAction.CallbackContext context)
    {
    }

    public void OnPoint(InputAction.CallbackContext context)
    {
    }

    public void OnClick(InputAction.CallbackContext context)
    {
    }

    public void OnRightClick(InputAction.CallbackContext context)
    {
    }

    public void OnMiddleClick(InputAction.CallbackContext context)
    {
    }

    public void OnScrollWheel(InputAction.CallbackContext context)
    {
    }

    public void OnTrackedDevicePosition(InputAction.CallbackContext context)
    {
    }

    public void OnTrackedDeviceOrientation(InputAction.CallbackContext context)
    {
    }

    #endregion
}
