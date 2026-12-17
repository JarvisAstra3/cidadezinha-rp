using UnityEngine;

// Adaptado do PlayerController que o Rodrigo recebeu de outra IA (2026-12-17),
// para o outro jogo de cidade/RP. Mudancas em relacao ao original:
//  - entrada de celular (joystick/botoes escrevem nos campos static abaixo),
//    com teclado WASD/Shift/Espaco como reserva no PC;
//  - magnitude analogica preservada (empurrar pouco o joystick = andar devagar;
//    o original normalizava e perdia isso);
//  - um unico CharacterController.Move por frame (o original chamava dois);
//  - direcao relativa a camera achatada nos dois eixos (o original nao achatava
//    o eixo direito, a inclinacao da camera vazava pro movimento);
//  - Animator so recebe "Speed" se o parametro existir (sem erro no console
//    enquanto o boneco ainda nao tem Animator Controller);
//  - XYZ grudado no boneco: atualiza o componente ObjetoXYZ todo frame,
//    igual aos objetos da cidade, sem painel na tela.
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    // A UI do celular escreve aqui: joystick (-1..1), botao de correr, botao de pular.
    public static Vector2 EntradaTouch;
    public static bool CorrerTouch;
    public static bool PularTouch; // consumido ao pular

    public float walkSpeed = 2.5f;
    public float runSpeed = 5.5f;
    public float rotationSmooth = 12f;
    public float jumpHeight = 1.1f;
    public float gravity = -20f;
    public Animator animator;
    public Transform cameraTransform;

    CharacterController cc;
    ObjetoXYZ xyz;
    Vector3 velocity;
    float animSpeed;
    bool animatorTemSpeed;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
        if (animator != null)
            foreach (var p in animator.parameters)
                if (p.name == "Speed" && p.type == AnimatorControllerParameterType.Float)
                    animatorTemSpeed = true;
        xyz = GetComponent<ObjetoXYZ>();
        if (xyz == null) xyz = gameObject.AddComponent<ObjetoXYZ>();
        xyz.nome = "Player";
        xyz.largura = cc.radius * 2f;
        xyz.altura = cc.height;
        xyz.profundidade = cc.radius * 2f;
    }

    void Update()
    {
        Vector2 entrada = EntradaTouch;
        if (entrada.sqrMagnitude < 0.01f)
            entrada = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        float magnitude = Mathf.Clamp01(entrada.magnitude);
        bool running = CorrerTouch || Input.GetKey(KeyCode.LeftShift);
        float targetSpeed = magnitude > 0.1f ? (running ? runSpeed : walkSpeed) * magnitude : 0f;

        Vector3 movimento = Vector3.zero;
        if (magnitude > 0.1f)
        {
            Vector3 camFwd = cameraTransform != null
                ? Vector3.Scale(cameraTransform.forward, new Vector3(1, 0, 1)).normalized
                : transform.forward;
            Vector3 camRight = cameraTransform != null
                ? Vector3.Scale(cameraTransform.right, new Vector3(1, 0, 1)).normalized
                : transform.right;
            Vector3 dir = (camFwd * entrada.y + camRight * entrada.x).normalized;
            Quaternion look = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, rotationSmooth * Time.deltaTime);
            movimento = dir * targetSpeed;
        }

        if (cc.isGrounded && velocity.y < 0f) velocity.y = -2f;
        bool querPular = PularTouch || Input.GetButtonDown("Jump");
        PularTouch = false;
        if (cc.isGrounded && querPular)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        velocity.y += gravity * Time.deltaTime;

        cc.Move((movimento + Vector3.up * velocity.y) * Time.deltaTime);

        animSpeed = Mathf.Lerp(animSpeed, targetSpeed, 10f * Time.deltaTime);
        if (animatorTemSpeed) animator.SetFloat("Speed", animSpeed);
    }

    void LateUpdate()
    {
        xyz.x = transform.position.x;
        xyz.y = transform.position.y;
        xyz.z = transform.position.z;
        xyz.rotacao = transform.eulerAngles.y;
    }
}
