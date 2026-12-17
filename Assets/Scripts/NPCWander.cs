using UnityEngine;

// Adaptado do NPCWander que o Rodrigo recebeu de outra IA (2026-12-17),
// para o outro jogo de cidade/RP. Mudanca principal: SEM NavMesh.
// Motivo: o projeto da cidade nova nao tem o modulo/pacote de AI no
// manifest (so glTFast + androidjni/audio/imgui/physics/ui), entao o
// original nem compilaria aqui; e a cidade monta em runtime via GLB,
// sem NavMesh assado. Em vez disso o NPC anda por pontos na calcada
// norte da avenida (z=10, x de -28 a 28, faixa livre do layout atual:
// avenida em z 15..45, postes em z=12, posto termina em x=-36),
// espera um pouco em cada ponto e volta. Nao desvia de obstaculo fora
// dessa faixa: se o layout mudar, ajustar os pontos abaixo.
// Tambem: Animator so recebe "Speed" se o parametro existir, e o XYZ
// fica grudado no NPC (componente ObjetoXYZ), sem painel na tela.
public class NPCWander : MonoBehaviour
{
    public Vector3[] pontos = {
        new Vector3(-28, 0, -7), new Vector3(-8, 0, -7),
        new Vector3(12, 0, -7), new Vector3(28, 0, -7),
    };
    public float walkSpeed = 1.6f;
    public float rotationSmooth = 6f;
    public float minWait = 2f;
    public float maxWait = 8f;
    public Animator animator;

    ObjetoXYZ xyz;
    int destino;
    float waitTimer;
    float animSpeed;
    bool animatorTemSpeed;

    void Awake()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (animator != null)
            foreach (var p in animator.parameters)
                if (p.name == "Speed" && p.type == AnimatorControllerParameterType.Float)
                    animatorTemSpeed = true;
        xyz = GetComponent<ObjetoXYZ>();
        if (xyz == null) xyz = gameObject.AddComponent<ObjetoXYZ>();
        xyz.nome = gameObject.name;
        xyz.largura = 0.6f; xyz.altura = 1.8f; xyz.profundidade = 0.6f;
        destino = Random.Range(0, pontos.Length);
        waitTimer = Random.Range(0f, 2f);
    }

    void Update()
    {
        float velocidadeAtual = 0f;
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
        }
        else
        {
            Vector3 alvo = pontos[destino];
            Vector3 delta = alvo - transform.position;
            delta.y = 0f;
            if (delta.magnitude < 0.4f)
            {
                destino = Random.Range(0, pontos.Length);
                waitTimer = Random.Range(minWait, maxWait);
            }
            else
            {
                Vector3 dir = delta.normalized;
                Quaternion look = Quaternion.LookRotation(dir);
                transform.rotation = Quaternion.Slerp(transform.rotation, look, rotationSmooth * Time.deltaTime);
                transform.position += dir * walkSpeed * Time.deltaTime;
                velocidadeAtual = walkSpeed;
            }
        }

        animSpeed = Mathf.Lerp(animSpeed, velocidadeAtual, 10f * Time.deltaTime);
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
