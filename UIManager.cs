using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Text infoText;
    public PlayerController player;

    // Update is called once per frame
    void Update()
    {
        if (player != null || infoText == null)
            return;
        {
            infoText.text = 
                $"Vida: {player.vida}\n" +
                $"Itens: {player.quantidadeItens}\n" +
                $"Posição: ({player.transform.position.x:F1}, {player.transform.position.y:F1})";
        }
    }
}
