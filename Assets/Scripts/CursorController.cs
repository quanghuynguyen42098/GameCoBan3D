using UnityEngine;
using Invector.vCharacterController;

public class CursorController : MonoBehaviour
{
    [Header("Keys")]
    public KeyCode showCursorKey = KeyCode.LeftAlt;
    public KeyCode shiftLockKey = KeyCode.LeftShift;
    public KeyCode swapShoulderKey = KeyCode.Z;

    [Header("Settings")]
    public float rotationSpeed = 15f;

    [Header("Shoulder Camera")]
    public float shoulderOffset = 0.5f;
    public float smoothSpeed = 10f;

    private vThirdPersonController _player;
    private vThirdPersonCamera _camera;
    private vThirdPersonInput _input;
    private Rigidbody _rb;

    private bool _cursorVisible = false;
    private bool _shiftLock = false;
    private bool _rightShoulder = true;

    private float _originalRightOffset;

    void Start()
    {
        _player = FindObjectOfType<vThirdPersonController>();
        _camera = FindObjectOfType<vThirdPersonCamera>();
        _input = FindObjectOfType<vThirdPersonInput>();

        if (_player != null)
            _rb = _player.GetComponent<Rigidbody>();

        // Lưu offset gốc (float)
        if (_camera != null)
            _originalRightOffset = _camera.rightOffset;

        SetCursorState(false);
    }

    void Update()
    {
        // ALT → bật/tắt cursor (UI mode)
        if (DetectAltDown())
            SetCursorState(!_cursorVisible);

        // SHIFT → toggle Shift Lock
        if (Input.GetKeyDown(shiftLockKey))
            _shiftLock = !_shiftLock;

        // Z → đổi vai camera
        if (Input.GetKeyDown(swapShoulderKey))
            _rightShoulder = !_rightShoulder;

        UpdateStrafeState();
        HandleShiftLockRotation();
        HandleShoulderCamera();
    }

    private bool DetectAltDown()
    {
        return Input.GetKeyDown(showCursorKey) || Input.GetKeyDown(KeyCode.RightAlt);
    }

    private void SetCursorState(bool visible)
    {
        _cursorVisible = visible;

        Cursor.visible = visible;
        Cursor.lockState = visible ? CursorLockMode.None : CursorLockMode.Locked;

        if (_camera != null)
            _camera.enabled = !visible;

        if (_input != null)
            _input.enabled = !visible;

        if (_rb != null)
        {
            _rb.linearVelocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
        }

        if (_player != null)
            _player.input = Vector2.zero;
    }

    // ✅ Fix kẹt strafe
    private void UpdateStrafeState()
    {
        if (_player == null) return;

        bool shouldStrafe = _shiftLock && !_cursorVisible;
        _player.isStrafing = shouldStrafe;
    }

    private void HandleShiftLockRotation()
    {
        if (_cursorVisible || !_shiftLock) return;
        if (_player == null || _camera == null) return;

        Vector3 forward = _camera.transform.forward;
        forward.y = 0f;

        if (forward.sqrMagnitude < 0.01f) return;

        Quaternion targetRotation = Quaternion.LookRotation(forward);

        _player.transform.rotation = Quaternion.Slerp(
            _player.transform.rotation,
            targetRotation,
            Time.deltaTime * rotationSpeed
        );
    }

    // 🎯 Shoulder Camera (FIX dùng float)
    private void HandleShoulderCamera()
    {
        if (_camera == null) return;

        float targetOffset = _originalRightOffset;

        if (_shiftLock && !_cursorVisible)
        {
            float side = _rightShoulder ? 1f : -1f;
            targetOffset = shoulderOffset * side;
        }
        else
        {
            targetOffset = 0f; // về giữa
        }

        _camera.rightOffset = Mathf.Lerp(
            _camera.rightOffset,
            targetOffset,
            Time.deltaTime * smoothSpeed
        );
    }

    void OnApplicationQuit()
    {
        ResetCursor();
    }

    void OnDisable()
    {
        ResetCursor();
    }

    private void ResetCursor()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (_input != null)
            _input.enabled = true;
    }
}