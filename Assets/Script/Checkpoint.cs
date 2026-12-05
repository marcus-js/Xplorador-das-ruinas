using UnityEngine;

/// Trigger que salva o ponto de respawn quando o jogador passa por ele.
[RequireComponent(typeof(Collider2D))]
public class Checkpoint : MonoBehaviour
{
    [SerializeField] private ZonaDeQueda zonaDeQueda;
    [SerializeField] private SpriteRenderer visual; // opcional: muda de cor ao ativar
    [SerializeField] private Color corAtivo = Color.green;

    private bool ativado;

    public void Configurar(ZonaDeQueda zona) => zonaDeQueda = zona;

    private void Reset() => GetComponent<Collider2D>().isTrigger = true;

    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (ativado || !outro.CompareTag("Player")) return;
        ativado = true;

        zonaDeQueda.DefinirRespawn(transform.position);
        if (visual != null) visual.color = corAtivo;
    }
}