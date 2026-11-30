using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Al abrir el proyecto por primera vez arma la escena de prueba y la deja abierta,
// asi todo aparece ya en la Hierarchy sin configurar nada a mano.
[InitializeOnLoad]
public static class ArmarEscena
{
    const string RUTA_ESCENA = "Assets/Scenes/Pathfinding.unity";
    const string RUTA_SPRITE = "Assets/Sprites/cuadro.png";

    static ArmarEscena()
    {
        EditorApplication.delayCall += Iniciar;
    }

    static void Iniciar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;

        if (!File.Exists(RUTA_ESCENA))
        {
            CrearEscena();
        }
        else if (SceneManager.GetActiveScene().path == "")
        {
            EditorSceneManager.OpenScene(RUTA_ESCENA);
        }
    }

    static void CrearEscena()
    {
        CrearCapa(8, "Obstaculo");
        CrearCapa(9, "Pantano");
        Sprite cuadro = CrearSprite();

        Directory.CreateDirectory("Assets/Scenes");
        Scene escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // camara
        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        Camera cam = camObj.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 6.5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.12f, 0.2f, 0.14f);
        camObj.transform.position = new Vector3(0, 0, -10);

        // grid + pathfinder
        GameObject pf = new GameObject("Pathfinding");
        GridManager grid = pf.AddComponent<GridManager>();
        grid.capaObstaculos = 1 << 8;
        grid.capaPantano = 1 << 9;
        AStarPathfinder astar = pf.AddComponent<AStarPathfinder>();

        // obstaculos
        GameObject obstaculos = new GameObject("Obstaculos");
        CrearBloque(obstaculos, "Pared 1", cuadro, new Vector2(-4, 1), new Vector2(1, 7), 8, new Color(0.35f, 0.25f, 0.2f));
        CrearBloque(obstaculos, "Pared 2", cuadro, new Vector2(0, -1.5f), new Vector2(1, 8), 8, new Color(0.35f, 0.25f, 0.2f));
        CrearBloque(obstaculos, "Pared 3", cuadro, new Vector2(4, 1.5f), new Vector2(1, 7), 8, new Color(0.35f, 0.25f, 0.2f));
        CrearBloque(obstaculos, "Roca 1", cuadro, new Vector2(-7, -3), new Vector2(2, 2), 8, new Color(0.5f, 0.5f, 0.5f));
        CrearBloque(obstaculos, "Roca 2", cuadro, new Vector2(7, -3), new Vector2(2, 2), 8, new Color(0.5f, 0.5f, 0.5f));

        // pantano (cuesta mas cruzarlo)
        GameObject pantano = new GameObject("Pantano");
        CrearBloque(pantano, "Pantano 1", cuadro, new Vector2(-2, 3), new Vector2(3, 4), 9, new Color(0.35f, 0.4f, 0.15f));
        CrearBloque(pantano, "Pantano 2", cuadro, new Vector2(2, -3), new Vector2(3, 4), 9, new Color(0.35f, 0.4f, 0.15f));

        // jugador
        GameObject jugador = new GameObject("Jugador");
        jugador.transform.position = new Vector3(-8.5f, 0, 0);
        jugador.transform.localScale = new Vector3(0.7f, 0.7f, 1);
        SpriteRenderer srJ = jugador.AddComponent<SpriteRenderer>();
        srJ.sprite = cuadro;
        srJ.color = new Color(0.3f, 0.7f, 1f);
        srJ.sortingOrder = 5;
        Rigidbody2D rb = jugador.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.freezeRotation = true;
        jugador.AddComponent<BoxCollider2D>();
        jugador.AddComponent<PlayerController>();

        // enemigo
        GameObject enemigo = new GameObject("Guardian");
        enemigo.transform.position = new Vector3(8.5f, 0, 0);
        enemigo.transform.localScale = new Vector3(0.7f, 0.7f, 1);
        SpriteRenderer srE = enemigo.AddComponent<SpriteRenderer>();
        srE.sprite = cuadro;
        srE.color = new Color(0.9f, 0.25f, 0.25f);
        srE.sortingOrder = 5;
        PathFollower seguidor = enemigo.AddComponent<PathFollower>();
        seguidor.objetivo = jugador.transform;
        seguidor.pathfinder = astar;

        EditorSceneManager.SaveScene(escena, RUTA_ESCENA);
        AssetDatabase.Refresh();
        Debug.Log("Escena Pathfinding creada. Dale Play y mueve al jugador con WASD.");
    }

    static void CrearBloque(GameObject padre, string nombre, Sprite sprite, Vector2 pos, Vector2 tam, int capa, Color color)
    {
        GameObject obj = new GameObject(nombre);
        obj.transform.SetParent(padre.transform);
        obj.transform.position = pos;
        obj.transform.localScale = new Vector3(tam.x, tam.y, 1);
        obj.layer = capa;
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        obj.AddComponent<BoxCollider2D>();
    }

    static Sprite CrearSprite()
    {
        if (!File.Exists(RUTA_SPRITE))
        {
            Directory.CreateDirectory("Assets/Sprites");
            Texture2D tex = new Texture2D(16, 16);
            Color[] pixeles = new Color[16 * 16];
            for (int i = 0; i < pixeles.Length; i++) pixeles[i] = Color.white;
            tex.SetPixels(pixeles);
            File.WriteAllBytes(RUTA_SPRITE, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(RUTA_SPRITE);

            TextureImporter imp = (TextureImporter)AssetImporter.GetAtPath(RUTA_SPRITE);
            imp.textureType = TextureImporterType.Sprite;
            imp.spritePixelsPerUnit = 16;
            imp.filterMode = FilterMode.Point;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(RUTA_SPRITE);
    }

    static void CrearCapa(int indice, string nombre)
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty capas = tagManager.FindProperty("layers");
        SerializedProperty capa = capas.GetArrayElementAtIndex(indice);
        if (capa.stringValue != nombre)
        {
            capa.stringValue = nombre;
            tagManager.ApplyModifiedProperties();
        }
    }
}
