using UnityEditor;
using UnityEngine;

// Menú: FICCT > Configurar 5 desorientados
// Deja 5 desorientados con puntos entre las personas ya creadas:
// 4 repartidos por los pisos y un personaje extra fijo en la oficina del decano (piso 3).
public static class ConfiguradorDesorientados
{
    static readonly Vector3 O = new Vector3(0f, 0f, 40f);   // mismo origen que el edificio

    [MenuItem("FICCT/Configurar 5 desorientados")]
    public static void Configurar()
    {
        // nombre de la persona, puntos
        (string, int)[] lista =
        {
            ("Persona_P1_3", 100),
            ("Persona_P2_3", 100),
            ("Persona_P3_3", 100),
            ("Persona_P4_3", 150),
        };

        foreach ((string nombre, int pts) in lista)
        {
            GameObject go = GameObject.Find(nombre);
            if (go == null) { Debug.LogWarning("No encuentro " + nombre); continue; }
            Marcar(go, pts);
        }

        // Personaje extra: se duplica una persona del piso 4 y se deja fija en el decanato.
        GameObject viejo = GameObject.Find("Persona_Extra");
        if (viejo != null) Undo.DestroyObjectImmediate(viejo);

        GameObject origen = GameObject.Find("Persona_P4_1");
        if (origen == null) { Debug.LogWarning("No encuentro Persona_P4_1 para duplicar."); return; }

        GameObject extra = Object.Instantiate(origen, origen.transform.parent);
        extra.name = "Persona_Extra";
        extra.transform.position = O + new Vector3(21f, 9f, 3f);   // oficina del decano, piso 3
        Undo.RegisterCreatedObjectUndo(extra, "Crear persona extra");
        Marcar(extra, 300);

        SerializedObject so = new SerializedObject(extra.GetComponent<PersonaEvacuando>());
        so.FindProperty("piso").intValue = 3;
        so.FindProperty("fija").boolValue = true;
        so.ApplyModifiedProperties();

        Debug.Log("5 desorientados configurados (4 repartidos + el extra de 300 puntos en el decanato).");
    }

    static void Marcar(GameObject go, int puntos)
    {
        PersonaEvacuando p = go.GetComponent<PersonaEvacuando>();
        SerializedObject so = new SerializedObject(p);
        so.FindProperty("desorientada").boolValue = true;
        so.FindProperty("puntos").intValue = puntos;
        so.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(p);
    }
}