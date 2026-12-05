using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instancia { get; private set; }

    [SerializeField] private int totalArtefatos = 10;
    [SerializeField] private TMP_Text textoContador;
    [SerializeField] private GameObject painelVitoria;

    private int coletados;

    private void Awake()
    {
        Instancia = this;
        // Conta automaticamente os artefatos da cena
        int naCena = FindObjectsOfType<Artefato>().Length;
        if (naCena > 0) totalArtefatos = naCena;
        if (painelVitoria != null) painelVitoria.SetActive(false);
        AtualizarUI();
    }

    public void RegistrarColeta()
    {
        coletados++;
        AtualizarUI();

        if (coletados >= totalArtefatos && painelVitoria != null)
            painelVitoria.SetActive(true);
    }

    private void AtualizarUI()
    {
        if (textoContador != null)
            textoContador.text = $"Artefatos: {coletados}/{totalArtefatos}";
    }
}