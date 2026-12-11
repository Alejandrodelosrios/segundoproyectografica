using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Menú: FICCT > Agregar escalera interior y ascensores
public static class ColocadorInterior
{
    static readonly Vector3 O = new Vector3(0f, 0f, 40f);   // mismo origen que el edificio
    const float H = 3f;
    const int Pisos = 5;
    const bool AscensorPlantaBaja = true;   // pon false si ya tienes tus ascensores en planta baja

    // Escalera: módulo x 6-12, z 0-6.  Ascensores: x 6-12, z 12-18 (al frente, al otro lado del pasillo).
    [MenuItem("FICCT/Agregar escalera interior y ascensores")]
    public static void Agregar()
    {
        GameObject edificio = GameObject.Find("EdificioFICCT");
        if (edificio == null)
        {
            EditorUtility.DisplayDialog("Falta el edificio", "No encuentro EdificioFICCT en la escena.", "OK");
            return;
        }

        Borrar("EscaleraInterior");
        Borrar("Ascensores");
        Borrar("DetallesPlantaBaja");

        AbrirHueco(edificio.transform);

        Material granito = Mat("Granito", new Color(0.45f, 0.40f, 0.35f));
        Material oscuro = Mat("AscensorOscuro", new Color(0.13f, 0.15f, 0.2f));
        Material beige = Mat("AscensorPuerta", new Color(0.78f, 0.72f, 0.55f));
        Material verde = Mat("TapeteVerde", new Color(0.2f, 0.4f, 0.3f));
        Material naranja = Mat("BasureroNaranja", new Color(0.9f, 0.4f, 0.1f));

        // ---------- Escalera interior en U ----------
        Transform esc = Raiz(edificio.transform, "EscaleraInterior");
        for (int n = 0; n < Pisos - 1; n++)
        {
            float y = H * n;
            // Tramo A (x 6-9): del pasillo (z 6) hasta el descanso (z 1.5), sube 1.5 m.
            Rampa(esc, granito, "TramoA_" + n, new Vector3(7.5f, y, 6f), new Vector3(7.5f, y + 1.5f, 1.5f), 3f);
            // Descanso a mitad de piso.
            Caja(esc, granito, "Descanso_" + n, new Vector3(9f, y + 1.4f, 1f), new Vector3(5.6f, 0.2f, 1.2f), Quaternion.identity);
            // Tramo B (x 9-12): del descanso de vuelta al pasillo del piso siguiente.
            Rampa(esc, granito, "TramoB_" + n, new Vector3(10.5f, y + 1.5f, 1.5f), new Vector3(10.5f, y + 3f, 6f), 3f);
        }

        // ---------- Ascensores, al frente de la escalera ----------
        Transform asc = Raiz(edificio.transform, "Ascensores");
        for (int n = 0; n < Pisos; n++)
        {
            if (n == 0 && !AscensorPlantaBaja) continue;
            float y = H * n;
            Caja(asc, oscuro, "Ascensor_P" + n, new Vector3(8f, y + 1.4f, 17.4f), new Vector3(3.2f, 2.8f, 0.8f), Quaternion.identity);
            for (int k = 0; k < 2; k++)
                Caja(asc, beige, "PuertaAscensor_P" + n + "_" + k, new Vector3(7.2f + 1.6f * k, y + 1.2f, 16.97f),
                    new Vector3(1.2f, 2.2f, 0.06f), Quaternion.identity, false);
        }

        // ---------- Detalles de planta baja ----------
        Transform det = Raiz(edificio.transform, "DetallesPlantaBaja");
        Caja(det, verde, "TapeteVerde", new Vector3(18f, 0.03f, 2.5f), new Vector3(6f, 0.04f, 3f), Quaternion.identity, false);
        Caja(det, naranja, "Basurero_1", new Vector3(5.5f, 0.3f, 5.3f), new Vector3(0.4f, 0.6f, 0.4f), Quaternion.identity, false);
        Caja(det, naranja, "Basurero_2", new Vector3(5.5f, 0.3f, 12.7f), new Vector3(0.4f, 0.6f, 0.4f), Quaternion.identity, false);

        AjustarObjetos();

        Selection.activeGameObject = esc.gameObject;
        Debug.Log("Escalera interior y ascensores creados. Haz Bake del NavMesh.");
    }

    // Quita el suelo del hueco (pisos 1-4) y la pared del pasillo en los módulos de escalera y ascensor.
    static void AbrirHueco(Transform edificio)
    {
        List<GameObject> borrar = new List<GameObject>();
        foreach (Transform t in edificio.GetComponentsInChildren<Transform>(true))
        {
            string nombre = t.name;
            bool puerta = nombre.EndsWith("_PuertaS1") || nombre.EndsWith("_PuertaN1");
            bool suelo = nombre == "Suelo_P1_1_0" || nombre == "Suelo_P2_1_0" || nombre == "Suelo_P3_1_0" || nombre == "Suelo_P4_1_0";
            if (puerta || suelo) borrar.Add(t.gameObject);
        }
        foreach (GameObject g in borrar) Undo.DestroyObjectImmediate(g);
    }

    static void AjustarObjetos()
    {
        // La alarma no debe quedar dentro del bloque de ascensores.
        GameObject alarma = GameObject.Find("Marcador_Alarma");
        if (alarma != null)
        {
            Undo.RecordObject(alarma.transform, "Mover alarma");
            Vector3 p = alarma.transform.position;
            p.x = O.x + 11f;
            alarma.transform.position = p;
        }

        // Las personas que habían quedado sobre el hueco pasan al pasillo.
        foreach (PersonaEvacuando persona in Object.FindObjectsByType<PersonaEvacuando>())
        {
            Vector3 l = persona.transform.position - O;
            if (l.y > 2f && l.x > 6f && l.x < 12f && l.z > 0f && l.z < 6f)
            {
                Undo.RecordObject(persona.transform, "Mover persona");
                persona.transform.position = O + new Vector3(l.x, l.y, 9f);
            }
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

    static GameObject Caja(Transform padre, Material mat, string nombre, Vector3 centro, Vector3 tam, Quaternion rot, bool conCollider = true)
    {
        GameObject c = GameObject.CreatePrimitive(PrimitiveType.Cube);
        c.name = nombre;
        c.transform.SetParent(padre, false);
        c.transform.position = O + centro;
        c.transform.rotation = rot;
        c.transform.localScale = tam;
        c.GetComponent<Renderer>().sharedMaterial = mat;
        if (!conCollider) Object.DestroyImmediate(c.GetComponent<Collider>());
        return c;
    }

    // La cara de arriba de la rampa pasa justo por los puntos inicio y fin.
    static GameObject Rampa(Transform padre, Material mat, string nombre, Vector3 inicio, Vector3 fin, float ancho)
    {
        Vector3 dir = fin - inicio;
        float largo = dir.magnitude;
        Quaternion rot = Quaternion.LookRotation(dir / largo, Vector3.up);
        Vector3 arriba = rot * Vector3.up;
        Vector3 centro = (inicio + fin) / 2f - arriba * 0.1f;
        return Caja(padre, mat, nombre, centro, new Vector3(ancho, 0.2f, largo), rot);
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