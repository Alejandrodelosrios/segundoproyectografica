using UnityEditor;
using UnityEngine;

// Menús: FICCT > Colocar emergencia   y   FICCT > Crear 20 personas
public static class ColocadorEmergencia
{
    static readonly Vector3 O = new Vector3(0f, 0f, 40f);   // mismo origen que el edificio
    const float H = 3f;

    // x, z locales dentro del edificio (x 0-36, z 0-18). El pasillo está en z 6-12.
    static void Poner(string nombre, int piso, float x, float z, float dy = 0f)
    {
        GameObject go = GameObject.Find(nombre);
        if (go == null) { Debug.LogWarning("No encuentro " + nombre); return; }
        Undo.RecordObject(go.transform, "Colocar " + nombre);
        go.transform.position = O + new Vector3(x, H * piso + dy, z);
    }

    [MenuItem("FICCT/Colocar emergencia")]
    public static void Colocar()
    {
        Poner("Jugador", 2, 6f, 9f, 0.2f);

        // Fuegos: dos al empezar y tres que aparecen con el tiempo.
        Poner("Fuego_1", 2, 15f, 3f);     // aula sur del piso 2
        Poner("Fuego_2", 2, 21f, 15f);    // aula norte del piso 2
        Poner("Fuego_3", 2, 22f, 9f);     // pasillo piso 2 (corta el paso al este)
        Poner("Fuego_4", 3, 14f, 9f);     // pasillo piso 3
        Poner("Fuego_5", 1, 30f, 9f);     // pasillo piso 1

        Poner("Marcador_Alarma", 2, 10f, 17.6f, 1.4f);   // pared norte del piso 2
        Poner("Marcador_Salida", 2, 0.8f, 9f, 2.4f);     // sobre la puerta oeste del piso 2

        // Extintores: el original y dos copias.
        Poner("ExtintorItem", 2, 4f, 7f, 0.4f);
        Copiar("ExtintorItem", "ExtintorItem_2");
        Poner("ExtintorItem_2", 1, 32f, 11f, 0.4f);
        Copiar("ExtintorItem", "ExtintorItem_3");
        Poner("ExtintorItem_3", 0, 2f, 7f, 0.4f);

        Debug.Log("Emergencia colocada.");
    }

    static void Copiar(string original, string copia)
    {
        if (GameObject.Find(copia) != null) return;
        GameObject o = GameObject.Find(original);
        if (o == null) return;
        GameObject c = Object.Instantiate(o, o.transform.parent);
        c.name = copia;
        Undo.RegisterCreatedObjectUndo(c, "Copiar extintor");
    }

    [MenuItem("FICCT/Crear 20 personas")]
    public static void CrearPersonas()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Persona.prefab");
        if (prefab == null)
        {
            EditorUtility.DisplayDialog("Falta el prefab", "No encuentro Assets/Prefabs/Persona.prefab.", "OK");
            return;
        }

        GameObject viejo = GameObject.Find("Personas");
        if (viejo != null) Undo.DestroyObjectImmediate(viejo);
        GameObject raiz = new GameObject("Personas");
        Undo.RegisterCreatedObjectUndo(raiz, "Crear personas");

        Vector2[] sitios =
        {
            new Vector2(9f, 9f), new Vector2(27f, 9f), new Vector2(9f, 3f),
            new Vector2(21f, 15f), new Vector2(33f, 3f), new Vector2(15f, 15f),
        };

        for (int piso = 1; piso <= 4; piso++)
        {
            for (int k = 0; k < 5; k++)
            {
                Vector2 s = sitios[(k + piso) % 6];
                GameObject p = (GameObject)PrefabUtility.InstantiatePrefab(prefab, raiz.transform);
                p.transform.position = O + new Vector3(s.x, H * piso, s.y);
                p.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
                p.name = "Persona_P" + piso + "_" + (k + 1);

                // Las 3 heridas (pisos 1, 2 y 3) se quedan quietas hasta que el jugador las guíe.
                bool herida = k == 2 && piso <= 3;
                PersonaEvacuando comp = p.GetComponent<PersonaEvacuando>();
                SerializedObject so = new SerializedObject(comp);
                so.FindProperty("piso").intValue = piso;
                so.FindProperty("desorientada").boolValue = herida;
                so.ApplyModifiedProperties();
                PrefabUtility.RecordPrefabInstancePropertyModifications(comp);
            }
        }
        Debug.Log("20 personas creadas.");
    }
}