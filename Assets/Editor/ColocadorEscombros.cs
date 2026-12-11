using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

// Menú: FICCT > Agregar escombros
public static class ColocadorEscombros
{
    static readonly Vector3 O = new Vector3(0f, 0f, 40f);   // mismo origen que el edificio
    const float H = 3f;

    [MenuItem("FICCT/Agregar escombros")]
    public static void Agregar()
    {
        RutaBloqueada ruta = Object.FindAnyObjectByType<RutaBloqueada>();
        if (ruta == null)
        {
            EditorUtility.DisplayDialog("Falta RutaBloqueada", "Ejecuta primero FICCT > Crear senalizacion y ruta bloqueada.", "OK");
            return;
        }

        GameObject viejo = GameObject.Find("Escombros");
        if (viejo != null) Undo.DestroyObjectImmediate(viejo);
        GameObject raiz = new GameObject("Escombros");
        raiz.transform.SetParent(ruta.transform, false);
        Undo.RegisterCreatedObjectUndo(raiz, "Agregar escombros");

        Material mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materiales/Derrumbe.mat");

        // x, z locales dentro del edificio (el pasillo está en z 6-12): todos pegados a un lado.
        GameObject[] lista =
        {
            Crear(raiz.transform, mat, "Escombro_P3", 3, 12f, 7.5f),
            Crear(raiz.transform, mat, "Escombro_P1", 1, 24f, 10.5f),
            Crear(raiz.transform, mat, "Escombro_P4", 4, 18f, 7.5f),
            Crear(raiz.transform, mat, "Escombro_P0", 0, 30f, 7.5f),
        };

        SerializedObject so = new SerializedObject(ruta);
        SerializedProperty arr = so.FindProperty("escombros");
        arr.arraySize = lista.Length;
        for (int i = 0; i < lista.Length; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = lista[i];
        so.FindProperty("segundosHastaBloqueo").floatValue = 4f;
        so.ApplyModifiedProperties();

        Debug.Log("Escombros creados y conectados a RutaBloqueada.");
    }

    static GameObject Crear(Transform padre, Material mat, string nombre, int piso, float x, float z)
    {
        GameObject c = GameObject.CreatePrimitive(PrimitiveType.Cube);
        c.name = nombre;
        c.transform.SetParent(padre, false);
        c.transform.position = O + new Vector3(x, H * piso + 0.4f, z);
        c.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 90f), 0f);
        c.transform.localScale = new Vector3(1.6f, 0.8f, 1.2f);
        if (mat != null) c.GetComponent<Renderer>().sharedMaterial = mat;

        NavMeshObstacle obs = c.AddComponent<NavMeshObstacle>();
        obs.shape = NavMeshObstacleShape.Box;
        obs.center = Vector3.zero;
        obs.size = Vector3.one;
        obs.carving = true;

        c.SetActive(false);   // aparece cuando lo activa la corrutina
        return c;
    }
}