using UnityEngine;
using UnityEngine.UI; // Requerido para elementos de UI como Text, Buttons, etc.

// Este script controlará la lógica de la interfaz de usuario para el calendario.
public class CalendarUI : MonoBehaviour
{
    // Futura referencia al CalendarManager para obtener los datos de los eventos.
    // [SerializeField] private CalendarManager calendarManager;

    // Futuras referencias a los prefabs y contenedores de la UI.
    // [SerializeField] private GameObject dayPanelPrefab;
    // [SerializeField] private Transform calendarGridContainer;

    void Start()
    {
        // Nos aseguramos de que el CalendarManager exista antes de intentar usarlo.
        if (CalendarManager.Instance != null)
        {
            Debug.Log("CalendarUI: Conectado al CalendarManager. Dibujando vista semanal en la consola...");
            DrawWeekViewInConsole();
        }
        else
        {
            Debug.LogError("CalendarUI: No se pudo encontrar una instancia de CalendarManager.");
        }
    }

    /// <summary>
    /// Dibuja una representación de texto de la semana en la consola de depuración.
    /// Esta es una prueba de integración para verificar la comunicación de datos.
    /// </summary>
    void DrawWeekViewInConsole()
    {
        Debug.Log("--- INICIO DEL CALENDARIO SEMANAL (SIMULADO) ---");

        if (CalendarManager.Instance.weeklySchedule.Count == 0)
        {
            Debug.Log("El calendario está vacío.");
        }
        else
        {
            // Usamos un simple bucle para imprimir cada evento.
            foreach (var calEvent in CalendarManager.Instance.weeklySchedule)
            {
                string dayOfWeek = ((DayOfWeek)calEvent.startDay).ToString(); // Convertir int a día
                Debug.Log($"EVENTO: {calEvent.eventName} | DÍA: {dayOfWeek} | HORA: {calEvent.startHour}:00 - {calEvent.EndHour}:00");
            }
        }

        Debug.Log("--- FIN DEL CALENDARIO SEMANAL (SIMULADO) ---");
    }

    /// <summary>
    /// Método futuro que se llamaría al hacer clic en un hueco libre del calendario.
    /// </summary>
    /// <param name="day">El día seleccionado (0-6)</param>
    /// <param name="hour">La hora seleccionada (0-23)</param>
    public void OnTimeSlotClick(int day, int hour)
    {
        // Lógica para abrir un menú contextual que permita programar una nueva actividad.
        Debug.Log($"Click en el hueco del día {day} a la hora {hour}.");
    }
}
