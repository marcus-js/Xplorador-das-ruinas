using UnityEngine;

/// Trigger no fundo do mapa: se o jogador cair, volta ao último checkpoint.
[RequireComponent(typeof(Collider2D))]
public class ZonaDeQueda : MonoBehaviour
{
    [SerializeField] private Transform pontoRespawn; // ponto inicial

    private Vector3 respawnAtual;

    private void Reset() => GetComponent<Collider2D>().isTrigger = true;

    private void Start()
    {
        if (respawnAtual == Vector3.zero && pontoRespawn != null)
            respawnAtual = pontoRespawn.position;
    }

    public void DefinirRespawn(Vector3 posicao) => respawnAtual = posicao;

    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (!outro.CompareTag("Player")) return;
        outro.transform.position = respawnAtual;
        var rb = outro.attachedRigidbody;
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }
}