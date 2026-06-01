using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }

    InputSystemScript _inputSystemScript;

    public Vector2 Move { get; private set; }
    [field: SerializeField] public Vector2 Look { get; private set; }
    public bool Attack { get; private set; }
    public bool Jump { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            _inputSystemScript = new InputSystemScript();

        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        _inputSystemScript.Player.Move.performed += ctx => Move = ctx.ReadValue<Vector2>();
        _inputSystemScript.Player.Move.canceled += ctx => Move = Vector2.zero;

        _inputSystemScript.Player.Look.performed += ctx => Look = ctx.ReadValue<Vector2>();
        _inputSystemScript.Player.Look.canceled += ctx => Look = Vector2.zero;

        _inputSystemScript.Player.Attack.performed += ctx => Attack = true;
        _inputSystemScript.Player.Attack.canceled += ctx => Attack = false;

        _inputSystemScript.Player.Jump.performed += ctx => Jump = true;
        _inputSystemScript.Player.Jump.canceled += ctx => Jump = false;
    }

    private void OnEnable()
    {
        _inputSystemScript.Enable();
    }
    private void OnDisable()
    {
        _inputSystemScript.Disable();
    }

}
