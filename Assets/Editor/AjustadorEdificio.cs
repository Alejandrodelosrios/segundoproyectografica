using UnityEditor;
using UnityEngine;

// Menú: FICCT > Ajustar edificio
// Quita la escalera oeste, lleva el derrumbe a la escalera interior, rehace los ascensores,
// agrega bancas, ventanilla, sala de docentes, alarmas y extintores por piso.
public static class AjustadorEdificio
{
    static readonly Vector3 O = new Vector3(0f, 0f, 40f);   // mismo origen que el edificio
    const float H = 3f;
    const int Pisos = 5;

    [MenuItem("FICCT/Ajustar edificio")]
    public static void Ajustar()
    {
        GameObject edificio = GameObject.Find("EdificioFICCT");
        if (edificio == null)
        {
            EditorUtility.DisplayDialog("Falta el edificio", "No encuentro EdificioFICCT en la escena.", "OK");
            return;
        }
        Transform ed = edificio.transform;

        QuitarEscaleraOeste();
        MoverDerrumbe();
        MoverSenales();
        Ascensores(ed);
        Bancas(ed);
        PlantaBaja(ed);
        Alarmas();
        Extintores();

        Debug.Log("Edificio ajustado. Haz Bake del NavMesh y guarda la escena.");
    }

    // ---------- Escalera oeste, derrumbe y señales ----------

    static void QuitarEscaleraOeste()
    {
        Borrar("Escalera_Oeste");

        GameObject pared = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Pared_6m.prefab");
        if (pared == null) return;

        // Las puertas del oeste de los pisos 1-4 ya no dan a ninguna escalera: se cierran con pared.
        for (int n = 1; n < Pisos; n++)
        {
            GameObject puerta = GameObject.Find("P" + n + "_PuertaOeste");
            if (puerta == null) continue;

            Transform padre = puerta.transform.parent;
            Vector3 pos = puerta.transform.position;
            Undo.DestroyObjectImmediate(puerta);

            GameObject p = (GameObject)PrefabUtility.InstantiatePrefab(pared, padre);
            p.transform.position = pos;
            p.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            p.name = "P" + n + "_ParedOeste";
            Undo.RegisterCreatedObjectUndo(p, "Pared oeste");
        }
    }

    static void MoverDerrumbe()
    {
        RutaBloqueada ruta = Object.FindAnyObjectByType<RutaBloqueada>();
        if (ruta == null)
        {
            Debug.LogWarning("No encuentro RutaBloqueada. Ejecuta antes FICCT > Crear senalizacion y ruta bloqueada.");
            return;
        }

        SerializedObject so = new SerializedObject(ruta);
        GameObject derrumbe = so.FindProperty("obstaculo").objectReferenceValue as GameObject;
        if (derrumbe != null)
        {
            Undo.RecordObject(derrumbe.transform, "Mover derrumbe");
            // Tramo de bajada de la escalera interior, justo al llegar al piso 2 (y = 6).
            derrumbe.transform.position = O + new Vector3(10.5f, 6.2f, 5f);
            derrumbe.transform.rotation = Quaternion.identity;
            derrumbe.transform.localScale = new Vector3(3.2f, 2f, 1.4f);
        }
        so.FindProperty("grupoSenales").stringValue = "Interior";
        so.ApplyModifiedProperties();
    }

    static void MoverSenales()
    {
        for (int n = 1; n < Pisos; n++)
        {
            GameObject s = GameObject.Find("Senal_P" + n + "_Oeste");
            if (s == null) s = GameObject.Find("Senal_P" + n + "_Interior");
            if (s == null) continue;

            Undo.RecordObject(s.transform, "Mover senal");
            s.transform.position = O + new Vector3(9f, H * n + 2.5f, 6.2f);   // sobre la boca de la escalera
            s.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            s.name = "Senal_P" + n + "_Interior";

            SenalSalida comp = s.GetComponent<SenalSalida>();
            if (comp != null)
            {
                SerializedObject so = new SerializedObject(comp);
                so.FindProperty("grupo").stringValue = "Interior";
                so.ApplyModifiedProperties();
            }
        }

        GameObject salida = GameObject.Find("Marcador_Salida");
        if (salida != null)
        {
            Undo.RecordObject(salida.transform, "Mover salida");
            salida.transform.position = O + new Vector3(35.2f, H * 2 + 2.4f, 9f);   // sobre la puerta este, piso 2
        }
    }

    // ---------- Ascensores más cuadrados ----------

    static void Ascensores(Transform ed)
    {
        Borrar("Ascensores");
        Material oscuro = Mat("AscensorOscuro", new Color(0.13f, 0.15f, 0.2f));
        Material beige = Mat("AscensorPuerta", new Color(0.78f, 0.72f, 0.55f));
        Material vidrio = Mat("VidrioPuerta", new Color(0.6f, 0.8f, 0.9f));

        Transform asc = Raiz(ed, "Ascensores");
        for (int n = 0; n < Pisos; n++)
        {
            float y = H * n;
            // Bloque cuadrado de 4 x 3 m, al frente de la escalera (z 15-18).
            Caja(asc, oscuro, "Ascensor_P" + n, new Vector3(9f, y + 1.5f, 16.5f), new Vector3(4f, 3f, 3f));
            for (int k = 0; k < 2; k++)
                Caja(asc, beige, "PuertaAscensor_P" + n + "_" + k, new Vector3(8.2f + 1.6f * k, y + 1.1f, 14.97f),
                    new Vector3(1.3f, 2.2f, 0.06f), false);

            // Puertas de vidrio pequeñas a ambos lados del ascensor (pisos 1-4).
            if (n >= 1)
            {
                Caja(asc, vidrio, "Vidrio_Izq_P" + n, new Vector3(6.5f, y + 1.2f, 14.97f), new Vector3(0.9f, 2.2f, 0.06f), false);
                Caja(asc, vidrio, "Vidrio_Der_P" + n, new Vector3(11.5f, y + 1.2f, 14.97f), new Vector3(0.9f, 2.2f, 0.06f), false);
            }
        }
    }

    // ---------- Bancas ----------

    static void Bancas(Transform ed)
    {
        Borrar("Bancas");
        Material madera = Mat("BancaMadera", new Color(0.35f, 0.2f, 0.1f));
        Transform b = Raiz(ed, "Bancas");

        // Planta baja: 3 bancas largas cerca de los ascensores.
        for (int k = 0; k < 3; k++)
            Caja(b, madera, "Banca_P0_" + (k + 1), new Vector3(14f + 5f * k, 0.25f, 15.5f), new Vector3(2.6f, 0.5f, 0.55f));

        // Pisos 1 y 2: una banca al final del pasillo.
        for (int n = 1; n <= 2; n++)
            Caja(b, madera, "Banca_P" + n, new Vector3(2.5f, H * n + 0.25f, 9f), new Vector3(0.55f, 0.5f, 2.6f));
    }

    // ---------- Planta baja: ventanilla y sala de docentes ----------

    static void PlantaBaja(Transform ed)
    {
        Borrar("VentanillaYSalaDocente");
        Material mostrador = Mat("Ventanilla", new Color(0.45f, 0.5f, 0.55f));
        Material muro = Mat("SalaDocente", new Color(0.8f, 0.78f, 0.72f));
        Transform t = Raiz(ed, "VentanillaYSalaDocente");

        // Ventanilla junto a la entrada, y la sala de docentes cerca de las escaleras (bloque sólido).
        Caja(t, mostrador, "Ventanilla", new Vector3(2.5f, 0.55f, 4.5f), new Vector3(0.6f, 1.1f, 3f));
        Caja(t, muro, "SalaDocente", new Vector3(17f, 1.5f, 2.8f), new Vector3(8f, 3f, 5f));

        // El tapete verde de la entrada se corre para que no quede dentro de la sala.
        GameObject tapete = GameObject.Find("TapeteVerde");
        if (tapete != null)
        {
            Undo.RecordObject(tapete.transform, "Mover tapete");
            tapete.transform.position = O + new Vector3(30f, 0.03f, 2.5f);
        }
    }

    // ---------- Alarmas y extintores por piso ----------

    static void Alarmas()
    {
        GameObject original = GameObject.Find("Marcador_Alarma");
        if (original == null) { Debug.LogWarning("No encuentro Marcador_Alarma."); return; }

        // La original queda en el piso 2, a un lado del ascensor.
        Undo.RecordObject(original.transform, "Mover alarma");
        original.transform.position = O + new Vector3(13f, H * 2 + 1.4f, 17.6f);

        foreach (int n in new[] { 1, 3, 4 })
        {
            string nombre = "Marcador_Alarma_P" + n;
            GameObject a = GameObject.Find(nombre);
            if (a == null)
            {
                a = Object.Instantiate(original, original.transform.parent);
                a.name = nombre;
                Undo.RegisterCreatedObjectUndo(a, "Copiar alarma");
            }
            a.transform.position = O + new Vector3(13f, H * n + 1.4f, 17.6f);
        }
    }

    static void Extintores()
    {
        GameObject original = GameObject.Find("ExtintorItem");
        if (original == null) { Debug.LogWarning("No encuentro ExtintorItem."); return; }

        // Ya hay extintores en la planta baja, el piso 1 y el piso 2: se agregan el 3 y el 4.
        foreach (int n in new[] { 3, 4 })
        {
            string nombre = "ExtintorItem_P" + n;
            GameObject e = GameObject.Find(nombre);
            if (e == null)
            {
                e = Object.Instantiate(original, original.transform.parent);
                e.name = nombre;
                Undo.RegisterCreatedObjectUndo(e, "Copiar extintor");
            }
            e.transform.position = O + new Vector3(4f, H * n + 0.4f, 7f);
        }
    }

    // ---------- Ayudas ----------

    static void Borrar(string nombre)
    {
        GameObject g = GameObject.Find(nombre);
        if (g != null) Undo.DestroyObjectImmediate(g);
    }

    static Transform Raiz(Transform padre, string nombre)
    {
        GameObject g = new GameObject(nombre);
        g.transform.SetParent(padre, false);
        Undo.RegisterCreatedObjectUndo(g, "Crear " + nombre);
        return g.transform;
    }

    static GameObject Caja(Transform padre, Material mat, string nombre, Vector3 centro, Vector3 tam, bool conCollider = true)
    {
        GameObject c = GameObject.CreatePrimitive(PrimitiveType.Cube);
        c.name = nombre;
        c.transform.SetParent(padre, false);
        c.transform.position = O + centro;
        c.transform.localScale = tam;
        c.GetComponent<Renderer>().sharedMaterial = mat;
        if (!conCollider) Object.DestroyImmediate(c.GetComponent<Collider>());
        return c;
    }

    static Material Mat(string nombre, Color color)
    {
        string ruta = "Assets/Materiales/" + nombre + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (m != null) return m;
        m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.SetColor("_BaseColor", color);
        AssetDatabase.CreateAsset(m, ruta);
        return m;
    }
}