using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class APIManager : MonoBehaviour
{
    private string apiUrl = "https://6907605db1879c890ed9963b.mockapi.io/player/1";

    public IEnumerator SavePlayerData(PlayerData data)
    {
        string jsonData = JsonUtility.ToJson(data);
        UnityWebRequest request = UnityWebRequest.Put(apiUrl, jsonData);
        request.method = "PUT";
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("Dados salvos com sucesso");
        }
        else
        {
            Debug.LogError("Erro ao carregar dados: " + request.error);
        }
    }

    public IEnumerator LoadPlayerData(System.Action<PlayerData> callback)
    {
        UnityWebRequest request = UnityWebRequest.Get(apiUrl);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            PlayerData data = JsonUtility.FromJson<PlayerData>(request.downloadHandler.text);
            callback(data);
        }
        else
        {
            Debug.LogError("Error ao carregar dados: " + request.error);
        }
    }
}
