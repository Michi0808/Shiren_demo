using System.Data;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private PlayerInputAction action;

  private void Awake()
    {
    action = new PlayerInputAction();
    }

  private void OnEable()
    {
    action.Enable();

    action.Player.Move.performed += ToMove;
    }

  private void OnDisable()
    {
    action.Player.Move.performed -= ToMove;

    action.Disable();
    }

  private void ToMove(InputAction.CallbackContext ctx)
    {
    Vector2 input = ctx.ReadValue<Vector2>();

    if (input.sqrMagnitude < 0.01f) return;

    Vector2Int dir = To4Dir(input);

    transform.position += new Vector3(dir.x, dir.y, 0);
    }

  private Vector2Int To4Dir(Vector2 vec2)
    {
    if (Mathf.Abs(vec2.x) > Mathf.Abs(vec2.y))
        {
            return new Vector2Int(vec2.x > 0 ? 1 : -1, 0);
        }
    else
        {
            return new Vector2Int(0, vec2.y > 0 ? 1 : -1);
        }
    }

}
