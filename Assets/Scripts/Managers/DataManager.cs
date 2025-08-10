using UnityEngine;
using System.IO;

// Usamos un Singleton para asegurar que solo haya una instancia del DataManager.
public class DataManager : MonoBehaviour
{
    public static DataManager Instance { get; private set; }

    public CharacterData characterData;
    private string saveFilePath;

    void Awake()
    {
        // Implementación del patrón Singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Hacemos que persista entre escenas
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // En Unity, los archivos para ser incluidos en el build deben estar en StreamingAssets.
        // Para la carga inicial, esta es la ruta correcta.
        // Para guardar partidas, se usaría Application.persistentDataPath.
        #if UNITY_EDITOR
            // Esta ruta funciona en el editor para facilitar las pruebas.
            saveFilePath = Path.Combine(Application.dataPath, "Data", "CharacterData", "julito.json");
        #else
            // Esta es la ruta correcta para un juego compilado.
            saveFilePath = Path.Combine(Application.streamingAssetsPath, "CharacterData", "julito.json");
        #endif

        LoadCharacterData();
    }

    public void LoadCharacterData()
    {
        if (File.Exists(saveFilePath))
        {
            string dataAsJson = File.ReadAllText(saveFilePath);
            // Usamos JsonUtility de Unity para deserializar el JSON en nuestras clases C#.
            characterData = JsonUtility.FromJson<CharacterData>(dataAsJson);
            Debug.Log("DataManager: Datos del personaje '" + characterData.name + "' cargados exitosamente.");
        }
        else
        {
            Debug.LogError("DataManager: No se pudo encontrar el archivo de datos en: " + saveFilePath);
            // Opcional: Crear un personaje por defecto si no se encuentra el archivo.
            // characterData = new CharacterData();
        }
    }

    // Un método para guardar el progreso se implementaría aquí.
    // public void SaveCharacterData()
    // {
    //     string dataAsJson = JsonUtility.ToJson(characterData, true);
    //     File.WriteAllText(saveFilePath, dataAsJson);
    //     Debug.Log("Datos guardados exitosamente.");
    // }
}
