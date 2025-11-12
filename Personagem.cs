using UnityEditor.Connect;
using UnityEngine;

public class Personagem : MonoBehaviour
{

    [Header("Atributos do Personagem")]
    public string nome;
    public int vida = 100;

    public virtual void TomarDano(int dano)
    {
        vida -= dano;
        Debug.Log(nome + " tomou " + dano + " de dano. Vida restante: " + vida);

        if (vida <= 0)
        {
            Morrer();
        }
    }

    public virtual void Morrer()
    {
        Debug.Log(nome + " Morreu!");
    }
}
