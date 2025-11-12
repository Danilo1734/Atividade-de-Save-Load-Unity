using UnityEngine.SceneManagement;
using UnityEngine;

public class SceenController : MonoBehaviour
{

    public void CarregarCenaJogo()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void ReniciarCenaAtual()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void SairDoJogo()
    {
        Application.Quit();
        Debug.Log("Jogo encerrado.");
    }
}
