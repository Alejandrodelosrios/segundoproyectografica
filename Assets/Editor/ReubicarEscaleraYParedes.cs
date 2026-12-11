
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ReubicarEscaleraYParedes
{
    const int Pisos = 5;
    const float LargoEdificio = 36f;
    const float AltoPiso = 3f;

    [MenuItem("FICCT/Reubicar escalera y cerrar planta baja")]
    public static void Ejecutar()
    {
        GameObject edificio = GameObject.Find("EdificioFICCT");

        if (edificio == null)
        {
            EditorUtility.DisplayDialog(
                "Falta el edificio",
                "No se encontro EdificioFICCT en la escena.",
                "OK"
            );
            return;
        }

        GameObject pared = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Prefabs/Pared_6m.prefab"
        );

        GameObject puerta = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Prefabs/Pared_Puerta_6m.prefab"
        );

        if (pared == null || puerta == null)
        {
            EditorUtility.DisplayDialog(
                "Faltan prefabs",
                "No se encontraron Pared_6m o Pared_Puerta_6m.",
                "OK"
            );
            return;
        }

        Undo.IncrementCurrentGroup();
        int grupo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Reubicar escalera y cerrar planta baja");

        MoverEscalera(edificio.transform);
        AjustarAccesos(pared, puerta);
        CrearParedPlantaBaja(edificio.transform, pared);

        EditorSceneManager.MarkSceneDirty(
            edificio.scene
        );

        Undo.CollapseUndoOperations(grupo);

        Debug.Log(
            "Escalera trasladada y cerramiento de planta baja creado. " +
            "Guarda la escena y actualiza el NavMesh."
        );

        EditorUtility.DisplayDialog(
            "Proceso terminado",
            "Se traslado la escalera al Oeste y se cerro la fachada de planta baja.",
            "OK"
        );
    }

    // ------------------------------------------------
    // TRASLADAR ESCALERA DEL ESTE AL OESTE
    // ------------------------------------------------

    static void MoverEscalera(Transform edificio)
    {
        Transform este = edificio.Find("Escalera_Este");
        Transform oeste = edificio.Find("Escalera_Oeste");

        // Si ya se traslado anteriormente, no repetir el movimiento.
        if (este == null)
        {
            if (oeste != null)
            {
                Debug.Log("La escalera ya esta ubicada en el Oeste.");
                return;
            }

            Debug.LogError("No se encontro ninguna escalera exterior.");
            return;
        }

        // Eliminar la escalera Oeste anterior.
        if (oeste != null)
        {
            Undo.DestroyObjectImmediate(oeste.gameObject);
        }

        Undo.RecordObject(este, "Trasladar escalera Este");

        Transform[] elementos =
            este.GetComponentsInChildren<Transform>(true);

        foreach (Transform elemento in elementos)
        {
            if (elemento == este)
                continue;

            // Reflejar la posicion respecto al edificio.
            Vector3 posicion = elemento.position;
            posicion.x = LargoEdificio - posicion.x;
            elemento.position = posicion;

            // Cambiar los nombres Este por Oeste.
            elemento.name = elemento.name.Replace(
                "Este",
                "Oeste"
            );

            // Corregir la orientacion de las rampas.
            if (elemento.name.StartsWith("Rampa_Oeste"))
            {
                Vector3 direccion = new Vector3(-6f, 3f, 0f).normalized;

                elemento.rotation = Quaternion.FromToRotation(
                    Vector3.right,
                    direccion
                );
            }
        }

        este.name = "Escalera_Oeste";

        Debug.Log("Escalera Este trasladada al Oeste.");
    }

    // ------------------------------------------------
    // RECUPERAR ACCESO OESTE Y CERRAR ACCESO ESTE
    // ------------------------------------------------

    static void AjustarAccesos(
        GameObject prefabPared,
        GameObject prefabPuerta)
    {
        for (int n = 1; n < Pisos; n++)
        {
            string prefijo = "P" + n + "_";

            // En el Oeste debe existir una puerta.
            Reemplazar(
                prefijo + "ParedOeste",
                prefabPuerta,
                prefijo + "PuertaOeste",
                90f
            );

            // En el Este debe existir una pared continua.
            Reemplazar(
                prefijo + "PuertaEste",
                prefabPared,
                prefijo + "ParedEste",
                90f
            );
        }
    }

    static void Reemplazar(
        string nombreActual,
        GameObject prefabNuevo,
        string nombreNuevo,
        float rotacion)
    {
        GameObject actual = GameObject.Find(nombreActual);

        // Si ya existe el elemento correcto, no duplicarlo.
        if (actual == null)
        {
            if (GameObject.Find(nombreNuevo) != null)
                return;

            return;
        }

        Transform padre = actual.transform.parent;
        Vector3 posicion = actual.transform.position;

        Undo.DestroyObjectImmediate(actual);

        GameObject nuevo = (GameObject)PrefabUtility.InstantiatePrefab(
            prefabNuevo,
            padre
        );

        nuevo.transform.position = posicion;
        nuevo.transform.rotation = Quaternion.Euler(
            0f,
            rotacion,
            0f
        );

        nuevo.name = nombreNuevo;

        Undo.RegisterCreatedObjectUndo(
            nuevo,
            "Crear " + nombreNuevo
        );
    }

    // ------------------------------------------------
    // CERRAMIENTO CONTINUO DE LA PLANTA BAJA
    // ------------------------------------------------

    static void CrearParedPlantaBaja(
        Transform edificio,
        GameObject prefabPared)
    {
        const string nombreRaiz = "CerramientoPlantaBaja";

        Transform anterior = edificio.Find(nombreRaiz);

        // Permite volver a ejecutar el script sin duplicar paredes.
        if (anterior != null)
        {
            Undo.DestroyObjectImmediate(anterior.gameObject);
        }

        GameObject raiz = new GameObject(nombreRaiz);
        raiz.transform.SetParent(edificio, false);

        Undo.RegisterCreatedObjectUndo(
            raiz,
            "Crear cerramiento planta baja"
        );

        // Seis paredes de 6 metros: 36 metros continuos.
        for (int i = 0; i < 6; i++)
        {
            GameObject muro = (GameObject)PrefabUtility.InstantiatePrefab(
                prefabPared,
                raiz.transform
            );

            muro.name = "ParedPlantaBaja_" + (i + 1);

            muro.transform.position = new Vector3(
                3f + 6f * i,
                AltoPiso / 2f,
                0f
            );

            muro.transform.rotation = Quaternion.identity;

            Undo.RegisterCreatedObjectUndo(
                muro,
                "Crear pared planta baja"
            );
        }
    }
}
