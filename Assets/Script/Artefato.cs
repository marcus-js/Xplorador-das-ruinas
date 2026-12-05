using UnityEngine;

/// Item coletável. O Collider2D deve estar com "Is Trigger" marcado.
[RequireComponent(typeof(Collider2D))]
public class Artefato : MonoBehaviour
{
    [SerializeField] private float amplitude = 0.15f;
    [SerializeField] private float frequencia = 2f;
    [SerializeField] private AudioClip somColeta;

    private Vector3 posicaoInicial;
    private bool coletado;

    private void Reset() => GetComponent<Collider2D>().isTrigger = true;

    private void Start() => posicaoInicial = transform.position;

    private void Update()
    {
        // Flutuação para chamar atenção do jogador
        float y = Mathf.Sin(Time.time * frequencia) * amplitude;
        transform.position = posicaoInicial + new Vector3(0, y, 0);
    }

    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (coletado || !outro.CompareTag("Player")) return;
        coletado = true;

        if (somColeta != null)
            AudioSource.PlayClipAtPoint(somColeta, transform.position);

        GameManager.Instancia.RegistrarColeta();
        Destroy(gameObject);
    }
}