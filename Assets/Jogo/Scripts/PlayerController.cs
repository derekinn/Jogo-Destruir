using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    const float KickRecovery = 14f;              // graus por segundo

    [SerializeField] Transform cam;              // câmera, filha do jogador, na altura dos olhos
    [SerializeField] float speed = 4f;
    [SerializeField] float sensitivity = 0.1f;   // graus por pixel do mouse
    [SerializeField] float gravity = -15f;

    public bool Frozen { get; set; }   // desmaiado: não anda nem olha
    public bool Aiming { get; set; }   // olhando pela alça da pistola: anda e vira devagar
    public float Rush { get; set; }    // na investida, metros por segundo para a frente; 0 anda normal

    CharacterController body;
    InputAction move, look;
    float pitch, fallSpeed;
    float kick;                        // graus que o tiro levantou a mira

    void Awake()
    {
        body = GetComponent<CharacterController>();

        move = new InputAction("Andar", InputActionType.Value);
        move.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
        move.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");

        look = new InputAction("Olhar", InputActionType.Value, "<Mouse>/delta");
    }

    void OnEnable()
    {
        move.Enable();
        look.Enable();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void OnDisable()
    {
        move.Disable();
        look.Disable();
        Cursor.lockState = CursorLockMode.None;
    }

    void OnDestroy()
    {
        move.Dispose();
        look.Dispose();
    }

    void Update()
    {
        if (Frozen) return;

        // O mouse já entrega o quanto andou neste quadro: não multiplique por deltaTime
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 mouse = look.ReadValue<Vector2>() * sensitivity;
            if (Rush > 0f) mouse *= 0.4f;   // correndo, a curva é mais aberta
            else if (Aiming) mouse *= 0.55f;
            transform.Rotate(0f, mouse.x, 0f);
            pitch = Mathf.Clamp(pitch - mouse.y, -85f, 85f);
            kick = Mathf.MoveTowards(kick, 0f, KickRecovery * Time.deltaTime);
            cam.localRotation = Quaternion.Euler(pitch - kick, 0f, 0f);
        }

        // CharacterController.Move não aplica gravidade, então somamos a queda aqui
        if (body.isGrounded && fallSpeed < 0f) fallSpeed = -2f;
        fallSpeed += gravity * Time.deltaTime;

        Vector2 input = move.ReadValue<Vector2>();
        Vector3 walk = Rush > 0f ? transform.forward * Rush : (transform.right * input.x + transform.forward * input.y) * (Aiming ? speed * 0.5f : speed);
        body.Move((walk + Vector3.up * fallSpeed) * Time.deltaTime);
    }

    // O coice da pistola: a mira pula e volta sozinha para onde estava
    public void Kick(float degrees) => kick = degrees;

    // Leva o jogador para outro lugar, olhando para a frente
    public void PlaceAt(Vector3 place, Quaternion turn)
    {
        body.enabled = false;   // ligado, o CharacterController desfaz a mudança
        transform.SetPositionAndRotation(place, turn);
        body.enabled = true;
        fallSpeed = pitch = kick = 0f;
        cam.localRotation = Quaternion.identity;
    }
}
