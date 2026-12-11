using UnityEditor;
using UnityEngine;

// Genera el edificio de la FICCT con los prefabs Piso_6x6, Pared_6m y Pared_Puerta_6m.
// Menú: FICCT > Generar edificio
public static class GeneradorEdificio
{
    const float M = 6f;          // tamaño de un módulo
    const float H = 3f;          // alto de un piso
    const int Modulos = 6;       // módulos de largo
    const int Pisos = 5;         // 0 = planta baja abierta, 1 a 4 = pisos
    static readonly Vector3 Origen = new Vector3(0f, 0f, 40f);

    // 12 ambientes por piso: 6 del lado sur (z 0-6) y 6 del lado norte (z 12-18).
    static readonly string[][] Nombres =
    {
        new string[12],
        new[] { "Aula1", "Aula3", "Aula5", "Oficina", "Oficina", "Terraza",
                "Aula2", "Aula4", "Aula6", "Oficina", "Oficina", "Banos" },
        new[] { "Aula1", "Aula3", "Aula5", "DirCarrera1", "DirCarrera2", "DirCarrera3",
                "Aula2", "Aula4", "Aula6", "DirCarrera4", "DirCarrera5", "Banos" },
        new[] { "Aula1", "Aula3", "Aula5", "Decanato", "Vicedecanato", "Secretaria",
                "Aula2", "Aula4", "Aula6", "Oficina", "Oficina", "Oficina" },
        new[] { "LabComp1", "LabComp3", "LabComp5", "Auditorio", "Auditorio", "Auditorio",
                "LabComp2", "LabComp4", "LabComp6", "Auditorio", "Auditorio", "Auditorio" },
    };

    static GameObject suelo, pared, puerta;

    [MenuItem("FICCT/Generar edificio")]
    public static void Generar()
    {
        suelo = Cargar("Piso_6x6");
        pared = Cargar("Pared_6m");
        puerta = Cargar("Pared_Puerta_6m");
        if (suelo == null || pared == null || puerta == null)
        {
            EditorUtility.DisplayDialog("Faltan prefabs", "No encuentro Piso_6x6, Pared_6m o Pared_Puerta_6m en Assets/Prefabs.", "OK");
            return;
        }

        GameObject viejo = GameObject.Find("EdificioFICCT");
        if (viejo != null)
        {
            if (!EditorUtility.DisplayDialog("Ya existe", "Ya hay un EdificioFICCT. ¿Lo borro y genero otro?", "Sí", "No")) return;
            Undo.DestroyObjectImmediate(viejo);
        }

        GameObject raiz = new GameObject("EdificioFICCT");
        Undo.RegisterCreatedObjectUndo(raiz, "Generar edificio FICCT");

        for (int n = 0; n < Pisos; n++) ConstruirNivel(raiz.transform, n);
        Escalera(raiz.transform, +1, 36f, "Este");
        Escalera(raiz.transform, -1, 0f, "Oeste");
        Patio(raiz.transform);
        PuntosRuta(raiz.transform);
        ConfigurarEscena();

        Selection.activeGameObject = raiz;
        Debug.Log("Edificio FICCT generado.");
    }

    [MenuItem("FICCT/Mover objetos al nuevo edificio")]
    public static void MoverObjetos()
    {
        // Ejecútalo UNA sola vez: suma el desplazamiento del edificio nuevo.
        string[] nombres = { "Fuego_1", "Fuego_2", "Fuego_3", "Fuego_4", "Fuego_5", "ExtintorItem", "Marcador_Alarma", "Marcador_Salida" };
        foreach (string nombre in nombres)
        {
            GameObject go = GameObject.Find(nombre);
            if (go == null) continue;
            Undo.RecordObject(go.transform, "Mover " + nombre);
            go.transform.position += Origen;
        }
        Debug.Log("Objetos movidos. Ajusta a mano los que queden dentro de una pared.");
    }

    // ---------- Niveles ----------

    static void ConstruirNivel(Transform raiz, int n)
    {
        float y = H * n;
        Transform nivel = Hijo(raiz, n == 0 ? "PlantaBaja" : "Piso_" + n);

        // Suelos: 6 módulos de largo y 3 de ancho (aulas sur, pasillo, aulas norte).
        for (int i = 0; i < Modulos; i++)
            for (int j = 0; j < 3; j++)
                Colocar(suelo, nivel, new Vector3(3f + M * i, y - 0.1f, 3f + M * j), 0f, "Suelo_P" + n + "_" + i + "_" + j);

        float yp = y + 1.5f;

        // La planta baja es abierta: solo columnas.
        if (n == 0)
        {
            for (int k = 0; k <= Modulos; k++)
            {
                Caja(nivel, "Columna_S_" + k, new Vector3(M * k, 1.5f, 0f), new Vector3(0.5f, 3f, 0.5f), Quaternion.identity);
                Caja(nivel, "Columna_N_" + k, new Vector3(M * k, 1.5f, 18f), new Vector3(0.5f, 3f, 0.5f), Quaternion.identity);
            }
            return;
        }

        for (int i = 0; i < Modulos; i++)
        {
            Colocar(pared, nivel, new Vector3(3f + M * i, yp, 0f), 0f, "P" + n + "_FachadaSur_" + i);
            Colocar(pared, nivel, new Vector3(3f + M * i, yp, 18f), 0f, "P" + n + "_FachadaNorte_" + i);
            Colocar(puerta, nivel, new Vector3(3f + M * i, yp, 6f), 0f, "P" + n + "_" + Nombres[n][i] + "_PuertaS" + i);
            Colocar(puerta, nivel, new Vector3(3f + M * i, yp, 12f), 0f, "P" + n + "_" + Nombres[n][6 + i] + "_PuertaN" + i);
        }

        // Divisiones entre aulas. En el piso 4 el auditorio no tiene paredes internas (k = 4 y 5).
        for (int k = 0; k <= Modulos; k++)
        {
            bool extremo = k == 0 || k == Modulos;
            if (!extremo && n == 4 && k >= 4) continue;
            Colocar(pared, nivel, new Vector3(M * k, yp, 3f), 90f, "P" + n + "_DivisionS_" + k);
            Colocar(pared, nivel, new Vector3(M * k, yp, 15f), 90f, "P" + n + "_DivisionN_" + k);
        }

        // Puertas en los extremos del pasillo: dan a las escaleras de emergencia.
        Colocar(puerta, nivel, new Vector3(0f, yp, 9f), 90f, "P" + n + "_PuertaOeste");
        Colocar(puerta, nivel, new Vector3(M * Modulos, yp, 9f), 90f, "P" + n + "_PuertaEste");
    }

    // d = +1 hacia el este, -1 hacia el oeste; el borde del edificio está en x = 0 o x = 36.
    static void Escalera(Transform raiz, int d, float xe, string lado)
    {
        Transform t = Hijo(raiz, "Escalera_" + lado);
        for (int n = 0; n < Pisos; n++)
        {
            float y = H * n;
            if (n > 0) Colocar(suelo, t, new Vector3(xe + d * 3f, y - 0.1f, 9f), 0f, "Descanso_" + lado + "_P" + n);
            if (n == Pisos - 1) break;

            float y2 = y + H;
            Rampa(t, "Rampa_" + lado + "_" + n + "_" + (n + 1),
                new Vector3(xe + d * 6f, y, 7.5f), new Vector3(xe + d * 12f, y2, 7.5f), 3f);
            Colocar(suelo, t, new Vector3(xe + d * 15f, y2 - 0.1f, 9f), 0f, "Giro_" + lado + "_P" + (n + 1));
            Caja(t, "Puente_" + lado + "_P" + (n + 1), new Vector3(xe + d * 9f, y2 - 0.1f, 10.5f),
                new Vector3(6f, 0.2f, 3f), Quaternion.identity);
        }
    }

    static void Patio(Transform raiz)
    {
        Transform t = Hijo(raiz, "Patio");
        for (int i = -3; i <= 7; i++)
        {
            Colocar(suelo, t, new Vector3(6f * i + 3f, -0.1f, -3f), 0f, "Patio_Sur_" + i);
            Colocar(suelo, t, new Vector3(6f * i + 3f, -0.1f, 21f), 0f, "Patio_Norte_" + i);
        }
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                Colocar(suelo, t, new Vector3(-15f + 6f * i, -0.1f, 3f + 6f * j), 0f, "Patio_Oeste_" + i + "_" + j);
        for (int i = 0; i < 2; i++)
            for (int j = 0; j < 3; j++)
                Colocar(suelo, t, new Vector3(39f + 6f * i, -0.1f, 3f + 6f * j), 0f, "Patio_Este_" + i + "_" + j);
    }

    static void PuntosRuta(Transform raiz)
    {
        Transform t = Hijo(raiz, "PuntosRuta");
        for (int n = 0; n < Pisos; n++)
        {
            float y = H * n;
            for (int k = 0; k < 3; k++)
            {
                CrearPunto(t, "PuntoRuta_P" + n + "_Pasillo" + (k + 1), new Vector3(6f + 12f * k, y, 9f), n);
                CrearPunto(t, "PuntoRuta_P" + n + "_Sur" + (k + 1), new Vector3(3f + 12f * k, y, 3f), n);
                CrearPunto(t, "PuntoRuta_P" + n + "_Norte" + (k + 1), new Vector3(3f + 12f * k, y, 15f), n);
            }
        }
    }

    static void ConfigurarEscena()
    {
        GameObject pe = GameObject.Find("PuntoEncuentro");
        if (pe != null)
        {
            Undo.RecordObject(pe.transform, "Mover PuntoEncuentro");
            pe.transform.position = Origen + new Vector3(18f, 0f, -3f);
        }

        GameObject zh = GameObject.Find("ZonaHumo");
        if (zh != null)
        {
            Undo.RecordObject(zh.transform, "Mover ZonaHumo");
            zh.transform.position = Origen + new Vector3(18f, 7.5f, 9f);
            zh.transform.rotation = Quaternion.identity;
            zh.transform.localScale = Vector3.one;
            BoxCollider caja = zh.GetComponent<BoxCollider>();
            if (caja != null)
            {
                caja.center = Vector3.zero;
                caja.size = new Vector3(36f, 15f, 18f);
            }
        }

        GameObject jugador = GameObject.Find("Jugador");
        if (jugador != null)
        {
            Undo.RecordObject(jugador.transform, "Mover Jugador");
            jugador.transform.position = Origen + new Vector3(6f, 0.2f, 9f);
        }
    }

    // ---------- Ayudas ----------

    static GameObject Cargar(string nombre)
    {
        return AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/" + nombre + ".prefab");
    }

    static Transform Hijo(Transform padre, string nombre)
    {
        GameObject g = new GameObject(nombre);
        g.transform.SetParent(padre, false);
        return g.transform;
    }

    static GameObject Colocar(GameObject prefab, Transform padre, Vector3 pos, float giroY, string nombre)
    {
        GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, padre);
        go.transform.position = Origen + pos;
        go.transform.rotation = Quaternion.Euler(0f, giroY, 0f);
        go.name = nombre;
        return go;
    }

    static GameObject Caja(Transform padre, string nombre, Vector3 centro, Vector3 tam, Quaternion rot)
    {
        GameObject c = GameObject.CreatePrimitive(PrimitiveType.Cube);
        c.name = nombre;
        c.transform.SetParent(padre, false);
        c.transform.position = Origen + centro;
        c.transform.rotation = rot;
        c.transform.localScale = tam;
        return c;
    }

    // La cara de arriba de la rampa pasa justo por los puntos inicio y fin.
    static void Rampa(Transform padre, string nombre, Vector3 inicio, Vector3 fin, float ancho)
    {
        Vector3 dir = fin - inicio;
        float largo = dir.magnitude;
        dir /= largo;
        Vector3 normal = new Vector3(-dir.y, dir.x, 0f);
        if (normal.y < 0f) normal = -normal;
        Vector3 centro = (inicio + fin) / 2f - normal * 0.1f;
        Caja(padre, nombre, centro, new Vector3(largo, 0.2f, ancho), Quaternion.FromToRotation(Vector3.right, dir));
    }

    static void CrearPunto(Transform padre, string nombre, Vector3 pos, int piso)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        go.transform.position = Origen + pos;
        go.AddComponent<PuntoRuta>().piso = piso;
    }
}