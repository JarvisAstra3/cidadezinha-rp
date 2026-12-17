using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Cidadezinha pequena feita por nos mesmos com primitivas (palitinhos),
// ordem do Rodrigo em 2026-12-17: nada importado. Cada objeto tem o
// componente ObjetoXYZ grudado (nome, X Y Z, rotacao, tamanho, encostando).
public class ObjetoXYZ : MonoBehaviour
{
    public string nome;
    public float x, y, z;
    public float rotacao;
    public float largura, altura, profundidade;
    public int encostandoEm;
    public string Resumo() => string.Format(
        "{0} | X{1:0.0} Y{2:0.0} Z{3:0.0} | ROT {4:0}g | {5:0.0}x{6:0.0}x{7:0.0} | encostando em {8}",
        nome, x, y, z, rotacao, largura, altura, profundidade, encostandoEm);
}

// Animacao procedural do personagem de palitinhos: balanca bracos e
// pernas conforme a velocidade (jogador pelo joystick, NPC andando).
public class BonecoAnim : MonoBehaviour
{
    public Transform bracoE, bracoD, pernaE, pernaD, corpo;
    public bool ehJogador;
    float fase; Vector3 posAnterior;
    void Start() { posAnterior = transform.position; }
    void Update()
    {
        float vel = (transform.position - posAnterior).magnitude / Mathf.Max(Time.deltaTime, 0.001f);
        posAnterior = transform.position;
        if (ehJogador && vel < 0.2f) vel = PlayerController.EntradaTouch.magnitude * 2.5f;
        fase += Time.deltaTime * (2f + vel * 2.2f);
        float amp = Mathf.Clamp01(vel / 2.5f) * 38f;
        float s = Mathf.Sin(fase) * amp;
        if (bracoE) bracoE.localRotation = Quaternion.Euler(s, 0, 6);
        if (bracoD) bracoD.localRotation = Quaternion.Euler(-s, 0, -6);
        if (pernaE) pernaE.localRotation = Quaternion.Euler(-s, 0, 0);
        if (pernaD) pernaD.localRotation = Quaternion.Euler(s, 0, 0);
        if (corpo) corpo.localPosition = new Vector3(0, Mathf.Abs(Mathf.Sin(fase)) * 0.05f * Mathf.Clamp01(vel / 2.5f), 0);
    }
}

public class CidadeNova : MonoBehaviour
{
    readonly List<ObjetoXYZ> todos = new List<ObjetoXYZ>();
    string painel = "montando cidadezinha...";
    bool mostrarPainel = false;
    Material matBase;
    Transform jogador;
    Vector2 joyCentro; bool joyAtivo;

    float demoT; bool demoPulou1, demoPulou2;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F2)) mostrarPainel = !mostrarPainel;
        // DEMO_VIDEO=1: roteiro automatico pra gravar (parado, anda, pula, corre, pula)
        if (System.Environment.GetEnvironmentVariable("DEMO_VIDEO") != "1") return;
        demoT += Time.deltaTime;
        if (demoT < 1.5f) { PlayerController.EntradaTouch = Vector2.zero; }
        else if (demoT < 5.5f) { PlayerController.EntradaTouch = Vector2.up; PlayerController.CorrerTouch = false; }
        else if (demoT < 6f) { if (!demoPulou1) { PlayerController.PularTouch = true; demoPulou1 = true; } }
        else if (demoT < 10.5f) { PlayerController.EntradaTouch = Vector2.up; PlayerController.CorrerTouch = true; }
        else if (demoT < 11f) { if (!demoPulou2) { PlayerController.PularTouch = true; demoPulou2 = true; } }
        else if (demoT < 13.5f) { PlayerController.EntradaTouch = new Vector2(0.6f, 0.8f); PlayerController.CorrerTouch = false; }
        else { PlayerController.EntradaTouch = Vector2.zero; PlayerController.CorrerTouch = false; }
    }
    void LateUpdate()
    {
        if (jogador == null || Camera.main == null) return;
        Vector3 atras = jogador.position - jogador.forward * 7.5f + Vector3.up * 3.6f;
        Camera.main.transform.position = Vector3.Lerp(Camera.main.transform.position, atras, 6f * Time.deltaTime);
        Camera.main.transform.LookAt(jogador.position + jogador.forward * 4f + Vector3.up * 1.4f);
    }
    void OnGUI()
    {
        // Joystick (esquerda) + botoes CORRER/PULAR (direita), toque e mouse
        float r = 70;
        joyCentro = new Vector2(110, Screen.height - 110);
        GUI.Box(new Rect(joyCentro.x - r, joyCentro.y - r, r * 2, r * 2), "");
        var e = Event.current;
        if (e.type == EventType.MouseDown && Vector2.Distance(e.mousePosition, joyCentro) < r * 1.4f) joyAtivo = true;
        if (e.type == EventType.MouseUp) { joyAtivo = false; PlayerController.EntradaTouch = Vector2.zero; }
        if (joyAtivo && (e.type == EventType.MouseDrag || e.type == EventType.MouseDown))
        {
            Vector2 d = (e.mousePosition - joyCentro) / r;
            d.y = -d.y;
            PlayerController.EntradaTouch = Vector2.ClampMagnitude(d, 1f);
        }
        Vector2 knob = joyCentro + new Vector2(PlayerController.EntradaTouch.x, -PlayerController.EntradaTouch.y) * r * 0.6f;
        GUI.Box(new Rect(knob.x - 28, knob.y - 28, 56, 56), "●");
        PlayerController.CorrerTouch = GUI.RepeatButton(new Rect(Screen.width - 220, Screen.height - 120, 90, 90), "CORRER");
        if (GUI.Button(new Rect(Screen.width - 120, Screen.height - 190, 90, 90), "PULAR"))
            PlayerController.PularTouch = true;
        if (!mostrarPainel) return;
        var estilo = new GUIStyle(GUI.skin.label) { fontSize = 13 };
        estilo.normal.textColor = Color.white;
        GUI.Box(new Rect(8, 8, 560, 120), "");
        GUI.Label(new Rect(14, 12, 550, 110), painel, estilo);
    }

    Color C(float r, float g, float b) => new Color(r, g, b);

    GameObject Caixa(string nome, Vector3 pos, Vector3 tam, Color cor, float rotY = 0, float rotZ = 0)
    {
        var o = GameObject.CreatePrimitive(PrimitiveType.Cube);
        o.name = nome;
        o.transform.position = pos;
        o.transform.localScale = tam;
        o.transform.rotation = Quaternion.Euler(0, rotY, rotZ);
        var m = new Material(matBase); m.color = cor;
        o.GetComponent<Renderer>().material = m;
        Registrar(o, nome, tam, rotY);
        return o;
    }

    GameObject Cilindro(string nome, Vector3 pos, float raio, float altura, Color cor)
    {
        var o = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        o.name = nome;
        o.transform.position = pos;
        o.transform.localScale = new Vector3(raio * 2, altura / 2, raio * 2);
        var m = new Material(matBase); m.color = cor;
        o.GetComponent<Renderer>().material = m;
        Registrar(o, nome, new Vector3(raio * 2, altura, raio * 2), 0);
        return o;
    }

    GameObject Esfera(string nome, Vector3 pos, float raio, Color cor)
    {
        var o = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        o.name = nome;
        o.transform.position = pos;
        o.transform.localScale = Vector3.one * raio * 2;
        var m = new Material(matBase); m.color = cor;
        o.GetComponent<Renderer>().material = m;
        Registrar(o, nome, Vector3.one * raio * 2, 0);
        return o;
    }

    void Registrar(GameObject o, string nome, Vector3 tam, float rot)
    {
        var c = o.AddComponent<ObjetoXYZ>();
        c.nome = nome;
        c.x = o.transform.position.x; c.y = o.transform.position.y; c.z = o.transform.position.z;
        c.rotacao = rot;
        c.largura = tam.x; c.altura = tam.y; c.profundidade = tam.z;
        todos.Add(c);
    }

    // Casa brasileira: parede colorida, telhado de telha, porta, janelas, caixa d'agua
    void Casa(float x, float z, float rot, Color parede, string nome)
    {
        var raiz = new GameObject(nome);
        raiz.transform.position = new Vector3(x, 0, z);
        raiz.transform.rotation = Quaternion.Euler(0, rot, 0);
        void Parte(string n, Vector3 p, Vector3 t, Color cor, float rz = 0)
        {
            var o = Caixa(nome + "/" + n, Vector3.zero, t, cor, 0, rz);
            o.transform.SetParent(raiz.transform, false);
            o.transform.localPosition = p;
            o.transform.localRotation = Quaternion.Euler(0, 0, rz);
            var c = o.GetComponent<ObjetoXYZ>();
            c.x = x; c.z = z; c.rotacao = rot;
        }
        Parte("parede", new Vector3(0, 1.6f, 0), new Vector3(6, 3.2f, 5), parede);
        Parte("telhado1", new Vector3(-1.7f, 3.9f, 0), new Vector3(4.2f, 0.25f, 5.8f), C(.65f, .25f, .15f), 32);
        Parte("telhado2", new Vector3(1.7f, 3.9f, 0), new Vector3(4.2f, 0.25f, 5.8f), C(.65f, .25f, .15f), -32);
        Parte("porta", new Vector3(-1.4f, 1.05f, 2.53f), new Vector3(1, 2.1f, 0.1f), C(.35f, .2f, .1f));
        Parte("janela1", new Vector3(1.4f, 1.8f, 2.53f), new Vector3(1.3f, 1.1f, 0.1f), C(.15f, .3f, .45f));
        Parte("janela2", new Vector3(-2.2f, 1.8f, 2.53f), new Vector3(0.9f, 1.1f, 0.1f), C(.15f, .3f, .45f));
        var caixa = Cilindro(nome + "/caixa-dagua", Vector3.zero, 0.7f, 0.9f, C(.1f, .1f, .12f));
        caixa.transform.SetParent(raiz.transform, false);
        caixa.transform.localPosition = new Vector3(2.2f, 4.1f, -1.4f);
    }

    void Loja(float x, float z, float rot, Color parede, Color placa, string nome)
    {
        var raiz = new GameObject(nome);
        raiz.transform.position = new Vector3(x, 0, z);
        raiz.transform.rotation = Quaternion.Euler(0, rot, 0);
        void Parte(string n, Vector3 p, Vector3 t, Color cor)
        {
            var o = Caixa(nome + "/" + n, Vector3.zero, t, cor);
            o.transform.SetParent(raiz.transform, false);
            o.transform.localPosition = p;
            var c = o.GetComponent<ObjetoXYZ>(); c.x = x; c.z = z; c.rotacao = rot;
        }
        Parte("parede", new Vector3(0, 2, 0), new Vector3(8, 4, 6), parede);
        Parte("laje", new Vector3(0, 4.15f, 0), new Vector3(8.6f, 0.3f, 6.6f), C(.75f, .75f, .75f));
        Parte("placa", new Vector3(0, 3.5f, 3.1f), new Vector3(7.6f, 1, 0.15f), placa);
        Parte("vitrine", new Vector3(0, 1.3f, 3.03f), new Vector3(6.4f, 2.2f, 0.1f), C(.2f, .45f, .6f));
        Parte("toldo", new Vector3(0, 2.6f, 3.7f), new Vector3(7, 0.12f, 1.6f), placa);
    }

    void Arvore(float x, float z, float s = 1)
    {
        Cilindro("arvore/tronco", new Vector3(x, 1.1f * s, z), 0.22f * s, 2.2f * s, C(.4f, .26f, .14f));
        Esfera("arvore/copa", new Vector3(x, 3.1f * s, z), 1.5f * s, C(.16f, .5f, .2f));
        Esfera("arvore/copa2", new Vector3(x + 0.9f * s, 2.5f * s, z + 0.4f), 1.0f * s, C(.2f, .58f, .24f));
    }

    void Poste(float x, float z)
    {
        Cilindro("poste", new Vector3(x, 3.5f, z), 0.14f, 7, C(.45f, .45f, .48f));
        Caixa("poste/braco", new Vector3(x, 6.8f, z), new Vector3(2.2f, 0.15f, 0.15f), C(.45f, .45f, .48f));
        Esfera("poste/lampada", new Vector3(x + 1, 6.6f, z), 0.28f, C(1, .95f, .7f));
    }

    void Carro(float x, float z, float rot, Color cor, string nome)
    {
        var raiz = new GameObject(nome);
        raiz.transform.position = new Vector3(x, 0, z);
        raiz.transform.rotation = Quaternion.Euler(0, rot, 0);
        void Parte(string n, Vector3 p, Vector3 t, Color c)
        {
            var o = Caixa(nome + "/" + n, Vector3.zero, t, c);
            o.transform.SetParent(raiz.transform, false);
            o.transform.localPosition = p;
            var comp = o.GetComponent<ObjetoXYZ>(); comp.x = x; comp.z = z; comp.rotacao = rot;
        }
        Parte("carroceria", new Vector3(0, 0.65f, 0), new Vector3(1.8f, 0.7f, 4.2f), cor);
        Parte("cabine", new Vector3(0, 1.25f, -0.2f), new Vector3(1.6f, 0.6f, 2.1f), C(.15f, .25f, .35f));
        foreach (var dx in new[] { -0.85f, 0.85f })
            foreach (var dz in new[] { -1.35f, 1.35f })
            {
                var roda = Cilindro(nome + "/roda", Vector3.zero, 0.36f, 0.25f, C(.08f, .08f, .08f));
                roda.transform.SetParent(raiz.transform, false);
                roda.transform.localPosition = new Vector3(dx, 0.36f, dz);
                roda.transform.localRotation = Quaternion.Euler(0, 0, 90);
            }
    }

    void CriarBoneco(string nome, Vector3 pos, Color cor, bool jogador)
    {
        string modelo = nome == "Player" ? "Casual_Male" : nome.EndsWith("1") ? "Casual_Female" : nome.EndsWith("2") ? "Worker_Male" : "Suit_Male";
        var prefab = Resources.Load<GameObject>("Personagens/" + modelo);
        if (prefab != null)
        {
            var raizR = new GameObject(nome);
            raizR.transform.position = pos;
            var inst = Instantiate(prefab, raizR.transform);
            inst.transform.localScale = Vector3.one * 0.55f;
            var animR = inst.GetComponentInChildren<Animator>();
            if (animR == null) animR = inst.AddComponent<Animator>();
            animR.runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("PersonagemController");
            animR.applyRootMotion = false;
            if (jogador)
            {
                var ccR = raizR.AddComponent<CharacterController>();
                ccR.height = 1.8f; ccR.center = new Vector3(0, 0.9f, 0); ccR.radius = 0.3f;
                raizR.AddComponent<PlayerController>();
            }
            else raizR.AddComponent<NPCWander>();
            Debug.Log("PERSONAGEM_RIGADO " + nome + " modelo=" + modelo);
            return;
        }
        Debug.Log("PERSONAGEM_FALLBACK_PRIMITIVO " + nome);
        var raiz = new GameObject(nome);
        raiz.transform.position = pos;
        var corpo = new GameObject(nome + "_corpo");
        corpo.transform.SetParent(raiz.transform, false);
        Color pele = C(.72f, .5f, .36f);
        Color calca = jogador ? C(.15f, .25f, .55f) : C(.25f, .25f, .3f);
        GameObject Parte(string n, Vector3 p, Vector3 t, Color c, Transform pai = null)
        {
            var o = Caixa(nome + "/" + n, Vector3.zero, t, c);
            o.transform.SetParent(pai != null ? pai : corpo.transform, false);
            o.transform.localPosition = p;
            Destroy(o.GetComponent<Collider>());
            return o;
        }
        // tronco (camisa), cabeca, bone pra tras, corrente
        Parte("camisa", new Vector3(0, 1.25f, 0), new Vector3(0.62f, 0.75f, 0.34f), cor);
        Parte("shorts", new Vector3(0, 0.82f, 0), new Vector3(0.58f, 0.22f, 0.36f), calca);
        var cabeca = Esfera(nome + "/cabeca", Vector3.zero, 0.27f, pele);
        cabeca.transform.SetParent(corpo.transform, false);
        cabeca.transform.localPosition = new Vector3(0, 1.88f, 0);
        Parte("bone", new Vector3(0, 2.1f, -0.03f), new Vector3(0.56f, 0.16f, 0.56f), C(.08f, .08f, .1f));
        Parte("bone-aba", new Vector3(0, 2.04f, -0.42f), new Vector3(0.5f, 0.06f, 0.34f), C(.08f, .08f, .1f));
        Parte("corrente", new Vector3(0, 1.48f, 0.19f), new Vector3(0.34f, 0.3f, 0.05f), C(.95f, .78f, .25f));
        // bracos com pivo no ombro
        Transform Braco(float lado)
        {
            var pivo = new GameObject(nome + "/ombro");
            pivo.transform.SetParent(corpo.transform, false);
            pivo.transform.localPosition = new Vector3(0.4f * lado, 1.55f, 0);
            Parte("manga", new Vector3(0, -0.14f, 0), new Vector3(0.2f, 0.3f, 0.22f), cor, pivo.transform);
            Parte("braco", new Vector3(0, -0.48f, 0), new Vector3(0.16f, 0.42f, 0.18f), pele, pivo.transform);
            return pivo.transform;
        }
        // pernas com pivo no quadril + tenis
        Transform Perna(float lado)
        {
            var pivo = new GameObject(nome + "/quadril");
            pivo.transform.SetParent(corpo.transform, false);
            pivo.transform.localPosition = new Vector3(0.17f * lado, 0.78f, 0);
            Parte("perna", new Vector3(0, -0.36f, 0), new Vector3(0.2f, 0.72f, 0.22f), pele, pivo.transform);
            Parte("tenis", new Vector3(0, -0.74f, 0.07f), new Vector3(0.22f, 0.12f, 0.4f), C(.95f, .95f, .95f), pivo.transform);
            return pivo.transform;
        }
        var anim = raiz.AddComponent<BonecoAnim>();
        anim.bracoE = Braco(-1); anim.bracoD = Braco(1);
        anim.pernaE = Perna(-1); anim.pernaD = Perna(1);
        anim.corpo = corpo.transform;
        anim.ehJogador = jogador;
        if (jogador)
        {
            var cc = raiz.AddComponent<CharacterController>();
            cc.height = 1.8f; cc.center = new Vector3(0, 0.9f, 0); cc.radius = 0.3f;
            raiz.AddComponent<PlayerController>();
        }
        else raiz.AddComponent<NPCWander>();
    }

    IEnumerator Start()
    {
        var tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        matBase = tmp.GetComponent<Renderer>().sharedMaterial;
        Destroy(tmp);

        var sol = new GameObject("Sol").AddComponent<Light>();
        sol.type = LightType.Directional; sol.intensity = 1.05f;
        sol.transform.rotation = Quaternion.Euler(52, 35, 0);
        RenderSettings.ambientLight = new Color(.38f, .44f, .55f);

        var cam = Camera.main;
        cam.transform.position = new Vector3(34, 24, 46);
        cam.transform.LookAt(new Vector3(-4, 1, -6));
        cam.farClipPlane = 400;

        // chao da cidadezinha: grama + calcadas
        Caixa("chao-grama", new Vector3(0, -0.26f, 0), new Vector3(130, 0.5f, 100), C(.32f, .55f, .3f));
        // avenida principal (z=0) e rua cruzando (x=0), asfalto com faixa
        Caixa("avenida", new Vector3(0, 0.01f, 0), new Vector3(124, 0.06f, 11), C(.16f, .16f, .18f));
        Caixa("rua-vertical", new Vector3(0, 0.02f, 0), new Vector3(11, 0.06f, 94), C(.16f, .16f, .18f));
        Caixa("rua-fundo", new Vector3(0, 0.015f, -30), new Vector3(124, 0.06f, 9), C(.18f, .18f, .2f));
        for (int x = -56; x <= 56; x += 8)
            if (Mathf.Abs(x) > 8) Caixa("faixa-avenida", new Vector3(x, 0.06f, 0), new Vector3(3.4f, 0.03f, 0.35f), C(.95f, .85f, .3f));
        for (int z = -42; z <= 42; z += 8)
            if (Mathf.Abs(z) > 8 && Mathf.Abs(z + 30) > 7) Caixa("faixa-rua", new Vector3(0, 0.06f, z), new Vector3(0.35f, 0.03f, 3.4f), C(.95f, .85f, .3f));
        // calcadas
        Caixa("calcada-norte", new Vector3(0, 0.05f, -7), new Vector3(124, 0.1f, 3), C(.72f, .72f, .7f));
        Caixa("calcada-sul", new Vector3(0, 0.05f, 7), new Vector3(124, 0.1f, 3), C(.72f, .72f, .7f));

        var cores = new[] {
            C(.95f,.75f,.35f), C(.95f,.5f,.55f), C(.55f,.8f,.95f), C(.65f,.9f,.6f),
            C(.98f,.9f,.8f), C(.9f,.65f,.9f), C(.98f,.62f,.35f), C(.6f,.95f,.85f) };
        int ci = 0;
        // casas ao sul da avenida, de frente pra rua
        foreach (var x in new[] { -48f, -38f, -28f, -18f, 14f, 24f, 34f, 44f })
            Casa(x, 14, 180, cores[ci++ % cores.Length], "casa-sul-" + x);
        // casas ao norte, entre avenida e rua do fundo
        foreach (var x in new[] { -48f, -38f, -28f, 28f, 38f, 48f })
            Casa(x, -15, 0, cores[ci++ % cores.Length], "casa-norte-" + x);
        // casas na rua vertical, lado oeste e leste
        foreach (var z in new[] { 24f, 34f })
        {
            Casa(-13, z, 90, cores[ci++ % cores.Length], "casa-oeste-" + z);
            Casa(13, z, -90, cores[ci++ % cores.Length], "casa-leste-" + z);
        }
        // comercio na esquina da avenida
        Loja(-14, -14, 0, C(.98f,.92f,.85f), C(.85f,.15f,.2f), "mercadinho");
        Loja(14, -14, 0, C(.9f,.95f,1f), C(.1f,.45f,.85f), "farmacia");
        Loja(-14, 14, 180, C(1f,.95f,.85f), C(.95f,.55f,.1f), "padaria");
        Loja(52, -15, 0, C(.92f,.92f,.92f), C(.2f,.7f,.35f), "loja-roupa");

        // posto de gasolina na esquina, de frente pra avenida
        Caixa("posto/piso", new Vector3(24, 0.04f, -16), new Vector3(18, 0.08f, 14), C(.6f, .6f, .62f));
        Caixa("posto/loja", new Vector3(24, 1.8f, -21), new Vector3(10, 3.6f, 4), C(.95f, .95f, .95f));
        Caixa("posto/faixa-verde", new Vector3(24, 3.2f, -18.9f), new Vector3(10, 0.8f, 0.15f), C(.05f, .65f, .3f));
        Caixa("posto/cobertura", new Vector3(24, 4.6f, -13), new Vector3(15, 0.4f, 9), C(.95f, .95f, .95f));
        Caixa("posto/cobertura-verde", new Vector3(24, 4.35f, -13), new Vector3(15.2f, 0.35f, 9.2f), C(.05f, .65f, .3f));
        foreach (var dx in new[] { -6f, 6f })
            foreach (var dz in new[] { -3.4f, 3.4f })
                Cilindro("posto/pilar", new Vector3(24 + dx, 2.2f, -13 + dz), 0.28f, 4.4f, C(.85f, .85f, .85f));
        foreach (var dx in new[] { -3f, 3f })
        {
            Caixa("posto/bomba", new Vector3(24 + dx, 0.8f, -13), new Vector3(0.8f, 1.6f, 0.6f), C(.9f, .2f, .2f));
            Caixa("posto/bomba-tela", new Vector3(24 + dx, 1.25f, -12.65f), new Vector3(0.55f, 0.5f, 0.08f), C(.2f, .5f, .7f));
        }

        // igreja com torre na praca
        Caixa("igreja/parede", new Vector3(-24, 2.5f, -40), new Vector3(10, 5, 8), C(.98f, .97f, .92f));
        Caixa("igreja/telhado1", new Vector3(-26.4f, 5.9f, -40), new Vector3(6.4f, 0.3f, 9), C(.6f, .25f, .18f), 0, 30);
        Caixa("igreja/telhado2", new Vector3(-21.6f, 5.9f, -40), new Vector3(6.4f, 0.3f, 9), C(.6f, .25f, .18f), 0, -30);
        Caixa("igreja/torre", new Vector3(-24, 5, -34.5f), new Vector3(3, 10, 3), C(.98f, .97f, .92f));
        Caixa("igreja/cruz-v", new Vector3(-24, 11, -34.5f), new Vector3(0.25f, 2, 0.25f), C(.9f, .75f, .25f));
        Caixa("igreja/cruz-h", new Vector3(-24, 11.2f, -34.5f), new Vector3(1.2f, 0.25f, 0.25f), C(.9f, .75f, .25f));
        Caixa("igreja/porta", new Vector3(-24, 1.6f, -32.9f), new Vector3(2, 3.2f, 0.15f), C(.4f, .25f, .12f));

        // pracinha com arvores e bancos
        Caixa("praca/piso", new Vector3(24, 0.04f, 30), new Vector3(26, 0.08f, 20), C(.78f, .74f, .66f));
        foreach (var p in new[] { new Vector2(15, 23), new Vector2(33, 23), new Vector2(15, 37), new Vector2(33, 37), new Vector2(24, 30) })
            Arvore(p.x, p.y, 1.15f);
        foreach (var x in new[] { 18f, 24f, 30f })
        {
            Caixa("praca/banco", new Vector3(x, 0.45f, 26), new Vector3(2.4f, 0.15f, 0.7f), C(.5f, .35f, .2f));
            Caixa("praca/banco-pe", new Vector3(x, 0.2f, 26), new Vector3(2, 0.4f, 0.5f), C(.4f, .4f, .42f));
        }

        // morrinho de favela no fundo, casinhas empilhadas coloridas
        for (int nivel = 0; nivel < 3; nivel++)
            for (int i = 0; i < 7 - nivel; i++)
            {
                float x = -58 + i * 7.5f + nivel * 3.5f;
                float z = -42 - nivel * 2f;
                float y = nivel * 3.1f;
                Caixa("favela/casa", new Vector3(x, y + 1.5f, z), new Vector3(6, 3, 5), cores[(i + nivel * 3) % cores.Length]);
                Caixa("favela/laje", new Vector3(x, y + 3.1f, z), new Vector3(6.4f, 0.25f, 5.4f), C(.7f, .68f, .65f));
                Caixa("favela/janela", new Vector3(x + 1.2f, y + 1.8f, z + 2.53f), new Vector3(1.1f, 1, 0.1f), C(.15f, .3f, .45f));
            }

        // arvores e postes na avenida
        foreach (var x in new[] { -52f, -32f, -12f, 12f, 40f, 56f }) { Arvore(x, 9.5f); Poste(x + 5, -7); }
        foreach (var z in new[] { 20f, 36f }) Arvore(-9.5f, z);

        // carros estacionados e um na avenida
        Carro(-34, 3.4f, 90, C(.85f, .85f, .88f), "carro-prata");
        Carro(38, -3.4f, -90, C(.8f, .15f, .15f), "carro-vermelho");
        Carro(-8, 20, 0, C(.15f, .35f, .8f), "carro-azul");
        Carro(20, 3.4f, 90, C(.1f, .1f, .12f), "carro-preto");

        // boneco + NPCs na calcada da avenida
        CriarBoneco("Player", new Vector3(8, 0, 7), C(.1f, .8f, .3f), true);
        jogador = GameObject.Find("Player").transform;
        jogador.rotation = Quaternion.Euler(0, -90, 0); // olhando ao longo da avenida
        Camera.main.transform.position = jogador.position - jogador.forward * 7.5f + Vector3.up * 3.6f;
        CriarBoneco("NPC1", new Vector3(-20, 0, -7), C(.2f, .4f, 1f), false);
        CriarBoneco("NPC2", new Vector3(16, 0, -7), C(1f, .8f, .1f), false);
        CriarBoneco("NPC3", new Vector3(28, 0, 7), C(1f, .25f, .25f), false);

        // encostando: cruza as caixas de todos os objetos
        int encostando = 0;
        var caixas = new List<Bounds>();
        foreach (var c in todos)
        {
            var r = c.GetComponent<Renderer>();
            caixas.Add(r != null ? r.bounds : new Bounds(c.transform.position, Vector3.one));
        }
        for (int i = 0; i < todos.Count; i++)
        {
            int enc = 0;
            for (int j = 0; j < todos.Count; j++)
                if (j != i && caixas[i].Intersects(caixas[j])) enc++;
            todos[i].encostandoEm = enc;
            if (enc > 0) encostando++;
        }
        painel = "CIDADEZINHA objetos=" + todos.Count + " encostando=" + encostando +
                 "\nXYZ grudado em cada objeto (ObjetoXYZ), sem txt, F2 fecha";
        Debug.Log("CIDADEZINHA_PRONTA objetos=" + todos.Count + " encostando=" + encostando);
        Debug.Log("BONECO Player em 8 0 7 + 3 NPCs na calcada");
        yield return new WaitForSeconds(2);
        var print = System.Environment.GetEnvironmentVariable("PRINT_CIDADE");
        if (!string.IsNullOrEmpty(print)) ScreenCapture.CaptureScreenshot(print);
    }
}
