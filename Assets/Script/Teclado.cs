using UnityEngine;
using UnityEngine.InputSystem;

// Lê os comandos antes do controlador do jogador.
[DefaultExecutionOrder(-10)]
public class Teclado : MonoBehaviour
{
    public bool esquerda;
    public bool direita;
    public bool pulando;
    public bool pulouAgora;
    public bool soltouPulo;

    private void Update()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null) return;

        esquerda = teclado.aKey.isPressed;
        direita = teclado.dKey.isPressed;
        pulando = teclado.spaceKey.isPressed || teclado.wKey.isPressed;
        pulouAgora = teclado.spaceKey.wasPressedThisFrame || teclado.wKey.wasPressedThisFrame;
        soltouPulo = teclado.spaceKey.wasReleasedThisFrame || teclado.wKey.wasReleasedThisFrame;
    }
}
