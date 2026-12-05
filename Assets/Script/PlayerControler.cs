using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Teclado))]
public class PlayerControler : MonoBehaviour
{
    private Teclado teclado;
    private Rigidbody2D rb;

    [Header("Movimento")]
    [SerializeField] private float velocidade = 5f;

    [Header("Pulo")]
    [SerializeField] private float forcaPulo = 12f;
    [SerializeField] private Transform verificadorChao;
    [SerializeField] private float raioChao = 0.2f;
    [SerializeField] private LayerMask camadaChao;

    private bool noChao;
    private bool querPular;

    private void Awake()
    {
        teclado = GetComponent<Teclado>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        // Guarda o comando; a física é aplicada no FixedUpdate.
        if (teclado.pulouAgora)
            querPular = true;

        // Soltar cedo reduz a altura do pulo.
        if (teclado.soltouPulo && rb.linearVelocity.y > 0f)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
    }

    private void FixedUpdate()
    {
        noChao = Physics2D.OverlapCircle(verificadorChao.position, raioChao, camadaChao);

        // Horizontal: mantém o Y para não zerar a gravidade/pulo
        float x = 0f;
        if (teclado.esquerda) x -= 1f;
        if (teclado.direita) x += 1f;
        rb.linearVelocity = new Vector2(x * velocidade, rb.linearVelocity.y);

        // Pulo
        if (querPular && noChao)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, forcaPulo);

        querPular = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (verificadorChao == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(verificadorChao.position, raioChao);
    }
}
