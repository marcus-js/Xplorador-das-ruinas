using UnityEngine;

/// Cria paredes invisíveis (colliders sem sprite) nas bordas do cenário.
/// A mesma área é usada pela câmera para não mostrar o vazio.
public class LevelBounds : MonoBehaviour
{
    [SerializeField] private Vector2 centro = new Vector2(40f, 5f);
    [SerializeField] private Vector2 tamanho = new Vector2(100f, 30f);
    [SerializeField] private float espessura = 2f;
    [SerializeField] private bool criarTeto = true;

    public Rect Area => new Rect(centro - tamanho / 2f, tamanho);

    private void Awake()
    {
        float meioX = tamanho.x / 2f;
        float meioY = tamanho.y / 2f;

        CriarParede("Limite_Esquerdo", centro + new Vector2(-meioX - espessura / 2f, 0), new Vector2(espessura, tamanho.y + espessura * 2));
        CriarParede("Limite_Direito",  centro + new Vector2( meioX + espessura / 2f, 0), new Vector2(espessura, tamanho.y + espessura * 2));
        if (criarTeto)
            CriarParede("Limite_Teto", centro + new Vector2(0, meioY + espessura / 2f), new Vector2(tamanho.x, espessura));
    }

    private void CriarParede(string nome, Vector2 posicao, Vector2 dimensao)
    {
        GameObject parede = new GameObject(nome);
        parede.transform.SetParent(transform);
        parede.transform.position = posicao;

        BoxCollider2D col = parede.AddComponent<BoxCollider2D>(); // sem SpriteRenderer = invisível
        col.size = dimensao;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(centro, tamanho);
    }
}