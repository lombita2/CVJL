using System;
using System.Collections.Generic;

// Estas estructuras de datos están diseñadas para ser serializadas desde/hacia JSON.
// El atributo [Serializable] es esencial para la serialización de Unity.

[Serializable]
public class CharacterAppearance
{
    public string gender;
    public string skin_tone;
    public string hair_style;
    public float muscle_slider;
}

[Serializable]
public class CharacterStats
{
    public float strength;
    public float power;
    public float endurance;
    public float agility;
    public float technique;
    public float recovery_rate;
    public float social_chem;
    public float tech_iq;
    public float focus;
}

[Serializable]
public class CharacterStatus
{
    public int xp;
    public int level;
    public float energy;
    public float fatigue;
    public float money;
}

[Serializable]
public class Injury
{
    public string type;
    public int severity;
    public int days_remaining;
}

[Serializable]
public class Exercise
{
    public string exercise_id;
    public int sets_completed;
    public List<int> reps_per_set;
    public float weight_kg;
}

[Serializable]
public class TrainingSession
{
    public string session_id;
    public string date; // Usar string por simplicidad, se puede convertir a DateTime
    public string type; // ej. "fuerza", "cardio", "tecnica"
    public List<Exercise> exercises;
    public int duration_minutes;
    public int perceived_exertion; // RPE 1-10
}

[Serializable]
public class CharacterData
{
    public string id;
    public string name;
    public int age;
    public float height_m;
    public float base_weight_kg;
    public float muscle_mass_kg;
    public CharacterAppearance appearance;
    public CharacterStats stats;
    public CharacterStatus status;
    public List<Injury> injuries;
    public List<TrainingSession> training_history;
    // public List<Item> inventory; // Se implementará cuando se defina la clase Item.
}
