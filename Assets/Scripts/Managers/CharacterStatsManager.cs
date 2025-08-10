using UnityEngine;

// Este script será un componente de Unity que se puede adjuntar a un GameObject (ej. "GameManager").
// Contiene toda la lógica para calcular la progresión del personaje.
public class CharacterStatsManager : MonoBehaviour
{
    // --- Parámetros de Balance (visibles en el Inspector de Unity) ---
    [Header("Ganancia Muscular")]
    [Tooltip("Constante principal para el cálculo de ganancia muscular. Ajustar para balance.")]
    public float k_muscle_gain = 0.0008f;

    [Header("Ganancia de XP")]
    [Tooltip("XP base para una sesión de entrenamiento estándar.")]
    public float base_xp_training = 40f;
    [Tooltip("Multiplicador de cómo la intensidad afecta la XP.")]
    public float intensity_xp_modifier = 0.5f;
    [Tooltip("Bonus de XP por foco alto (como porcentaje, 0.2 = 20%).")]
    public float focus_bonus_xp = 0.2f;

    [Header("Probabilidad de Lesión")]
    [Tooltip("Probabilidad base de lesión para cualquier acción.")]
    public float base_injury_prob = 0.005f; // 0.5%
    [Tooltip("Cuánto contribuye la fatiga (0-1) al riesgo de lesión.")]
    public float fatigue_injury_factor = 0.15f;
    [Tooltip("Penalización por levantar con mala técnica (ej. repetición fallada).")]
    public float poor_form_injury_penalty = 0.05f; // 5% de penalización plana
    [Tooltip("Reducción del riesgo de lesión por actividades de prehabilitación (0-1).")]
    public float prehab_injury_reduction = 0.02f;

    // --- Funciones de Cálculo Principales ---

    /// <summary>
    /// Calcula la masa muscular ganada en una sesión de entrenamiento.
    /// </summary>
    /// <param name="totalVolume">Suma de (series * reps * factor_carga) de la sesión.</param>
    /// <param name="averageIntensity">Promedio de % de 1RM usado en la sesión (0-1).</param>
    /// <param name="fatigue">Nivel de fatiga actual del personaje (0-1).</param>
    /// <returns>La cantidad de masa muscular ganada en kg.</returns>
    public float CalculateMuscleGain(float totalVolume, float averageIntensity, float fatigue)
    {
        // Fórmula: k * Volumen * Intensidad / (1 + Fatiga)
        // Una fatiga alta reduce severamente la ganancia muscular.
        if (fatigue >= 1.0f) return 0;
        return k_muscle_gain * totalVolume * averageIntensity / (1 + fatigue);
    }

    /// <summary>
    /// Calcula la XP ganada en una sesión de entrenamiento.
    /// </summary>
    /// <param name="intensity">Promedio de % de 1RM usado (0-1).</param>
    /// <param name="focus">Nivel de foco actual del personaje (0-1).</param>
    /// <returns>Total de puntos de XP ganados.</returns>
    public float CalculateXPGain(float intensity, float focus)
    {
        // Fórmula: XP_base * (1 + intensidad * modificador) * (1 + bonus_foco)
        float focusMultiplier = (focus > 0.8f) ? focus_bonus_xp : 0f; // Bonus solo si está muy concentrado
        return base_xp_training * (1 + intensity * intensity_xp_modifier) * (1 + focusMultiplier);
    }

    /// <summary>
    /// Calcula la probabilidad de lesionarse durante un levantamiento pesado.
    /// </summary>
    /// <param name="fatigue">Fatiga actual (0-1).</param>
    /// <param name="hasPoorForm">True si la repetición falló o la técnica fue mala.</param>
    /// <param name="prehabEffectiveness">Efectividad de la prehabilitación (0-1).</param>
    /// <returns>Una probabilidad de 0 a 1.</returns>
    public float CalculateInjuryProbability(float fatigue, bool hasPoorForm, float prehabEffectiveness)
    {
        // Fórmula: P_lesion = prob_base + fatiga*α + mala_tecnica*β - prehab*γ
        float injuryProb = base_injury_prob;
        injuryProb += fatigue * fatigue_injury_factor;
        if (hasPoorForm)
        {
            injuryProb += poor_form_injury_penalty;
        }
        injuryProb -= prehabEffectiveness * prehab_injury_reduction;

        // Limita la probabilidad entre 0 y un máximo (ej. 95%)
        return Mathf.Clamp(injuryProb, 0f, 0.95f);
    }
}
