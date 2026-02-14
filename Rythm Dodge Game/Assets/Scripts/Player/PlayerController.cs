using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Player))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _dashSpeed;
    [SerializeField] private float _dashDuration;
    private float _timer;



    [SerializeField] private Vector2 DLCorner;
    [SerializeField] private Vector2 TRCorner;

    private bool _dashRequested;
    private bool _isDashing;
    private Vector2 _input;

    private Player _player;

    void Start()
    {
        _player = GetComponent<Player>();
    }


    void Update()
    {
        if (_player.IsAlive)
            DoMove();
    }

    private void DoMove()
    {
        if (_dashRequested)
        {
            _isDashing = true;
            _timer = _dashDuration;
            _dashRequested = false;
        }

        if (_isDashing)
        {
            _timer -= Time.deltaTime;
            if (_timer <= 0) _isDashing = false;
        }

        Vector3 move = Time.deltaTime * (_isDashing ? _dashSpeed : _speed) * _input;
        Vector3 newPos = transform.position + move;
        transform.position = new(Mathf.Clamp(newPos.x, DLCorner.x, TRCorner.x), Mathf.Clamp(newPos.y, DLCorner.y, TRCorner.y));
    }





    #region Player Input
    public void OnMove(InputAction.CallbackContext context)
    {
        _input = context.ReadValue<Vector2>().normalized;
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (context.performed)
            _dashRequested = true;
    }
    #endregion


    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(Vector3.zero, new(TRCorner.x - DLCorner.x, TRCorner.y - DLCorner.y));
    }

}
