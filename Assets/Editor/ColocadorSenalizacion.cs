using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

// Menú: FICCT > Crear senalizacion y ruta bloqueada
public static class ColocadorSenalizacion
{
    static readonly Vector3 O = new Vector3(0f, 0f, 40f);   // mismo origen que el edificio
    const float H = 3f;

    [MenuItem("FICCT/Crear senalizacion y ruta bloqueada")]
    public static void Crear()
    {
        Material matSenal = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materiales/SenalSalida.mat");
        if (matSenal == null)
        {
            EditorUtility.DisplayDialog("Falta el material", "Crea primero Assets/Materiales/SenalSalida.mat (Paso 3).", "OK");
            return;
        }

        Borrar("Senalizacion");
        Borrar("RutaBloqueada");

        // ---------- Señalización ----------
        GameObject sen = new GameObject("Senalizacion");
        Undo.RegisterCreatedObjectUndo(sen, "Crear senalizacion");
        Transform normales = Hijo(sen.transform, "LucesNormales");
        Transform emergencia = Hijo(sen.transform, "LucesEmergencia");
        Transform senales = Hijo(sen.transform, "Senales");

        for (int n = 0; n <= 4; n++)
        {
            float y = H * n + 2.6f;
            Color blanca = new Color(1f, 0.96f, 0.85f);
            Color roja = new Color(1f, 0.2f, 0.1f);

            CrearLuz(normales, "LuzNormal_P" + n + "_A", new Vector3(9f, y, 9f), blanca, 3f, 12f);
            CrearLuz(normales, "LuzNormal_P" + n + "_B", new Vector3(27f, y, 9f), blanca, 3f, 12f);
            CrearLuz(emergencia, "LuzEmergencia_P" + n + "_Oeste", new Vector3(3f, y, 9f), roja, 2.5f, 8f);
            CrearLuz(emergencia, "LuzEmergencia_P" + n + "_Este", new Vector3(33f, y, 9f), roja, 2.5f, 8f);

            if (n >= 1)
            {
                CrearSenal(senales, matSenal, "Senal_P" + n + "_Oeste", new Vector3(1f, H * n + 2.5f, 9f), "Oeste");
                CrearSenal(senales, matSenal, "Senal_P" + n + "_Este", new Vector3(35f, H * n + 2.5f, 9f), "Este");
            }
        }

        SenalizacionEmergencia comp = sen.AddComponent<SenalizacionEmergencia>();
        SerializedObject so = new SerializedObject(comp);
        so.FindProperty("luzNormales").objectReferenceValue = normales;
        so.FindProperty("luzEmergencia").objectReferenceValue = emergencia;
        so.ApplyModifiedProperties();

        // ---------- Ruta bloqueada ----------
        GameObject ruta = new GameObject("RutaBloqueada");
        Undo.RegisterCreatedObjectUndo(ruta, "Crear ruta bloqueada");

        // Derrumbe sobre el puente de la escalera oeste, piso 2 (y = 6).
        GameObject derrumbe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        derrumbe.name = "Derrumbe";
        derrumbe.transform.SetParent(ruta.transform, false);
        derrumbe.transform.position = O + new Vector3(-9f, 7.25f, 10.5f);
        derrumbe.transform.localScale = new Vector3(2f, 2.5f, 3.2f);
        derrumbe.GetComponent<Renderer>().sharedMaterial = MaterialDerrumbe();

        NavMeshObstacle obs = derrumbe.AddComponent<NavMeshObstacle>();
        obs.shape = NavMeshObstacleShape.Box;
        obs.center = Vector3.zero;
        obs.size = Vector3.one;
        obs.carving = true;
        derrumbe.SetActive(false);   // aparece cuando lo activa la corrutina

        RutaBloqueada rb = ruta.AddComponent<RutaBloqueada>();
        SerializedObject so2 = new SerializedObject(rb);
        so2.FindProperty("obstaculo").objectReferenceValue = derrumbe;
        so2.FindProperty("senalizacion").objectReferenceValue = comp;
        so2.ApplyModifiedProperties();

        Selection.activeGameObject = sen;
        Debug.Log("Senalizacion y ruta bloqueada creadas.");
    }

    static void Borrar(string nombre)
    {
        GameObject g = GameObject.Find(nombre);
        if (g != null) Undo.DestroyObjectImmediate(g);
    }

    static Transform Hijo(Transform padre, string nombre)
    {
        GameObject g = new GameObject(nombre);
        g.transform.SetParent(padre, false);
        return g.transform;
    }

    static void CrearLuz(Transform padre, string nombre, Vector3 pos, Color color, float intensidad, float rango)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        go.transform.position = O + pos;
        Light l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = color;
        l.intensity = intensidad;
        l.range = rango;
        l.shadows = LightShadows.None;
    }

    static void CrearSenal(Transform padre, Material mat, string nombre, Vector3 pos, string grupo)
    {
        GameObject c = GameObject.CreatePrimitive(PrimitiveType.Cube);
        c.name = nombre;
        c.transform.SetParent(padre, false);
        c.transform.position = O + pos;
        c.transform.localScale = new Vector3(0.1f, 0.4f, 1f);
        c.GetComponent<Renderer>().sharedMaterial = mat;
        Object.DestroyImmediate(c.GetComponent<Collider>());

        SenalSalida s = c.AddComponent<SenalSalida>();
        SerializedObject so = new SerializedObject(s);
        so.FindProperty("grupo").stringValue = grupo;
        so.ApplyModifiedProperties();
    }

    static Material MaterialDerrumbe()
    {
        string ruta = "Assets/Materiales/Derrumbe.mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (m != null) return m;

        m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.SetColor("_BaseColor", new Color(0.35f, 0.28f, 0.22f));
        AssetDatabase.CreateAsset(m, ruta);
        return m;
    }
}