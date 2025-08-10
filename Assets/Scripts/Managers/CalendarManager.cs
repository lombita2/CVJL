using UnityEngine;
using System.Collections.Generic;
using System;

// Define el tipo de evento del calendario
public enum CalendarEventType
{
    Work_Municipal,
    Work_Peluqueria,
    Training,
    Social,
    Rest
}

// Representa un único evento en el calendario
[Serializable]
public class CalendarEvent
{
    public string eventName;
    public CalendarEventType eventType;
    public int startDay; // 0 = Lunes, 1 = Martes, etc. (Domingo es 6)
    public int startHour; // 0-23
    public int durationHours;

    public int EndHour => startHour + durationHours;
}

// Gestiona todos los eventos del calendario semanal
public class CalendarManager : MonoBehaviour
{
    public static CalendarManager Instance { get; private set; }

    // Lista de todos los eventos programados para la semana
    public List<CalendarEvent> weeklySchedule = new List<CalendarEvent>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        InitializeFixedSchedule();
    }

    // Añade los eventos fijos de Julito al calendario
    private void InitializeFixedSchedule()
    {
        // Trabajo Municipal: Lunes(0) a Viernes(4), 8:00 - 14:00 (6 horas)
        for (int day = 0; day <= 4; day++)
        {
            weeklySchedule.Add(new CalendarEvent {
                eventName = "Trabajo Municipal",
                eventType = CalendarEventType.Work_Municipal,
                startDay = day,
                startHour = 8,
                durationHours = 6
            });
        }

        // Peluquería: Miércoles(2), Viernes(4), Sábado(5), 15:00 - 20:00 (5 horas)
        weeklySchedule.Add(new CalendarEvent { eventName = "Peluquería", eventType = CalendarEventType.Work_Peluqueria, startDay = 2, startHour = 15, durationHours = 5 });
        weeklySchedule.Add(new CalendarEvent { eventName = "Peluquería", eventType = CalendarEventType.Work_Peluqueria, startDay = 4, startHour = 15, durationHours = 5 });
        weeklySchedule.Add(new CalendarEvent { eventName = "Peluquería", eventType = CalendarEventType.Work_Peluqueria, startDay = 5, startHour = 15, durationHours = 5 });

        Debug.Log("CalendarManager: Horario fijo inicializado con " + weeklySchedule.Count + " eventos.");
    }

    // Intenta añadir un nuevo evento al calendario
    public bool SchedulePlayerActivity(CalendarEvent newEvent)
    {
        if (CheckForConflict(newEvent))
        {
            Debug.LogWarning("CalendarManager: Conflicto de horario. No se puede añadir '" + newEvent.eventName + "'.");
            return false;
        }

        weeklySchedule.Add(newEvent);
        Debug.Log("CalendarManager: '" + newEvent.eventName + "' añadido al calendario el día " + newEvent.startDay + " a las " + newEvent.startHour + ":00.");
        // Opcional: Ordenar la lista por día y hora para mantenerla organizada
        weeklySchedule.Sort((a, b) => a.startDay == b.startDay ? a.startHour.CompareTo(b.startHour) : a.startDay.CompareTo(b.startDay));
        return true;
    }

    // Comprueba si un nuevo evento se solapa con los existentes
    private bool CheckForConflict(CalendarEvent newEvent)
    {
        foreach (var existingEvent in weeklySchedule)
        {
            if (newEvent.startDay == existingEvent.startDay)
            {
                // Comprueba si hay solapamiento en las horas.
                // Un conflicto ocurre si el tiempo de inicio o fin de un evento está dentro de otro.
                bool startsDuring = newEvent.startHour >= existingEvent.startHour && newEvent.startHour < existingEvent.EndHour;
                bool endsDuring = newEvent.EndHour > existingEvent.startHour && newEvent.EndHour <= existingEvent.EndHour;
                bool spansOver = newEvent.startHour <= existingEvent.startHour && newEvent.EndHour >= existingEvent.EndHour;

                if (startsDuring || endsDuring || spansOver)
                {
                    return true;
                }
            }
        }
        return false;
    }
}
