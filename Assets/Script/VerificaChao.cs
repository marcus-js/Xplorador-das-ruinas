using UnityEngine;

// Detecta o chão a partir de um ponto nos pés do personagem.
public class VerificaChao : MonoBehaviour
{
    [SerializeField] private float raio = 0.2f;
    [SerializeField] private LayerMask camadaChao;

    public bool NoChao { get; private set; }

    private void FixedUpdate()
    {
        NoChao = Physics2D.OverlapCircle(transform.position, raio, camadaChao) != null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = NoChao ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position, raio);
    }
}
