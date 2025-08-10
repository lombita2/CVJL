using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // Referencias a otros gestores para un acceso centralizado y controlado.
    // En el editor de Unity, estas variables se pueden arrastrar y soltar.
    [Header("Managers")]
    [SerializeField] private DataManager dataManager;
    [SerializeField] private CharacterStatsManager statsManager;
    [SerializeField] private CalendarManager calendarManager;

    // Propiedades públicas para acceder a los gestores de forma segura (solo lectura)
    public DataManager Data => dataManager;
    public CharacterStatsManager Stats => statsManager;
    public CalendarManager Calendar => calendarManager;

    void Awake()
    {
        // Implementación del patrón Singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Validar que todos los gestores necesarios están asignados en el editor.
        if (dataManager == null || statsManager == null || calendarManager == null)
        {
            Debug.LogError("GameManager: ¡Falta uno o más gestores! Por favor, asígnalos en el Inspector de Unity.");
        }
    }

    void Start()
    {
        Debug.Log("GameManager: Inicializado. Todos los sistemas están listos. El juego puede comenzar.");
        // Aquí es donde se podría iniciar la lógica principal del juego,
        // como mostrar el menú principal o la pantalla del calendario.
    }
}
