using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.Networking;

public class PlayerController : MonoBehaviour
{
    public float vida = 100f;
    public int quantidadeItens = 0;
    public float speed = 5f;
    public GameObject mensagemAutoSave;
    public GameObject menuPause;

    private APIManager apiManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        apiManager = FindFirstObjectByType<APIManager>();
        StartCoroutine(apiManager.LoadPlayerData(ApplyLoadedData));
    }

    // Update is called once per frame
    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        transform.Translate(new Vector3(h, 0, v) * speed * Time.deltaTime);

        if(Input.GetKeyDown(KeyCode.Escape))
        {
            menuPause.SetActive(!menuPause.activeSelf);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Item"))
        {
            quantidadeItens++;
            vida = Mathf.Min(vida + 10f, 100f);
            Destroy(other.gameObject);
            StartCoroutine(AutoSave());
        }
        else if (other.CompareTag("Enemy"))
        {
            vida -= 20f;
            Destroy(other.gameObject);
            StartCoroutine(AutoSave());
        }
    }

    IEnumerator AutoSave()
    {
        mensagemAutoSave.SetActive(true);
        yield return apiManager.SavePlayerData(GetPlayerData());
        yield return new WaitForSeconds(2f);
        mensagemAutoSave.SetActive(false);
    }

    PlayerData GetPlayerData()
    {
        return new PlayerData
        {
            vida = vida,
            quantidadeItens = quantidadeItens,
            posicaoX = transform.position.x,
            posicaoY = transform.position.y,
            posicaoZ = transform.position.z
        };
    }

    void ApplyLoadedData(PlayerData data)
    {
        vida = data.vida;
        quantidadeItens = data.quantidadeItens;
        transform.position = new Vector3(data.posicaoX, data.posicaoY, data.posicaoZ);
    }

    public void RecarregarCena()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
