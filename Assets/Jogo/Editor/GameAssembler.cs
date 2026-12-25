using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Rendering;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu "Jogo > Montar empresa".
// Cria os materiais, os prefabs que quebram e a cena com o andar inteiro, pronta para jogar.
// Pode rodar de novo quando quiser: refaz os prefabs e a cena, e mantém os materiais que você mudou.
public static class GameAssembler
{
    // ------------------------------------------------------------------ o que quebra

    class Item
    {
        public readonly string Name, Sound;
        public readonly int Toughness, Price;
        public readonly Tool MinTool;
        public Bounds[] Boxes;         // caixas de colisão, só quando a caixa do modelo inteiro não serve
        public bool OnFloor = true;    // o que está no chão, o chefe contorna
        public bool Light;             // dá para levantar: o jogador e o chefe arremessam

        public Item(string name, int toughness, int price, string sound, Tool minTool = Tool.Hands)
        {
            Name = name;
            Toughness = toughness;
            Price = price;
            Sound = sound;
            MinTool = minTool;
        }
    }

    static Bounds Box(float x, float y, float z, float width, float height, float depth) =>
        new Bounds(new Vector3(x, y, z), new Vector3(width, height, depth));

    static readonly Item[] Items =
    {
        //        nome           resistência  preço   som ao quebrar     ferramenta mínima
        new Item("Telefone",          1,        300, "quebra_plastico") { Light = true, OnFloor = false },
        new Item("Planta",            1,        200, "quebra_vaso") { Light = true, Boxes = new[] { Box(0f, 0.375f, 0f, 0.42f, 0.75f, 0.42f) } },
        new Item("Computador",        2,       4000, "quebra_tela") { Light = true, OnFloor = false },
        new Item("Cadeira",           2,        600, "quebra_plastico") { Light = true },
        new Item("Tv",                3,       3000, "quebra_tela") { OnFloor = false },
        new Item("Mesa",              5,        900, "quebra_madeira"),
        new Item("Escrivaninha",      6,       1200, "quebra_madeira"),

        new Item("Balcao",            8,       5000, "quebra_madeira")
        {
            // Frente alta e tampo baixo atrás, para dar para bater no que está em cima
            Boxes = new[] { Box(0f, 0.55f, 0.29f, 2.76f, 1.1f, 0.38f), Box(0f, 0.38f, -0.14f, 2.66f, 0.76f, 0.5f) },
        },
        new Item("Sofa",              4,       2000, "quebra_madeira"),
        new Item("Mesa_centro",       1,        350, "quebra_vidro"),
        new Item("Bebedouro",         2,        700, "quebra_plastico"),
        new Item("Quadro",            1,        220, "quebra_vidro") { Light = true, OnFloor = false },
        new Item("Lixeira",           1,         60, "quebra_plastico") { Light = true },

        new Item("Geladeira",         5,       4000, "quebra_metal"),
        new Item("Microondas",        2,        700, "quebra_tela") { Light = true, OnFloor = false },
        new Item("Cafeteira",         2,       2800, "quebra_vidro") { Light = true, OnFloor = false },
        new Item("Bancada",           8,       1800, "quebra_madeira") { Boxes = new[] { Box(0f, 0.455f, 0f, 2.44f, 0.91f, 0.64f) } },
        new Item("Prateleira",        1,        180, "quebra_vidro") { OnFloor = false },
        new Item("Mesa_copa",         3,        600, "quebra_madeira"),
        new Item("Cadeira_copa",      1,        150, "quebra_madeira") { Light = true },

        new Item("Estante",           4,        900, "quebra_metal"),
        new Item("Caixa_papelao",     1,         40, "quebra_plastico") { Light = true },
        new Item("Rack",              6,       8000, "quebra_tela"),
        new Item("Tambor",            3,        250, "quebra_metal"),

        new Item("Porta_madeira",     3,        500, "quebra_madeira"),
        new Item("Porta_vidro",       4,       2500, "quebra_vidro", Tool.Extinguisher),
        new Item("Grade",             8,       1200, "quebra_metal", Tool.Sledgehammer),
        new Item("Porta_aco",        12,       9000, "quebra_metal", Tool.Sledgehammer),

        // Reagem a tiro
        new Item("Luminaria",         1,        180, "quebra_vidro", Tool.Extinguisher) { OnFloor = false },
        new Item("Extintor_parede",   1,        350, "quebra_metal", Tool.Extinguisher) { OnFloor = false },

        // Pontos vitais
        new Item("Servidor",         40,     250000, "quebra_metal", Tool.Extinguisher),
        new Item("Gerador",          40,     120000, "quebra_metal", Tool.Sledgehammer),
        new Item("Cofre",            40,     500000, "quebra_metal", Tool.Sledgehammer),
    };

    // ------------------------------------------------------------------ cores

    // Mude aqui antes de montar, ou direto nos materiais da pasta Materiais.
    static readonly Dictionary<string, string> Palette = new Dictionary<string, string>
    {
        { "parede", "E3D3B4" }, { "piso", "5E7F8C" }, { "rodape", "F1EDE3" }, { "concreto", "B9AF9C" },
        { "madeira", "C4824A" }, { "azul", "2F6E86" }, { "petroleo", "34525F" }, { "petroleo2", "446B7C" },
        { "preto", "17191D" }, { "escuro", "2B2F36" }, { "medio", "59616B" }, { "miolo", "8B929A" },
        { "metal", "A9B0B6" }, { "claro", "EEEAE0" }, { "papel", "F7F1DF" }, { "pasta", "E8C07A" },
        { "vermelho", "E0452F" }, { "vermelho2", "B8492F" }, { "laranja", "E4772E" }, { "amarelo", "E3A93B" }, { "verde", "5F9A55" },
        { "latao", "D9A441" }, { "ouro", "F0BE3C" }, { "dinheiro", "6FA868" },
        { "prata", "AEB6C0" }, { "prata_claro", "D5DBE2" }, { "prata_fio", "F7FAFC" }, { "prata_escuro", "727B87" },
        { "corpo", "8E97A3" }, { "corpo_claro", "AEB7C1" }, { "corpo_fio", "D3DAE1" }, { "corpo_escuro", "5D6570" }, { "borracha", "23262C" }, { "borracha2", "34383F" },
        { "vidro", "BFE6EE" }, { "agua", "6FBFE8" }, { "fumaca", "E9EDEE" },
        { "pele", "C98A5E" }, { "pele2", "B87849" }, { "camisa", "A9C6DC" }, { "punhoc", "F4F1E8" },
    };

    const string LampGlow = "FFF1D6_luz", BeaconGlow = "FF3B28_luz";   // luminárias do teto e sirenes

    // Materiais que terminam em "_luz" brilham. Os que não estão aqui usam 0,8.
    static readonly Dictionary<string, float> Glow = new Dictionary<string, float>
    {
        { LampGlow, 3f }, { "5CC8FF_luz", 3f }, { "6BE37A_luz", 3f }, { "FFB03A_luz", 3f }, { BeaconGlow, 5f },
    };

    // Materiais transparentes: 0 some, 1 é sólido
    static readonly Dictionary<string, float> Alpha = new Dictionary<string, float> { { "vidro", 0.3f }, { "agua", 0.62f } };

    static string root;   // pasta "Jogo", onde quer que ela esteja

    // ------------------------------------------------------------------ menu

    [MenuItem("Jogo/Montar empresa")]
    static void Build()
    {
        root = FindRoot();
        if (!CanBuild()) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        string scenePath = root + "/Cenas/Empresa.unity";
        if (File.Exists(scenePath) && !EditorUtility.DisplayDialog("Montar de novo?",
                "A cena Empresa e os prefabs do jogo já existem. Montar de novo apaga as mudanças que você fez neles.",
                "Montar de novo", "Cancelar")) return;

        try
        {
            Progress("Preparando pastas e camadas", 0f);
            foreach (string folder in new[] { "Materiais", "Prefabs", "Cenas", "Ajustes" })
                if (!AssetDatabase.IsValidFolder(root + "/" + folder)) AssetDatabase.CreateFolder(root, folder);
            NameLayers();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            for (int i = 0; i < Items.Length; i++)
            {
                Progress("Criando prefab: " + Items[i].Name, 0.1f + 0.6f * i / Items.Length);
                MakeBreakable(Items[i]);
            }

            Progress("Montando as salas", 0.75f);
            Transform rooms = new GameObject("Salas").transform;
            LockedDoor storeroom = BuildRooms(rooms, out Elevator elevator, out NavMeshData floor);
            Transform furniture = BuildFurniture(out Breakable[] vitals);
            Light[] lamps = BuildLights();
            Transform traps = BuildTraps(lamps);

            Progress("Criando o jogador e a tela", 0.9f);
            PlayerAttack player = BuildPlayer();
            GameManager game = new GameObject("Jogo").AddComponent<GameManager>();
            Set(game, "breakablesRoot", furniture);
            Set(game, "extrasRoot", traps);
            Set(game, "vitalPoints", vitals);
            GameHud hud = BuildHud(game, player, furniture.GetComponentsInChildren<Breakable>().Length);
            BuildKey(game, hud, storeroom, furniture);
            EvidenceCase evidence = BuildEvidence(game, player, furniture);
            OfficeAlarm alarm = BuildAlarm(game, player.transform, rooms, traps, lamps);

            Progress("Criando o chefe", 0.95f);
            PlayerHealth health = BuildPlayerHealth(player, game);
            BossBrain boss = BuildBoss(game, hud, health, elevator, floor, BuildGuardPosts(furniture, vitals), furniture);
            Set(boss, "lights", alarm);
            Set(player.GetComponent<PlayerGun>(), "boss", boss.GetComponent<BossHealth>());
            ArmTraps(traps, alarm, boss.GetComponent<BossHealth>(), health);
            BuildShields(vitals);
            BuildMap(hud.transform, player, furniture, vitals, boss, evidence);
            BuildDefenseHud(hud, game, player, health, boss);
            BuildGunHud(hud, player.GetComponent<PlayerGun>());
            BuildRage(hud, game, player, health, boss);
            VictoryScreen ending = BuildVictoryScreen(hud, game, player, evidence);
            BuildEvidenceHud(hud, game, player, boss, evidence, ending);

            EditorSceneManager.SaveScene(scene, scenePath);
            AddToBuild(scenePath);
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = player.gameObject;
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        EditorUtility.DisplayDialog("Pronto!",
            "A empresa está montada. Aperte o botão Play, no topo do Unity, e clique na janela do jogo.\n\n" +
            "WASD anda, o mouse olha, segurar o botão esquerdo bate, o direito pega e arremessa, e segurar R recomeça.", "Bora");
    }

    static bool CanBuild()
    {
        if (EditorApplication.isPlaying)
            return Refuse("Saia do modo Play antes de montar.");
        if (GraphicsSettings.currentRenderPipeline == null || Shader.Find("Universal Render Pipeline/Lit") == null)
            return Refuse("Este projeto não usa o URP. Crie o projeto pelo modelo Universal 3D e coloque a pasta Jogo nele.");

        List<string> needed = new List<string>
        {
            "Relogio", "Caneca", "Papeis", "Extintor", "Marreta", "Chave", "Porta_folha", "Elevador_folha",
            "Punho_direito", "Punho_esquerdo", "Extintor_na_mao", "Marreta_na_mao", "Chefe", "Alarme", "Luminaria_fios", "Fumaca",
        };
        needed.AddRange(Rooms.Select(room => "Sala_" + room));
        needed.AddRange(ShieldModels);
        foreach (Item item in Items)
        {
            needed.Add(item.Name);
            needed.Add(item.Name + "_quebrado");
        }

        List<string> missing = needed.Where(name => LoadModel(name) == null).Select(name => "Modelos/" + name).ToList();
        missing.AddRange(MapPictures.Append("Chefe_rosto").Append("Dano").Append("Carimbo").Where(name => LoadPicture(name) == null).Select(name => "Imagens/" + name));
        missing.AddRange(ArrivalSounds.Concat(DefenseSounds).Concat(FightSounds).Where(name => Sound(name) == null).Select(name => "Sons/" + name));
        return missing.Count == 0 ||
               Refuse("Faltam arquivos na pasta " + root + ":\n" + string.Join(", ", missing) +
                      "\n\nBaixe a pasta Jogo inteira de novo e tente outra vez.");
    }

    static bool Refuse(string message)
    {
        EditorUtility.DisplayDialog("Ainda não dá para montar", message, "Entendi");
        return false;
    }

    static void Progress(string message, float amount) =>
        EditorUtility.DisplayProgressBar("Montando o jogo", message, amount);

    static string FindRoot()
    {
        const string self = "/Editor/GameAssembler.cs";
        foreach (string guid in AssetDatabase.FindAssets("GameAssembler"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (path.EndsWith(self)) return path.Substring(0, path.Length - self.Length);
        }
        return "Assets/Jogo";
    }

    // Dá nome às camadas 8, 9 e 10, se estiverem livres
    static void NameLayers()
    {
        Object[] settings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
        if (settings.Length == 0) return;

        SerializedObject tags = new SerializedObject(settings[0]);
        SerializedProperty layers = tags.FindProperty("layers");
        if (layers == null) return;

        NameLayer(layers, GameLayers.Breakable, "Quebravel");
        NameLayer(layers, GameLayers.Debris, "Cacos");
        NameLayer(layers, GameLayers.Player, "Jogador");
        tags.ApplyModifiedProperties();
    }

    static void NameLayer(SerializedProperty layers, int index, string name)
    {
        SerializedProperty layer = layers.GetArrayElementAtIndex(index);
        if (string.IsNullOrEmpty(layer.stringValue)) layer.stringValue = name;
    }

    static void AddToBuild(string scenePath)
    {
        List<EditorBuildSettingsScene> scenes = EditorBuildSettings.scenes.Where(s => s.path != scenePath).ToList();
        scenes.Insert(0, new EditorBuildSettingsScene(scenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    // ------------------------------------------------------------------ modelos e materiais

    static GameObject LoadModel(string name) =>
        AssetDatabase.LoadAssetAtPath<GameObject>(root + "/Modelos/" + name + ".fbx");

    // Põe uma cópia do modelo na cena, já com os materiais do jogo.
    // A cópia fica solta do FBX, senão o Unity descarta as mudanças na hora de salvar.
    static GameObject SpawnModel(string name, int layer = 0)
    {
        GameObject copy = (GameObject)PrefabUtility.InstantiatePrefab(LoadModel(name));
        PrefabUtility.UnpackPrefabInstance(copy, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        foreach (Renderer renderer in copy.GetComponentsInChildren<Renderer>(true))
        {
            Material[] materials = renderer.sharedMaterials;
            for (int i = 0; i < materials.Length; i++)
                materials[i] = GetMaterial(materials[i] == null ? "medio" : materials[i].name);
            renderer.sharedMaterials = materials;
        }
        SetLayer(copy, layer);
        return copy;
    }

    static GameObject SpawnModel(string name, Transform parent, Vector3 position, float angle, int layer = 0)
    {
        GameObject copy = SpawnModel(name, layer);
        Put(copy.transform, parent, position, Quaternion.Euler(0f, angle, 0f));
        return copy;
    }

    static Material GetMaterial(string name)
    {
        string path = root + "/Materiais/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null) return material;

        bool glows = name.EndsWith("_luz");
        string key = glows ? name.Substring(0, name.Length - 4) : name;
        string hex = Palette.TryGetValue(key, out string found) ? found : key;   // nomes como "3A2114" já são a cor
        if (!ColorUtility.TryParseHtmlString("#" + hex, out Color color)) color = Color.gray;

        material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        material.SetFloat("_Smoothness", name.StartsWith("prata") || name.StartsWith("corpo") ? 0.7f : 0.3f);   // o aço da pistola é polido
        material.SetFloat("_Metallic", 0f);
        material.SetColor("_BaseColor", glows ? Color.Lerp(Color.black, color, 0.25f) : color);
        if (glows)
        {
            float strength = Glow.TryGetValue(name, out float value) ? value : 0.8f;
            material.EnableKeyword("_EMISSION");
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            material.SetColor("_EmissionColor", color.linear * strength);
        }
        if (Alpha.TryGetValue(name, out float alpha))
        {
            color.a = alpha;
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", 0.85f);
            material.SetFloat("_Surface", 1f);                    // transparente
            BaseShaderGUI.SetupMaterialBlendMode(material);
            material.SetShaderPassEnabled("ShadowCaster", false);  // vidro não faz sombra
        }
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    // ------------------------------------------------------------------ prefabs

    static void MakeBreakable(Item item)
    {
        GameObject broken = MakeBroken(item.Name);
        GameObject whole = SpawnModel(item.Name, GameLayers.Breakable);

        foreach (Bounds bounds in item.Boxes ?? new[] { LocalBounds(whole) })
        {
            BoxCollider box = whole.AddComponent<BoxCollider>();
            box.center = bounds.center;
            box.size = bounds.size;
        }

        if (item.OnFloor) BlockBoss(whole);

        Breakable breakable = whole.AddComponent<Breakable>();
        Set(breakable, "toughness", item.Toughness);
        Set(breakable, "price", item.Price);
        Set(breakable, "minTool", item.MinTool);
        Set(breakable, "isLight", item.Light);
        Set(breakable, "brokenPrefab", broken);
        Set(breakable, "hitSounds", Sounds("golpe"));
        Set(breakable, "breakSounds", Sounds(item.Sound));
        SavePrefab(whole, item.Name);
    }

    // Abre um buraco no chão do chefe enquanto o objeto existir: ele desvia, e o caminho volta quando quebra
    static void BlockBoss(GameObject target, float aboveFloor = 0f)
    {
        Bounds area = new Bounds();
        BoxCollider[] boxes = target.GetComponents<BoxCollider>();
        for (int i = 0; i < boxes.Length; i++)
        {
            Bounds box = new Bounds(boxes[i].center, boxes[i].size);
            if (i == 0) area = box;
            else area.Encapsulate(box);
        }
        area.Encapsulate(new Vector3(area.center.x, -aboveFloor, area.center.z));   // pendurado na parede: o buraco vai até o chão

        NavMeshObstacle obstacle = target.AddComponent<NavMeshObstacle>();
        obstacle.shape = NavMeshObstacleShape.Box;
        obstacle.center = area.center;
        obstacle.size = area.size;
        obstacle.carving = true;
    }

    // Peças "Caco_" caem com a física; peças "Fixo_" ficam onde estão
    static GameObject MakeBroken(string name)
    {
        GameObject pieces = SpawnModel(name + "_quebrado", GameLayers.Debris);
        foreach (MeshFilter filter in pieces.GetComponentsInChildren<MeshFilter>(true))
        {
            GameObject piece = filter.gameObject;
            Mesh mesh = filter.sharedMesh;
            Vector3 size = mesh.bounds.size;

            // O casco convexo da física tem limite de 255 faces: peça detalhada ou fina demais usa caixa
            if (mesh.vertexCount > 255 || Mathf.Min(size.x, size.y, size.z) < 0.012f)
            {
                BoxCollider box = piece.AddComponent<BoxCollider>();
                box.center = mesh.bounds.center;
                box.size = size;
            }
            else
            {
                MeshCollider hull = piece.AddComponent<MeshCollider>();
                hull.sharedMesh = mesh;
                hull.convex = true;
            }

            if (piece.name.StartsWith("Fixo_")) continue;

            Rigidbody body = piece.AddComponent<Rigidbody>();
            body.mass = Mathf.Clamp(size.x * size.y * size.z * 120f, 0.15f, 8f);
            body.linearDamping = 0.1f;
            body.angularDamping = 0.4f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
        }
        pieces.AddComponent<Debris>();
        return SavePrefab(pieces, name + "_quebrado");
    }

    static GameObject SavePrefab(GameObject instance, string name)
    {
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(instance, root + "/Prefabs/" + name + ".prefab");
        Object.DestroyImmediate(instance);
        return prefab;
    }

    // Aqui a cópia continua ligada ao prefab: mudou o prefab, mudaram todas
    static GameObject Place(string prefab, Transform parent, Vector3 position, float angle)
    {
        GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(root + "/Prefabs/" + prefab + ".prefab");
        GameObject copy = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent);
        copy.transform.localPosition = position;
        copy.transform.localRotation = Quaternion.Euler(0f, angle, 0f);
        Record(copy.transform);
        return copy;
    }

    // ------------------------------------------------------------------ salas
    // Tudo em metros, visto de cima: X vai para a direita e Z para cima. O (0, 0, 0) é o meio do administrativo.
    // Os modelos olham para o +Z deles, então 180 graus deixa o objeto virado para baixo (-Z).

    static readonly string[] Rooms =
    {
        "administrativo", "corredor", "recepcao", "copa", "almoxarifado",
        "servidor", "gerador", "cofre", "elevador", "exterior",
    };

    static LockedDoor BuildRooms(Transform rooms, out Elevator elevator, out NavMeshData floor)
    {
        foreach (string room in Rooms) SpawnModel("Sala_" + room, rooms, Vector3.zero, 180f);
        SpawnModel("Relogio", rooms, new Vector3(-5.45f, 2.25f, 4.5f), 180f);

        elevator = BuildElevator(rooms);
        floor = BakeFloor(BuildWalls(rooms));
        BuildTool("Extintor", rooms, new Vector3(1.55f, 1.35f, 4.4f), 180f, Tool.Extinguisher);
        BuildTool("Marreta", rooms, new Vector3(-4f, 1.25f, -14.42f), 0f, Tool.Sledgehammer);
        BuildGun(rooms, new Vector3(6.3f, 1.55f, -2f), 90f);
        BuildBullets(rooms, new Vector3(-2.75f, 0f, -12.75f), -70f);    // almoxarifado
        BuildBullets(rooms, new Vector3(-13.5f, 0f, 3.9f), 140f);       // servidor
        BuildBullets(rooms, new Vector3(7.65f, 0f, -14.1f), 30f);       // copa
        return BuildStoreroomDoor(rooms);
    }

    // A parede de fora continua fechando o vão: o chefe sai por ele, mas o jogador não entra
    static Elevator BuildElevator(Transform rooms)
    {
        GameObject shaft = new GameObject("Elevador");
        shaft.transform.SetParent(rooms, false);
        Elevator elevator = shaft.AddComponent<Elevator>();
        Set(elevator, "leftLeaf", SpawnModel("Elevador_folha", shaft.transform, new Vector3(14.1f, 0f, -6.45f), -90f).transform);
        Set(elevator, "rightLeaf", SpawnModel("Elevador_folha", shaft.transform, new Vector3(14.1f, 0f, -5.75f), -90f).transform);
        Set(elevator, "exit", Station(shaft.transform, "Saida", new Vector3(12.9f, 0f, -6.1f), -90f));
        Set(elevator, "arriveSound", Sound("elevador_chega"));
        Set(elevator, "doorSound", Sound("elevador_porta"));
        return elevator;
    }

    // Paredes grossas e invisíveis: nenhum caco atravessa nem sai pela janela
    static Transform BuildWalls(Transform rooms)
    {
        Transform walls = new GameObject("Colisores").transform;
        walls.SetParent(rooms, false);
        Block(walls, "Piso", -15f, 15f, -1f, 0f, -16f, 6f);
        Block(walls, "Teto", -15f, 15f, 3f, 4f, -16f, 6f);
        WallX(walls, "Norte", 4.5f, 5.5f, -15f, 15f);
        WallX(walls, "Sul", -15.5f, -14.5f, -15f, 15f);
        WallZ(walls, "Oeste", -15f, -14f, -15f, 5f);
        WallZ(walls, "Leste", 14f, 15f, -15f, 5f);

        WallX(walls, "Corredor, lado de cima", -4.7f, -4.5f, -14f, 14f, Gap(-10f), Gap(0f), Gap(10f));
        WallX(walls, "Corredor, lado de baixo", -7.7f, -7.5f, -14f, 14f,
              Gap(-10f), Gap(-4f), Gap(2.5f, 1.8f, 2.4f), Gap(10.5f, 1.8f, 2.4f));

        WallZ(walls, "Servidor e administrativo", -6.3f, -6f, -4.5f, 4.5f);
        WallZ(walls, "Administrativo e cofre", 6f, 6.3f, -4.5f, 4.5f);
        WallZ(walls, "Gerador e almoxarifado", -6.1f, -5.9f, -14.5f, -7.7f);
        WallZ(walls, "Almoxarifado e recepcao", -2.1f, -1.9f, -14.5f, -7.7f);
        WallZ(walls, "Recepcao e copa", 6.9f, 7.1f, -14.5f, -7.7f);
        return walls;
    }

    const float BossRadius = 0.4f, BossHeight = 1.9f;

    // Chão por onde o chefe anda, calculado com a empresa vazia. Móveis e portas entram depois, durante o jogo.
    static NavMeshData BakeFloor(Transform walls)
    {
        List<NavMeshBuildSource> sources = new List<NavMeshBuildSource>();
        foreach (BoxCollider box in walls.GetComponentsInChildren<BoxCollider>())
            sources.Add(new NavMeshBuildSource
            {
                shape = NavMeshBuildSourceShape.Box,
                size = box.size,
                transform = box.transform.localToWorldMatrix,
                area = box.name == "Piso" ? 0 : 1,   // 0 é onde se anda; 1, onde não se anda
            });

        NavMeshBuildSettings settings = NavMesh.GetSettingsByID(0);
        settings.agentRadius = BossRadius;
        settings.agentHeight = BossHeight;
        settings.agentClimb = 0.1f;
        settings.overrideVoxelSize = true;
        settings.voxelSize = 0.08f;
        settings.buildHeightMesh = true;   // o pé fica no chão, e não alguns centímetros acima

        NavMeshData floor = NavMeshBuilder.BuildNavMeshData(settings, sources, Box(0f, 1f, -5f, 30f, 3f, 22f),
                                                            Vector3.zero, Quaternion.identity);
        AssetDatabase.CreateAsset(floor, root + "/Ajustes/Chao_do_chefe.asset");
        return floor;
    }

    // Vão de porta: centro, largura e altura
    static Vector3 Gap(float center, float width = 1.4f, float height = 2.17f) => new Vector3(center, width, height);

    // Parede que corre na direção do X, com vãos em ordem da esquerda para a direita
    static void WallX(Transform parent, string name, float z0, float z1, float x0, float x1, params Vector3[] gaps)
    {
        float from = x0;
        foreach (Vector3 gap in gaps)
        {
            float left = gap.x - gap.y / 2f, right = gap.x + gap.y / 2f;
            Block(parent, name, from, left, 0f, 3f, z0, z1);
            Block(parent, name, left, right, gap.z, 3f, z0, z1);   // pedaço em cima da porta
            from = right;
        }
        Block(parent, name, from, x1, 0f, 3f, z0, z1);
    }

    static void WallZ(Transform parent, string name, float x0, float x1, float z0, float z1) =>
        Block(parent, name, x0, x1, 0f, 3f, z0, z1);

    static void Block(Transform parent, string name, float x0, float x1, float y0, float y1, float z0, float z1)
    {
        BoxCollider block = new GameObject(name).AddComponent<BoxCollider>();
        block.transform.SetParent(parent, false);
        block.transform.localPosition = new Vector3((x0 + x1) / 2f, (y0 + y1) / 2f, (z0 + z1) / 2f);
        block.size = new Vector3(x1 - x0, y1 - y0, z1 - z0);
    }

    // Ferramenta presa na parede: o jogador pega ao chegar perto
    static void BuildTool(string model, Transform parent, Vector3 position, float angle, Tool tool)
    {
        GameObject copy = SpawnModel(model, parent, position, angle);
        AddTrigger(copy, new Vector3(0f, -0.3f, 0.6f), new Vector3(1.2f, 2f, 1.5f));
        Pickup pickup = copy.AddComponent<Pickup>();
        Set(pickup, "tool", tool);
        Set(pickup, "sound", Sound("pegar"));
    }

    // A pistola do chefe, exposta numa placa. A placa fica; a pistola sai da parede.
    static void BuildGun(Transform parent, Vector3 position, float angle)
    {
        SpawnModel("Placa_pistola", parent, position, angle);

        GameObject gun = new GameObject("Pistola");
        Put(gun.transform, parent, position, Quaternion.Euler(0f, angle, 0f));
        SpawnModel("Pistola", gun.transform, new Vector3(0.06f, 0.025f, 0.07f), -90f);
        AddTrigger(gun, new Vector3(0f, -0.5f, 0.6f), new Vector3(1.2f, 2f, 1.5f));
        GunPickup pickup = gun.AddComponent<GunPickup>();
        Set(pickup, "isGun", true);
        Set(pickup, "sound", Sound("pegar"));
    }

    static void BuildBullets(Transform parent, Vector3 position, float angle)
    {
        GameObject box = SpawnModel("Caixa_balas", parent, position, angle);
        AddTrigger(box, new Vector3(0f, 0.9f, 0f), new Vector3(1f, 1.8f, 1f));
        Set(box.AddComponent<GunPickup>(), "sound", Sound("pegar"));
    }

    static void AddTrigger(GameObject target, Vector3 center, Vector3 size)
    {
        BoxCollider area = target.AddComponent<BoxCollider>();
        area.isTrigger = true;
        area.center = center;
        area.size = size;
    }

    static LockedDoor BuildStoreroomDoor(Transform rooms)
    {
        GameObject door = new GameObject("Porta do almoxarifado");
        Put(door.transform, rooms, new Vector3(-4f, 0f, -7.6f), Quaternion.identity);
        AddTrigger(door, new Vector3(0f, 1f, 0.7f), new Vector3(1.6f, 2f, 1.6f));

        LockedDoor locked = door.AddComponent<LockedDoor>();
        Set(locked, "leftLeaf", BuildLeaf(door.transform, -0.695f, 180f));
        Set(locked, "rightLeaf", BuildLeaf(door.transform, 0.695f, 0f));
        Set(locked, "lockedSound", Sound("porta_trancada"));
        Set(locked, "openSound", Sound("porta_abre"));
        return locked;
    }

    static Transform BuildLeaf(Transform door, float x, float angle)
    {
        GameObject leaf = SpawnModel("Porta_folha", door, new Vector3(x, 0f, 0f), angle);
        Bounds bounds = LocalBounds(leaf);
        BoxCollider box = leaf.AddComponent<BoxCollider>();
        box.center = bounds.center;
        box.size = new Vector3(bounds.size.x, bounds.size.y, 0.06f);
        BlockBoss(leaf);
        return leaf.transform;
    }

    // A chave fica escondida até a terceira mesa quebrar
    static void BuildKey(GameManager game, GameHud hud, LockedDoor door, Transform furniture)
    {
        GameObject key = new GameObject("Chave do almoxarifado");
        AddTrigger(key, Vector3.zero, new Vector3(1.4f, 2f, 1.4f));
        SpawnModel("Chave", key.transform, new Vector3(0f, -0.3f, 0f), 0f).transform.localScale = Vector3.one * 2.6f;
        KeyPickup pickup = key.AddComponent<KeyPickup>();
        Set(pickup, "door", door);
        Set(pickup, "hud", hud);
        Set(pickup, "sound", Sound("chave"));
        key.SetActive(false);
        Set(door, "hud", hud);

        KeyDrop drop = game.gameObject.AddComponent<KeyDrop>();
        Set(drop, "game", game);
        Set(drop, "hud", hud);
        Set(drop, "key", key);
        Set(drop, "desks", furniture.GetComponentsInChildren<Breakable>()
                                    .Where(item => item.name == "Mesa" || item.name == "Escrivaninha").ToArray());
    }

    // ------------------------------------------------------------------ provas

    // Uma prova por sala. O texto de cada papel está aqui; as contas fecham em R$ 120.000.
    static EvidenceCase BuildEvidence(GameManager game, PlayerAttack player, Transform furniture)
    {
        Transform all = new GameObject("Provas").transform;
        Evidence[] evidence =
        {
            AddEvidence(all, "E-MAIL IMPRESSO", "R$ 120.000", "Dentro de uma mesa\ndo administrativo",
                        "Diretoria: a verba do reajuste saiu.\nDá R$ 500 por mês para cada um dos 20.\nPode avisar a equipe.\nChefe: deixa que eu aviso.",
                        HidingPlaces(furniture, "Administrativo", "Mesa", "Escrivaninha")),
            AddEvidence(all, "CONCESSIONÁRIA", "R$ 80.000", "Em algum móvel\nda recepção",
                        "Um carro vermelho, zero, com teto solar\ne banco que esquenta.\nPago com: verba do reajuste.\nEntregar na garagem, vaga 1.",
                        HidingPlaces(furniture, "Recepcao", "Balcao", "Sofa", "Mesa_centro")),
            AddEvidence(all, "AÇOUGUE DO ZÉ", "R$ 8.000", "Em algum móvel\nda copa",
                        "Picanha para o churrasco da chefia.\nObservação do cliente:\na equipe não foi convidada.\nDizer que é reunião.",
                        HidingPlaces(furniture, "Copa", "Geladeira", "Bancada", "Mesa_copa")),
            AddEvidence(all, "MOLDURAS E CIA.", "R$ 2.000", "Atrás de um quadro\ndo corredor",
                        "6 quadros de funcionário do mês.\nFoto: a mesma em todos.\nModelo: o próprio cliente.",
                        HidingPlaces(furniture, "Corredor", "Quadro")),
            AddEvidence(all, "TROFÉUS E PLACAS", "R$ 5.000", "Numa estante ou caixa\ndo almoxarifado",
                        "Placa de tiro ao alvo.\nGravar: 1º lugar, o chefe.\nData da competição: não houve.\nOutros inscritos: também não.",
                        HidingPlaces(furniture, "Almoxarifado", "Estante", "Caixa_papelao")),
            AddEvidence(all, "CADERNO DO CHEFE", "R$ 25.000", "Dentro do cofre",
                        "Verba do reajuste: 120.000.\nCarro 80.000, picanha 8.000,\nquadros 2.000, placa 5.000.\nPara a equipe: nada. O resto é meu:",
                        HidingPlaces(furniture, "Pontos vitais", "Cofre")),
        };

        EvidenceCase folder = game.gameObject.AddComponent<EvidenceCase>();
        Set(folder, "game", game);
        Set(folder, "player", player.transform);
        Set(folder, "evidence", evidence);
        return folder;
    }

    static Breakable[] HidingPlaces(Transform furniture, string room, params string[] models) =>
        furniture.Find(room).GetComponentsInChildren<Breakable>().Where(item => models.Contains(item.name)).ToArray();

    static Evidence AddEvidence(Transform parent, string title, string amount, string hint, string text, Breakable[] places)
    {
        GameObject envelope = new GameObject("Prova: " + title);
        envelope.transform.SetParent(parent, false);
        AddTrigger(envelope, new Vector3(0f, -0.3f, 0f), new Vector3(1.2f, 2f, 1.2f));
        SpawnModel("Prova", envelope.transform, Vector3.zero, 0f).transform.localScale = Vector3.one * 1.25f;
        Evidence proof = envelope.AddComponent<Evidence>();
        Set(proof, "title", title);
        Set(proof, "amount", amount);
        Set(proof, "hint", hint);
        Set(proof, "text", text);
        Set(proof, "hidingPlaces", places);
        Set(proof, "sound", Sound("prova"));
        envelope.SetActive(false);
        return proof;
    }

    // ------------------------------------------------------------------ móveis

    static Transform BuildFurniture(out Breakable[] vitals)
    {
        Transform furniture = new GameObject("Moveis").transform;
        FurnishOffice(Group(furniture, "Administrativo"));
        FurnishReception(Group(furniture, "Recepcao"));
        FurnishKitchen(Group(furniture, "Copa"));
        FurnishHallway(Group(furniture, "Corredor"));
        FurnishStoreroom(Group(furniture, "Almoxarifado"));
        vitals = FurnishVitalRooms(Group(furniture, "Pontos vitais"));
        return furniture;
    }

    static Transform Group(Transform parent, string name) => Station(parent, name, Vector3.zero, 0f);

    static void FurnishOffice(Transform room)
    {
        // Quatro mesas no meio
        Vector3[] desks =
        {
            new Vector3(-2f, 0f, 1.5f), new Vector3(2f, 0f, 1.5f),
            new Vector3(-2f, 0f, -1.1f), new Vector3(2f, 0f, -1.1f),
        };
        float[] chairs = { -0.25f, -0.35f, -0.05f, -0.55f };
        for (int i = 0; i < desks.Length; i++)
        {
            float turn = i % 2 == 0 ? 1f : -1f;
            Transform station = Station(room, "Mesa " + (i + 1), desks[i], 0f);
            GameObject desk = Place("Mesa", station, Vector3.zero, 180f);
            GameObject computer = Place("Computador", station, new Vector3(-0.3f, 0.75f, 0.05f), 180f - 3f * turn);
            GameObject phone = Place("Telefone", station, new Vector3(0.5f, 0.75f, 0.05f), 197f);
            Place("Cadeira", station, new Vector3(chairs[i], 0f, -0.85f), -20f * turn);

            GameObject mug = Loose("Caneca", station, new Vector3(0.28f, 0.755f, -0.28f), 180f + 70f * i);
            GameObject papers = i % 3 == 0 ? Loose("Papeis", station, new Vector3(-0.63f, 0.755f, -0.12f), 163f) : null;
            OnTop(desk, new[] { computer, phone }, new[] { mug, papers });
        }

        // Duas escrivaninhas, uma em cada lateral
        for (int side = -1; side <= 1; side += 2)
        {
            Transform station = Station(room, side < 0 ? "Escrivaninha 1" : "Escrivaninha 2",
                                        new Vector3(5.6f * side, 0f, 0.2f), 90f * side);
            GameObject desk = Place("Escrivaninha", station, Vector3.zero, 180f);
            GameObject phone = Place("Telefone", station, new Vector3(0.35f, 0.76f, 0.05f), 191f);
            Place("Cadeira", station, new Vector3(0f, 0f, -0.85f), 23f * side);

            GameObject papers = Loose("Papeis", station, new Vector3(-0.4f, 0.765f, -0.05f), 190f);
            OnTop(desk, new[] { phone }, new[] { papers });
        }

        Place("Tv", room, new Vector3(0f, 1.85f, 4.5f), 180f);
        Place("Planta", room, new Vector3(-5.4f, 0f, 3.9f), 180f);
        Place("Planta", room, new Vector3(5.45f, 0f, 3.95f), 123f);
        Place("Lixeira", room, new Vector3(-0.35f, 0f, 4.2f), 0f);
        Place("Porta_madeira", room, new Vector3(0f, 0f, -4.6f), 180f);
    }

    static void FurnishReception(Transform room)
    {
        // Balcão com o computador virado para quem atende
        Transform station = Station(room, "Balcao", new Vector3(-0.22f, 0f, -9.4f), 0f);
        GameObject counter = Place("Balcao", station, Vector3.zero, 180f);
        GameObject computer = Place("Computador", station, new Vector3(-0.5f, 0.76f, 0.12f), 0f);
        GameObject phone = Place("Telefone", station, new Vector3(0.35f, 0.76f, 0.14f), -14f);
        GameObject mug = Loose("Caneca", station, new Vector3(0.75f, 0.765f, 0.1f), 40f);
        OnTop(counter, new[] { computer, phone }, new[] { mug });
        Place("Cadeira", station, new Vector3(-0.3f, 0f, 0.98f), 170f);

        // Espera
        Place("Sofa", room, new Vector3(6.42f, 0f, -11f), -90f);
        Place("Sofa", room, new Vector3(4.9f, 0f, -13.2f), 0f);
        Transform waiting = Station(room, "Mesa de centro", new Vector3(4.7f, 0f, -11.3f), 90f);
        GameObject table = Place("Mesa_centro", waiting, Vector3.zero, 180f);
        GameObject magazines = Loose("Papeis", waiting, new Vector3(0.15f, 0.42f, 0f), 160f);
        OnTop(table, new GameObject[0], new[] { magazines });

        Place("Tv", room, new Vector3(5.2f, 1.85f, -7.7f), 180f);
        Place("Bebedouro", room, new Vector3(3.95f, 0f, -7.95f), 180f);
        Place("Planta", room, new Vector3(6.4f, 0f, -8.25f), 180f);
        Place("Planta", room, new Vector3(-1.35f, 0f, -13.95f), 60f);
        Place("Lixeira", room, new Vector3(1.35f, 0f, -14.15f), 0f);
    }

    static void FurnishKitchen(Transform room)
    {
        Transform station = Station(room, "Bancada", new Vector3(9.45f, 0f, -14.17f), 180f);
        GameObject counter = Place("Bancada", station, Vector3.zero, 180f);
        GameObject microwave = Place("Microondas", station, new Vector3(-0.78f, 0.91f, 0f), 184f);
        GameObject coffee = Place("Cafeteira", station, new Vector3(0.75f, 0.91f, 0f), 174f);
        GameObject mug = Loose("Caneca", station, new Vector3(0.35f, 0.915f, -0.12f), 150f);
        OnTop(counter, new[] { microwave, coffee }, new[] { mug });

        Place("Prateleira", room, new Vector3(9.45f, 1.78f, -14.5f), 0f);
        Place("Geladeira", room, new Vector3(11.4f, 0f, -14.12f), 0f);
        Place("Lixeira", room, new Vector3(12.15f, 0f, -14.2f), 0f);
        Place("Bebedouro", room, new Vector3(13.72f, 0f, -8.35f), -90f);
        Place("Planta", room, new Vector3(13.45f, 0f, -13.95f), -40f);
        Place("Quadro", room, new Vector3(7.1f, 1.7f, -11f), 90f);

        DiningTable(room, "Mesa da copa 1", new Vector3(9.1f, 0f, -10.4f), 20f);
        DiningTable(room, "Mesa da copa 2", new Vector3(12f, 0f, -11.3f), 65f);
    }

    // Mesa redonda com três cadeiras em volta
    static void DiningTable(Transform room, string name, Vector3 position, float angle)
    {
        Transform station = Station(room, name, position, angle);
        GameObject table = Place("Mesa_copa", station, Vector3.zero, 0f);
        GameObject mug = Loose("Caneca", station, new Vector3(0.2f, 0.755f, 0.12f), 80f);
        OnTop(table, new GameObject[0], new[] { mug });
        for (int i = 0; i < 3; i++)
        {
            Quaternion turn = Quaternion.Euler(0f, 120f * i, 0f);
            Place("Cadeira_copa", station, turn * new Vector3(0f, 0f, 0.82f), 120f * i + 180f + 9f * (i - 1));
        }
    }

    static void FurnishHallway(Transform room)
    {
        Place("Quadro", room, new Vector3(2.5f, 1.65f, -4.7f), 180f);   // o primeiro que se vê da recepção
        Place("Quadro", room, new Vector3(-7f, 1.65f, -7.5f), 0f);
        Place("Quadro", room, new Vector3(6.4f, 1.65f, -7.5f), 0f);
        Place("Planta", room, new Vector3(-13.5f, 0f, -5.15f), 40f);
        Place("Planta", room, new Vector3(13.45f, 0f, -7.1f), 0f);
        Place("Bebedouro", room, new Vector3(5.2f, 0f, -4.95f), 180f);
        Place("Lixeira", room, new Vector3(5.65f, 0f, -4.92f), 0f);
    }

    static void FurnishStoreroom(Transform room)
    {
        Place("Estante", room, new Vector3(-5.65f, 0f, -9.45f), 90f);
        Place("Estante", room, new Vector3(-5.65f, 0f, -10.8f), 90f);
        Place("Estante", room, new Vector3(-2.35f, 0f, -9.95f), -90f);
        Place("Estante", room, new Vector3(-2.35f, 0f, -11.3f), -90f);

        GameObject below = Place("Caixa_papelao", room, new Vector3(-5.5f, 0f, -13.4f), 80f);
        GameObject above = Place("Caixa_papelao", room, new Vector3(-5.48f, 0.353f, -13.42f), 62f);
        OnTop(below, new[] { above }, new GameObject[0]);
        Place("Caixa_papelao", room, new Vector3(-5.45f, 0f, -12.75f), 105f);
        Place("Caixa_papelao", room, new Vector3(-2.5f, 0f, -13.9f), -30f);
    }

    static Breakable[] FurnishVitalRooms(Transform room)
    {
        Place("Porta_vidro", room, new Vector3(-10f, 0f, -4.6f), 180f);
        GameObject server = Place("Servidor", room, new Vector3(-10.15f, 0f, 2f), 180f);
        for (int i = 0; i < 3; i++)
        {
            Place("Rack", room, new Vector3(-13.55f, 0f, -2.6f + 1.1f * i), 90f);
            Place("Rack", room, new Vector3(-6.75f, 0f, -2.6f + 1.1f * i), -90f);
        }

        Place("Grade", room, new Vector3(-10f, 0f, -7.6f), 0f);
        GameObject generator = Place("Gerador", room, new Vector3(-10.05f, 0f, -11.6f), 0f);
        Place("Tambor", room, new Vector3(-6.6f, 0f, -13.95f), 20f);
        Place("Tambor", room, new Vector3(-7.3f, 0f, -14f), -35f);
        Place("Tambor", room, new Vector3(-6.65f, 0f, -13.25f), -60f);

        Place("Porta_aco", room, new Vector3(10f, 0f, -4.6f), 180f);
        GameObject safe = Place("Cofre", room, new Vector3(10f, 0f, 2.4f), 180f);
        Place("Quadro", room, new Vector3(6.3f, 1.9f, 1f), 90f);
        Place("Quadro", room, new Vector3(14f, 1.9f, 1f), -90f);

        return new[] { server, generator, safe }.Select(o => o.GetComponent<Breakable>()).ToArray();
    }

    static Transform Station(Transform parent, string name, Vector3 position, float angle)
    {
        Transform station = new GameObject(name).transform;
        Put(station, parent, position, Quaternion.Euler(0f, angle, 0f));
        return station;
    }

    // Enfeite parado que só cai quando a mesa quebra
    static GameObject Loose(string model, Transform parent, Vector3 position, float angle)
    {
        GameObject copy = SpawnModel(model, parent, position, angle, GameLayers.Debris);
        Bounds bounds = LocalBounds(copy);
        BoxCollider box = copy.AddComponent<BoxCollider>();
        box.center = bounds.center;
        box.size = bounds.size;
        Rigidbody body = copy.AddComponent<Rigidbody>();
        body.mass = 0.3f;
        body.isKinematic = true;
        return copy;
    }

    static void OnTop(GameObject desk, GameObject[] breakables, GameObject[] loose)
    {
        Breakable breakable = desk.GetComponent<Breakable>();
        Set(breakable, "itemsOnTop", breakables.Select(o => o.GetComponent<Breakable>()).ToArray());
        Set(breakable, "looseItems", loose.Where(o => o != null).Select(o => o.GetComponent<Rigidbody>()).ToArray());
    }

    // ------------------------------------------------------------------ luz

    static readonly Vector3[] Lamps =
    {
        new Vector3(-3f, 2.25f, -1.6f), new Vector3(3f, 2.25f, -1.6f), new Vector3(-3f, 2.25f, 2f), new Vector3(3f, 2.25f, 2f),   // administrativo
        new Vector3(-12f, 2.25f, -6.1f), new Vector3(-7f, 2.25f, -6.1f), new Vector3(-2f, 2.25f, -6.1f),                          // corredor
        new Vector3(3f, 2.25f, -6.1f), new Vector3(8f, 2.25f, -6.1f), new Vector3(12.4f, 2.25f, -6.1f),
        new Vector3(2.5f, 2.25f, -12.6f), new Vector3(2.5f, 2.25f, -9.6f), new Vector3(5.4f, 2.25f, -11.1f), new Vector3(-0.2f, 1.6f, -9.35f),   // recepção
        new Vector3(9f, 2.25f, -11.1f), new Vector3(12.2f, 2.25f, -11.1f),     // copa
        new Vector3(-4f, 2.25f, -9.6f), new Vector3(-4f, 2.25f, -12.6f),       // almoxarifado
        new Vector3(-12.3f, 2.25f, 0.4f), new Vector3(-8f, 2.25f, 0.4f),       // servidor
        new Vector3(-12f, 2.25f, -11.3f), new Vector3(-8.2f, 2.25f, -11.3f),   // gerador
        new Vector3(8.3f, 2.25f, 0.2f), new Vector3(11.8f, 2.25f, 0.2f),       // cofre
    };

    // No modo Forward comum cada objeto recebe poucas luzes; o Forward+ não tem esse limite
    static void UseManyLights()
    {
        if (!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset pipeline)) return;
        foreach (ScriptableRendererData data in pipeline.rendererDataList)
        {
            if (!(data is UniversalRendererData renderer) || renderer.renderingMode != RenderingMode.Forward) continue;
            renderer.renderingMode = RenderingMode.ForwardPlus;
            EditorUtility.SetDirty(renderer);
        }
    }

    static Light[] BuildLights()
    {
        Transform lights = new GameObject("Luzes").transform;

        // Sol entrando pelas janelas
        Light sun = new GameObject("Sol").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = Hex("FFE0B0");
        sun.intensity = 2.4f;
        sun.shadows = LightShadows.Soft;
        Put(sun.transform, lights, new Vector3(0f, 4f, 6f), Quaternion.LookRotation(new Vector3(-0.5f, -1.15f, -1.35f)));

        // Uma luz embaixo de cada luminária do teto
        List<Light> lamps = new List<Light>();
        foreach (Vector3 lamp in Lamps)
        {
            Light light = new GameObject("Luminaria").AddComponent<Light>();
            lamps.Add(light);
            light.type = LightType.Point;
            light.color = Hex("FFE6C4");
            light.intensity = 1.6f;
            light.range = 7f;
            Put(light.transform, lights, lamp, Quaternion.identity);
        }
        UseManyLights();

        // Luz de base, para nenhuma sombra ficar preta
        RenderSettings.skybox = null;
        RenderSettings.sun = sun;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = Hex("C4CCD2");
        RenderSettings.ambientEquatorColor = Hex("C2B7A4");
        RenderSettings.ambientGroundColor = Hex("B0A698");

        Volume volume = new GameObject("Visual").AddComponent<Volume>();
        volume.transform.SetParent(lights, false);
        volume.isGlobal = true;
        volume.priority = 1f;
        volume.sharedProfile = GetVisualProfile();
        return lamps.ToArray();
    }

    // ------------------------------------------------------------------ o que reage a tiro

    // Luminárias do teto: lugar, visto de cima, e se está virada no sentido do Z.
    // Em cada sala de ponto vital, uma fica bem em cima do posto do chefe.
    static readonly (float x, float z, bool turned)[] CeilingLamps =
    {
        (-3f, -1.6f, false), (3f, -1.6f, false), (-3f, 2f, false), (3f, 2f, false),                 // administrativo
        (-12f, -6.1f, false), (-7f, -6.1f, false), (-2f, -6.1f, false),                             // corredor
        (3f, -6.1f, false), (8f, -6.1f, false), (12.4f, -6.1f, false),
        (2.5f, -12.6f, false), (2.5f, -9.6f, false), (5.4f, -11.1f, false),                         // recepção
        (9f, -11.1f, true), (12.2f, -11.1f, true), (-4f, -9.6f, true), (-4f, -12.6f, true),         // copa e almoxarifado
        (-11.6f, -1.4f, true), (-11.6f, 1f, true), (-8f, -1.4f, true), (-8f, 1f, true),             // servidor
        (-12f, -10.6f, false), (-12f, -13f, false), (-8.4f, -10.6f, false), (-8.4f, -13f, false),   // gerador
        (8.4f, -1.8f, false), (8.4f, 1.4f, false), (11.8f, -1.8f, false), (11.8f, 1.4f, false),     // cofre
    };

    // Extintores que explodem, com as costas na parede: lugar e giro
    static readonly (Vector3 place, float angle)[] Tanks =
    {
        (new Vector3(-7.4f, 1.05f, -4.7f), 180f), (new Vector3(7.4f, 1.05f, -4.7f), 180f),          // corredor
        (new Vector3(-6f, 1.05f, -2.6f), 90f), (new Vector3(6.9f, 1.05f, -8.7f), -90f),             // administrativo e recepção
        (new Vector3(7.1f, 1.05f, -9.1f), 90f), (new Vector3(-14f, 1.05f, 1.2f), 90f),              // copa e servidor
        (new Vector3(-6.1f, 1.05f, -9.9f), -90f), (new Vector3(6.3f, 1.05f, 2.4f), 90f),            // gerador e cofre
    };

    static Transform BuildTraps(Light[] lights)
    {
        Transform parent = new GameObject("Reagem a tiro").transform;

        // Cada luminária sustenta a luz mais perto dela; onde duas dividem a mesma, cada uma vale metade
        Light Nearest(float x, float z) =>
            lights.OrderBy(light => new Vector2(light.transform.position.x - x, light.transform.position.z - z).magnitude).First();
        Light[] bulbs = CeilingLamps.Select(lamp => Nearest(lamp.x, lamp.z)).ToArray();
        for (int i = 0; i < bulbs.Length; i++)
        {
            (float x, float z, bool turned) = CeilingLamps[i];
            float angle = turned ? 90f : 0f;
            Transform wires = SpawnModel("Luminaria_fios", parent, new Vector3(x, 3f, z), angle).transform;
            GameObject spark = SpawnModel("Clarao", wires, new Vector3(0f, -0.22f, 0.03f), 0f);
            spark.transform.localScale = Vector3.one * 0.6f;
            spark.SetActive(false);
            LooseWires loose = wires.gameObject.AddComponent<LooseWires>();
            Set(loose, "spark", spark);
            Set(loose, "buzz", Sound("faisca"));
            wires.gameObject.SetActive(false);

            GameObject copy = Place("Luminaria", parent, new Vector3(x, 3f, z), angle);
            CeilingLamp lamp = copy.AddComponent<CeilingLamp>();
            Set(lamp, "item", copy.GetComponent<Breakable>());
            Set(lamp, "bulb", bulbs[i]);
            Set(lamp, "share", 1f / bulbs.Count(bulb => bulb == bulbs[i]));
            Set(lamp, "body", copy.GetComponentsInChildren<Renderer>()[0]);
            Set(lamp, "offGlass", GetMaterial("E4DCC8"));
            Set(lamp, "wires", wires.gameObject);
            Set(lamp, "snapSound", Sound("luminaria_solta"));
        }

        SmokeCloud smoke = BuildSmoke();
        foreach ((Vector3 place, float angle) in Tanks)
        {
            GameObject copy = Place("Extintor_parede", parent, place, angle);
            BlockBoss(copy, place.y);
            PressureTank tank = copy.AddComponent<PressureTank>();
            Set(tank, "item", copy.GetComponent<Breakable>());
            Set(tank, "bossDamage", 25);
            Set(tank, "playerDamage", 15);
            Set(tank, "smoke", smoke);
            Set(tank, "blastSound", Sound("explosao"));
        }
        return parent;
    }

    // A explosão e a fumaça. A frente da nuvem aponta para longe da parede.
    static SmokeCloud BuildSmoke()
    {
        GameObject cloud = new GameObject("Nuvem");
        GameObject flash = SpawnModel("Clarao", cloud.transform, new Vector3(0f, 0f, -0.9f), 0f);
        flash.transform.localScale = Vector3.one * 7f;
        Light light = new GameObject("Luz da explosao").AddComponent<Light>();
        Put(light.transform, flash.transform, new Vector3(0f, 0f, 0.1f), Quaternion.identity);
        light.type = LightType.Point;
        light.color = Hex("FFC46B");
        light.intensity = 6f;
        light.range = 9f;
        light.shadows = LightShadows.None;

        Transform[] puffs = new Transform[14];
        for (int i = 0; i < puffs.Length; i++)
        {
            puffs[i] = SpawnModel("Fumaca", cloud.transform, Vector3.zero, 0f).transform;
            puffs[i].localScale = Vector3.zero;
        }

        SmokeCloud smoke = cloud.AddComponent<SmokeCloud>();
        Set(smoke, "flash", flash);
        Set(smoke, "puffs", puffs);
        return SavePrefab(cloud, "Nuvem").GetComponent<SmokeCloud>();
    }

    // Quem elas atingem só existe depois que o jogador e o chefe estão na cena
    static void ArmTraps(Transform traps, OfficeAlarm alarm, BossHealth boss, PlayerHealth player)
    {
        foreach (Trap trap in traps.GetComponentsInChildren<Trap>())
        {
            Set(trap, "boss", boss);
            Set(trap, "player", player);
        }
        foreach (CeilingLamp lamp in traps.GetComponentsInChildren<CeilingLamp>()) Set(lamp, "alarm", alarm);
        foreach (PressureTank tank in traps.GetComponentsInChildren<PressureTank>())
            Set(tank, "view", player.GetComponentInChildren<CameraShake>());
    }

    // Sirenes com alto-falante, no alto das paredes: lugar e giro
    static readonly (Vector3 place, float angle)[] Alarms =
    {
        (new Vector3(-5f, 2.5f, -4.7f), 180f), (new Vector3(5f, 2.5f, -4.7f), 180f),      // corredor
        (new Vector3(6f, 2.5f, 0f), -90f), (new Vector3(6.9f, 2.5f, -10f), -90f),         // administrativo e recepção
        (new Vector3(7.1f, 2.5f, -10f), 90f), (new Vector3(-2.1f, 2.5f, -10.5f), -90f),   // copa e almoxarifado
        (new Vector3(-6.3f, 2.5f, 0f), -90f), (new Vector3(-6.1f, 2.5f, -11f), -90f),     // servidor e gerador
        (new Vector3(6.3f, 2.5f, 0f), 90f),                                               // cofre
    };

    static readonly string[] ArrivalSounds =
        { "apagao", "alarme", "elevador_chega", "elevador_porta", "chefe_bronca", "chefe_pedido" };

    static OfficeAlarm BuildAlarm(GameManager game, Transform player, Transform rooms, Transform traps, Light[] lamps)
    {
        Transform parent = new GameObject("Alarme").transform;
        List<Light> beacons = new List<Light>();
        foreach ((Vector3 place, float angle) in Alarms)
        {
            Transform horn = SpawnModel("Alarme", parent, place, angle).transform;
            Light light = new GameObject("Luz da sirene").AddComponent<Light>();
            light.type = LightType.Point;
            light.color = Hex("FF3B28");
            light.intensity = 0f;
            light.range = 8f;
            light.enabled = false;                    // o OfficeAlarm acende
            Put(light.transform, horn, new Vector3(0f, 0.1f, 0.5f), Quaternion.identity);
            beacons.Add(light);
        }

        OfficeAlarm alarm = parent.gameObject.AddComponent<OfficeAlarm>();
        Material lampGlow = GetMaterial(LampGlow);
        Set(alarm, "game", game);
        Set(alarm, "lamps", lamps);
        Set(alarm, "viewer", player);
        Set(alarm, "ceilings", rooms.GetComponentsInChildren<Renderer>().Concat(traps.GetComponentsInChildren<Renderer>()).Where(r => r.sharedMaterials.Contains(lampGlow)).ToArray());
        Set(alarm, "lampGlow", lampGlow);
        Set(alarm, "failureSound", Speaker(parent, "Som da queda de luz", Sound("apagao"), 0.8f, false));
        Set(alarm, "beacons", beacons.ToArray());
        Set(alarm, "domes", parent.GetComponentsInChildren<Renderer>());
        Set(alarm, "beaconGlow", GetMaterial(BeaconGlow));
        Set(alarm, "siren", Speaker(parent, "Som da sirene", Sound("alarme"), 0.4f, true));
        return alarm;
    }

    // Som que se ouve igual no andar inteiro
    static AudioSource Speaker(Transform parent, string name, AudioClip clip, float volume, bool loop)
    {
        AudioSource speaker = new GameObject(name).AddComponent<AudioSource>();
        speaker.transform.SetParent(parent, false);
        speaker.clip = clip;
        speaker.volume = volume;
        speaker.loop = loop;
        speaker.playOnAwake = false;
        speaker.spatialBlend = 0f;
        return speaker;
    }

    static VolumeProfile GetVisualProfile()
    {
        string path = root + "/Ajustes/Visual.asset";
        VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
        if (profile != null) return profile;

        profile = VolumeProfileFactory.CreateVolumeProfileAtPath(path);

        Tonemapping tonemapping = VolumeProfileFactory.CreateVolumeComponent<Tonemapping>(profile, false, false);
        tonemapping.mode.Override(TonemappingMode.Neutral);

        Bloom bloom = VolumeProfileFactory.CreateVolumeComponent<Bloom>(profile, false, false);
        bloom.threshold.Override(1.1f);
        bloom.intensity.Override(0.35f);

        ColorAdjustments colors = VolumeProfileFactory.CreateVolumeComponent<ColorAdjustments>(profile, false, false);
        colors.postExposure.Override(0.25f);
        colors.contrast.Override(6f);
        colors.saturation.Override(8f);

        Vignette vignette = VolumeProfileFactory.CreateVolumeComponent<Vignette>(profile, false, false);
        vignette.intensity.Override(0.22f);

        foreach (VolumeComponent part in profile.components) EditorUtility.SetDirty(part);
        EditorUtility.SetDirty(profile);
        return profile;
    }

    // ------------------------------------------------------------------ jogador

    static PlayerAttack BuildPlayer()
    {
        GameObject player = new GameObject("Jogador");
        player.transform.position = new Vector3(2.5f, 0f, -13.4f);   // na recepção, de costas para a rua
        CharacterController body = player.AddComponent<CharacterController>();
        body.height = 1.8f;
        body.radius = 0.4f;
        body.center = new Vector3(0f, 0.9f, 0f);
        body.minMoveDistance = 0f;

        GameObject eyes = new GameObject("Camera");
        eyes.tag = "MainCamera";
        Put(eyes.transform, player.transform, new Vector3(0f, 1.65f, 0f), Quaternion.identity);
        eyes.AddComponent<AudioListener>();
        CameraShake shake = eyes.AddComponent<CameraShake>();
        Camera view = eyes.AddComponent<Camera>();
        view.fieldOfView = 60f;
        view.nearClipPlane = 0.05f;
        view.farClipPlane = 150f;
        view.clearFlags = CameraClearFlags.SolidColor;
        view.backgroundColor = Hex("CFE8F7");   // céu que aparece nas janelas
        UniversalAdditionalCameraData extra = view.GetUniversalAdditionalCameraData();
        extra.renderPostProcessing = true;
        extra.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;

        PlayerController controller = player.AddComponent<PlayerController>();
        Set(controller, "cam", eyes.transform);

        PlayerAttack attack = player.AddComponent<PlayerAttack>();
        Set(attack, "cam", eyes.transform);
        Set(attack, "shake", shake);
        Set(attack, "swingSounds", Sounds("vento"));
        Set(attack, "noEffectSound", Sound("sem_efeito"));

        Transform hands = new GameObject("Maos").transform;
        hands.SetParent(eyes.transform, false);
        HandsView handsView = hands.gameObject.AddComponent<HandsView>();
        Set(handsView, "attack", attack);
        Set(handsView, "body", body);
        Set(handsView, "rightHand", Hand("Punho_direito", hands, new Vector3(0.16f, -0.17f, 0.45f), new Vector3(-26f, -13f, -9f)));
        Set(handsView, "leftHand", Hand("Punho_esquerdo", hands, new Vector3(-0.16f, -0.18f, 0.43f), new Vector3(-26f, 13f, 9f)));

        // As ferramentas começam escondidas; o HandsView mostra quando o jogador pega
        Transform extinguisher = Hand("Extintor_na_mao", hands, new Vector3(0.16f, -0.2f, 0.62f), new Vector3(-7f, 9f, 0f));
        Transform sledgehammer = Hand("Marreta_na_mao", hands, new Vector3(0.17f, -0.2f, 0.5f), new Vector3(35f, 0f, -16f));
        extinguisher.gameObject.SetActive(false);
        sledgehammer.gameObject.SetActive(false);
        Set(handsView, "extinguisher", extinguisher);
        Set(handsView, "sledgehammer", sledgehammer);

        PlayerGun gun = player.AddComponent<PlayerGun>();
        Set(gun, "cam", eyes.transform);
        Set(gun, "attack", attack);
        Set(gun, "shake", shake);
        Set(gun, "controller", controller);
        Set(gun, "shotSound", Sound("tiro"));
        Set(gun, "emptySound", Sound("tiro_seco"));
        Set(gun, "reloadSound", Sound("recarrega"));
        Set(gun, "drawSound", Sound("sacar"));
        BuildGunView(hands, gun, attack);

        PlayerGrab grab = player.AddComponent<PlayerGrab>();
        Set(grab, "cam", eyes.transform);
        Set(grab, "attack", attack);
        Set(grab, "hands", handsView);
        Set(grab, "grabSound", Sound("agarrar"));
        Set(grab, "throwSound", Sound("arremesso"));

        SetLayer(player, GameLayers.Player);
        return attack;
    }

    static PlayerHealth BuildPlayerHealth(PlayerAttack player, GameManager game)
    {
        PlayerHealth health = player.gameObject.AddComponent<PlayerHealth>();
        Set(health, "game", game);
        Set(health, "controller", player.GetComponent<PlayerController>());
        Set(health, "attack", player);
        Set(health, "body", player.GetComponent<CharacterController>());
        Set(health, "view", player.GetComponentInChildren<CameraShake>());
        Set(health, "hurtSounds", Sounds("jogador_apanha"));
        Set(health, "fallSound", Sound("jogador_cai"));
        return health;
    }

    static void BuildGunView(Transform hands, PlayerGun gun, PlayerAttack attack)
    {
        Transform model = Hand("Pistola_na_mao", hands, new Vector3(0.145f, -0.17f, 0.38f), new Vector3(0f, -2f, 0f));
        Transform slide = Hand("Ferrolho", model, Vector3.zero, Vector3.zero);
        Transform magazine = Hand("Pente", model, Vector3.zero, Vector3.zero);
        Transform loadingHand = Hand("Mao_do_pente", model, Vector3.zero, Vector3.zero);
        Transform flash = Hand("Clarao", model, new Vector3(0f, 0.075f, 0.25f), Vector3.zero);
        Light light = new GameObject("Luz do tiro").AddComponent<Light>();
        Put(light.transform, flash, new Vector3(0f, 0f, 0.1f), Quaternion.identity);
        light.type = LightType.Point;
        light.color = Hex("FFC46B");
        light.intensity = 3f;
        light.range = 7f;
        light.shadows = LightShadows.None;

        GameObject hole = SpawnModel("Furo");
        hole.transform.SetParent(hands, false);
        hole.SetActive(false);

        GunView view = hands.gameObject.AddComponent<GunView>();
        Set(view, "gun", gun);
        Set(view, "attack", attack);
        Set(view, "model", model);
        Set(view, "slide", slide);
        Set(view, "magazine", magazine);
        Set(view, "loadingHand", loadingHand);
        Set(view, "spentCase", Scrap("Capsula", hands, 0.008f, Vector3.zero, "capsula"));
        Set(view, "emptyMagazine", Scrap("Pente", hands, 0.017f, new Vector3(0f, 0f, 90f), "pente"));
        Set(view, "flash", flash.gameObject);
        Set(view, "hole", hole);
    }

    // O que cai da pistola: fica desligado na cena, e o GunView joga uma cópia
    static GunScrap Scrap(string model, Transform parent, float height, Vector3 lying, string sound)
    {
        GunScrap scrap = Hand(model, parent, Vector3.zero, Vector3.zero).gameObject.AddComponent<GunScrap>();
        Set(scrap, "height", height);
        Set(scrap, "lying", lying);
        Set(scrap, "sound", Sound(sound));
        scrap.gameObject.SetActive(false);
        return scrap;
    }

    static Transform Hand(string model, Transform parent, Vector3 position, Vector3 angles)
    {
        GameObject hand = SpawnModel(model);
        Put(hand.transform, parent, position, Quaternion.Euler(angles));
        foreach (Renderer renderer in hand.GetComponentsInChildren<Renderer>(true))
            renderer.shadowCastingMode = ShadowCastingMode.Off;
        return hand.transform;
    }

    // ------------------------------------------------------------------ chefe

    // Para cada ponto vital, um lugar ao lado dele (sem tapar a frente) e outro no corredor, de frente para a porta
    static GuardPost[] BuildGuardPosts(Transform furniture, Breakable[] vitals)
    {
        string[] doors = { "Porta_vidro", "Grade", "Porta_aco" };   // na ordem dos pontos vitais
        Transform parent = new GameObject("Guarda do chefe").transform;
        Breakable[] items = furniture.GetComponentsInChildren<Breakable>();

        GuardPost[] posts = new GuardPost[vitals.Length];
        for (int i = 0; i < posts.Length; i++)
        {
            Transform vital = vitals[i].transform;
            Breakable door = items.First(item => item.name == doors[i]);
            Transform spot = Station(parent, vital.name, vital.TransformPoint(new Vector3(1.45f, 0f, 1f)), 0f);

            // O punho alcança 1,04 m
            Vector3 hallway = door.transform.position;
            hallway.z += hallway.z > -6.1f ? -1.08f : 1.08f;
            Transform front = Station(parent, "Na frente: " + door.name, hallway, 0f);

            posts[i] = spot.gameObject.AddComponent<GuardPost>();
            Set(posts[i], "vital", vitals[i]);
            Set(posts[i], "door", door);
            Set(posts[i], "doorSpot", front);
        }
        return posts;
    }

    static readonly string[] DefenseSounds =
    {
        "blindagem_fecha", "blindagem_abre", "chefe_apanha_1", "chefe_apanha_2", "chefe_apanha_3", "chefe_cai", "chefe_custo",
        "arremesso", "jogador_apanha_1", "jogador_apanha_2", "jogador_cai",
    };

    static readonly string[] FightSounds = { "chefe_demitido", "carimbo" };

    // Uma caixa de vidro para cada ponto vital, na mesma ordem deles. Só a do último sobe.
    static readonly string[] ShieldModels = { "Blindagem_servidor", "Blindagem_gerador", "Blindagem_cofre" };

    static void BuildShields(Breakable[] vitals)
    {
        Transform parent = new GameObject("Blindagens").transform;
        for (int i = 0; i < vitals.Length; i++)
        {
            Transform vital = vitals[i].transform;
            Transform place = Station(parent, ShieldModels[i], vital.position, vital.eulerAngles.y);
            GameObject cage = SpawnModel(ShieldModels[i], place, Vector3.zero, 0f);
            VitalShield shield = place.gameObject.AddComponent<VitalShield>();
            Set(shield, "vital", vitals[i]);
            Set(shield, "cage", cage.transform);
            Set(shield, "height", LocalBounds(cage).max.y);
            Set(shield, "closeSound", Sound("blindagem_fecha"));
            Set(shield, "openSound", Sound("blindagem_abre"));
            cage.SetActive(false);
        }
    }

    static BossBrain BuildBoss(GameManager game, GameHud hud, PlayerHealth player, Elevator elevator, NavMeshData floor,
                               GuardPost[] posts, Transform furniture)
    {
        GameObject boss = new GameObject("Chefe");
        boss.transform.position = new Vector3(15.15f, 0f, -6.1f);        // dentro do elevador
        boss.transform.rotation = Quaternion.Euler(0f, -90f, 0f);        // de frente para o corredor

        AnimatorController moves = BuildBossMoves();
        GameObject model = SpawnModel("Chefe");
        model.transform.SetParent(boss.transform, false);
        foreach (SkinnedMeshRenderer skin in model.GetComponentsInChildren<SkinnedMeshRenderer>())
            skin.updateWhenOffscreen = true;                             // senão ele some quando cai

        Animator animator = model.GetComponent<Animator>();
        if (animator == null) animator = model.AddComponent<Animator>();
        animator.runtimeAnimatorController = moves;
        animator.applyRootMotion = false;                                // quem anda é o agente

        CapsuleCollider body = boss.AddComponent<CapsuleCollider>();
        body.radius = 0.35f;
        body.height = BossHeight;
        body.center = new Vector3(0f, BossHeight / 2f, 0f);
        boss.AddComponent<Rigidbody>().isKinematic = true;               // empurra os cacos, e nada empurra ele

        NavMeshAgent agent = boss.AddComponent<NavMeshAgent>();
        agent.radius = BossRadius;
        agent.height = BossHeight;
        agent.speed = 2.4f;
        agent.acceleration = 8f;
        agent.angularSpeed = 400f;
        agent.stoppingDistance = 0.1f;
        agent.enabled = false;

        BossVoice voice = boss.AddComponent<BossVoice>();
        Set(voice, "game", game);
        Set(voice, "hud", hud);
        Set(voice, "mouth", Speaker(boss.transform, "Voz", null, 0.9f, false));
        Set(voice, "threat", Sound("chefe_bronca"));
        Set(voice, "plea", Sound("chefe_pedido"));
        Set(voice, "complaint", Sound("chefe_custo"));
        Set(voice, "dismissal", Sound("chefe_demitido"));
        Set(voice, "suspicion", Sound("chefe_papeis"));
        Set(voice, "hurtSounds", Sounds("chefe_apanha"));
        Set(voice, "fallSound", Sound("chefe_cai"));

        BossHealth health = boss.AddComponent<BossHealth>();
        Set(health, "game", game);
        Set(health, "body", body);
        Set(health, "head", Bone(model, "Cabeca"));
        Set(health, "neck", Bone(model, "Pescoco"));
        Set(game, "boss", health);
        Set(voice, "health", health);

        // O que ele pode pegar para arremessar
        Breakable[] throwables = furniture.GetComponentsInChildren<Breakable>().Where(item => item.IsLight).ToArray();

        BossBrain brain = boss.AddComponent<BossBrain>();
        Set(brain, "voice", voice);
        Set(voice, "brain", brain);
        Set(brain, "game", game);
        Set(brain, "elevator", elevator);
        Set(brain, "health", health);
        Set(brain, "player", player);
        Set(brain, "posts", posts);
        Set(brain, "animator", animator);
        Set(brain, "body", body);
        Set(brain, "leftHand", Bone(model, "Mao_E"));
        Set(brain, "rightHand", Bone(model, "Mao_D"));
        Set(brain, "throwables", throwables);
        Set(brain, "throwSound", Sound("arremesso"));
        Set(brain, "agent", agent);
        Set(brain, "floor", floor);
        return brain;
    }

    static Transform Bone(GameObject model, string name) =>
        model.GetComponentsInChildren<Transform>().First(bone => bone.name == name);

    // Um estado para cada animação do modelo, sem setas entre eles: quem troca é o BossBrain
    static AnimatorController BuildBossMoves()
    {
        string path = root + "/Modelos/Chefe.fbx";
        ModelImporter importer = (ModelImporter)AssetImporter.GetAtPath(path);
        ModelImporterClipAnimation[] takes = importer.defaultClipAnimations;
        foreach (ModelImporterClipAnimation take in takes)
        {
            take.name = take.takeName.Substring(take.takeName.LastIndexOf('|') + 1);   // "Esqueleto|Andar" vira "Andar"
            take.loopTime = take.name == "Parado" || take.name == "Andar";
        }
        importer.animationType = ModelImporterAnimationType.Generic;
        importer.preserveHierarchy = true;
        importer.clipAnimations = takes;
        importer.SaveAndReimport();

        AnimatorController moves = AnimatorController.CreateAnimatorControllerAtPath(root + "/Ajustes/Chefe.controller");
        AnimatorStateMachine states = moves.layers[0].stateMachine;
        foreach (AnimationClip clip in AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>())
        {
            if (clip.name.StartsWith("__preview__")) continue;
            AnimatorState state = states.AddState(clip.name);
            state.motion = clip;
            if (clip.name == "Parado") states.defaultState = state;
        }
        return moves;
    }

    // ------------------------------------------------------------------ tela

    static GameHud BuildHud(GameManager game, PlayerAttack player, int objects)
    {
        GameObject screen = new GameObject("Tela", typeof(Canvas), typeof(CanvasScaler));
        screen.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = screen.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        Color cream = Hex("FFF6E0"), gold = Hex("F0BE3C");
        Vector2 top = new Vector2(0.5f, 1f), topRight = Vector2.one, middle = new Vector2(0.5f, 0.5f), bottom = new Vector2(0.5f, 0f);

        RectTransform money = Panel(screen.transform, "Prejuizo", top, new Vector2(0f, -36f), new Vector2(640f, 150f));
        Text damage = Label(money, "Valor", "Prejuízo: R$ 0", 60, cream, TextAnchor.MiddleCenter, new Rect(0f, 60f, 640f, 80f));
        damage.rectTransform.pivot = middle;   // cresce a partir do meio
        damage.rectTransform.anchoredPosition = new Vector2(320f, 100f);
        Text raise = Label(money, "Aumento", GameHud.Compare(0, 500), 34, gold, TextAnchor.MiddleCenter, new Rect(0f, 14f, 640f, 50f));

        RectTransform goals = Panel(screen.transform, "Objetivo", topRight, new Vector2(-36f, -36f), new Vector2(470f, 132f));
        Text vitals = Label(goals, "Vitais", "Pontos vitais: 0 de 3", 42, cream, TextAnchor.MiddleCenter, new Rect(0f, 58f, 470f, 64f));
        Text remaining = Label(goals, "Inteiros", objects + " objetos inteiros", 30, gold, TextAnchor.MiddleCenter, new Rect(0f, 14f, 470f, 44f));

        Image dot = Dot(screen.transform, "Mira", 14f);
        dot.color = new Color(1f, 1f, 1f, 0.85f);
        RectTransform prompt = Panel(screen.transform, "Dica da mira", middle, new Vector2(0f, -70f), new Vector2(400f, 58f));
        Text promptText = Label(prompt, "Texto da mira", "", 28, cream, TextAnchor.MiddleCenter, new Rect(0f, 0f, 400f, 58f));
        prompt.gameObject.SetActive(false);

        RectTransform hint = Panel(screen.transform, "Dica", bottom, new Vector2(0f, 36f), new Vector2(1040f, 120f));
        Label(hint, "Texto", "WASD anda   •   Botão esquerdo bate (pode segurar)\nBotão direito pega e arremessa   •   Segure R para recomeçar", 32, cream,
              TextAnchor.MiddleCenter, new Rect(0f, 0f, 1040f, 120f));

        RectTransform message = Panel(screen.transform, "Aviso", bottom, new Vector2(0f, 168f), new Vector2(1160f, 88f));
        Text messageText = Label(message, "Texto do aviso", "", 38, gold, TextAnchor.MiddleCenter, new Rect(0f, 0f, 1160f, 88f));
        message.gameObject.SetActive(false);

        RectTransform speech = Panel(screen.transform, "Fala", bottom, new Vector2(0f, 272f), new Vector2(1160f, 184f));
        RawImage face = Picture(speech, "Chefe_rosto", 152f, 152f);
        Pin(face.rectTransform, speech, Vector2.zero, new Vector2(16f, 16f), new Vector2(152f, 152f));
        Text speaker = Label(speech, "Quem fala", "", 28, gold, TextAnchor.MiddleLeft, new Rect(194f, 134f, 940f, 40f));
        Text speechText = Label(speech, "Texto da fala", "", 38, cream, TextAnchor.MiddleLeft, new Rect(194f, 12f, 940f, 122f));
        speech.gameObject.SetActive(false);

        GameHud hud = screen.AddComponent<GameHud>();
        Set(hud, "game", game);
        Set(hud, "player", player);
        Set(hud, "damageText", damage);
        Set(hud, "raiseText", raise);
        Set(hud, "vitalsText", vitals);
        Set(hud, "remainingText", remaining);
        Set(hud, "hint", hint.gameObject);
        Set(hud, "messageBox", message.gameObject);
        Set(hud, "messageText", messageText);
        Set(hud, "speech", speech.gameObject);
        Set(hud, "speakerText", speaker);
        Set(hud, "speechText", speechText);

        AimHud aim = screen.AddComponent<AimHud>();
        Set(aim, "grab", player.GetComponent<PlayerGrab>());
        Set(aim, "gun", player.GetComponent<PlayerGun>());
        Set(aim, "hud", hud);
        Set(aim, "dot", dot);
        Set(aim, "promptBox", prompt.gameObject);
        Set(aim, "prompt", promptText);
        Set(aim, "grabColor", gold);
        SetLayer(screen, 5);   // camada UI do Unity
        return hud;
    }

    // Vida do jogador embaixo, à esquerda, em cima da raiva; chefe embaixo do quadro dos pontos vitais. Só aparecem quando ele chega.
    static void BuildDefenseHud(GameHud hud, GameManager game, PlayerAttack attack, PlayerHealth player, BossBrain boss)
    {
        Color cream = Hex("FFF6E0"), gold = Hex("F0BE3C"), empty = new Color(1f, 1f, 1f, 0.14f);
        Transform screen = hud.transform;

        RectTransform life = Panel(screen, "Vida", Vector2.zero, new Vector2(36f, 142f), new Vector2(330f, 104f));
        Label(life, "Nome", "Vida", 30, cream, TextAnchor.MiddleLeft, new Rect(24f, 50f, 150f, 44f));
        Text lifeText = Label(life, "Quanto", "100", 38, cream, TextAnchor.MiddleCenter, new Rect(226f, 50f, 90f, 44f));
        Bar(life, "Fundo da vida", new Vector2(22f, 22f), new Vector2(286f, 24f), empty);
        Image lifeBar = Bar(life, "Barra da vida", new Vector2(22f, 22f), new Vector2(286f, 24f), Hex("6BC46D"));
        life.gameObject.SetActive(false);

        RectTransform duel = Panel(screen, "Chefe", Vector2.one, new Vector2(-36f, -254f), new Vector2(470f, 118f));
        Text bossText = Label(duel, "Situacao", "Derrube o chefe", 34, gold, TextAnchor.MiddleCenter, new Rect(0f, 58f, 470f, 50f));
        Image bossBack = Bar(duel, "Fundo do chefe", new Vector2(35f, 24f), new Vector2(400f, 22f), empty);
        Image bossBar = Bar(duel, "Barra do chefe", new Vector2(35f, 24f), new Vector2(400f, 22f), gold);
        bossBack.gameObject.SetActive(false);
        bossBar.gameObject.SetActive(false);
        Image[] marks = new Image[boss.GetComponent<BossHealth>().HitsToStun];
        for (int i = 0; i < marks.Length; i++)
        {
            marks[i] = Dot(duel, "Golpe " + (i + 1), 34f);
            Pin(marks[i].rectTransform, duel, Vector2.zero, new Vector2(218f + 58f * (i - (marks.Length - 1) / 2f), 18f), new Vector2(34f, 34f));
        }
        duel.gameObject.SetActive(false);

        // Cobrem a tela toda, atrás dos painéis
        Image darkness = new GameObject("Desmaio", typeof(RectTransform)).AddComponent<Image>();
        darkness.color = new Color(0.02f, 0.02f, 0.025f, 0f);
        Cover(darkness, screen);
        RawImage hurt = Picture(screen, "Dano", 1920f, 1080f);
        hurt.color = new Color(1f, 1f, 1f, 0f);
        Cover(hurt, screen);

        DefenseHud defense = screen.gameObject.AddComponent<DefenseHud>();
        Set(defense, "game", game);
        Set(defense, "hud", hud);
        Set(defense, "attack", attack);
        Set(defense, "player", player);
        Set(defense, "boss", boss);
        Set(defense, "bossHealth", boss.GetComponent<BossHealth>());
        Set(defense, "lifePanel", life.gameObject);
        Set(defense, "lifeText", lifeText);
        Set(defense, "lifeBar", lifeBar);
        Set(defense, "healthy", Hex("6BC46D"));
        Set(defense, "weak", Hex("E0452F"));
        Set(defense, "hurtTint", hurt);
        Set(defense, "darkness", darkness);
        Set(defense, "bossPanel", duel.gameObject);
        Set(defense, "bossText", bossText);
        Set(defense, "hitMarks", marks);
        Set(defense, "bossBarBack", bossBack.gameObject);
        Set(defense, "bossBar", bossBar);
        Set(defense, "openColor", gold);
        Set(defense, "bossColor", Hex("E0452F"));
        Set(defense, "markOff", empty);
        Set(defense, "markOn", Hex("E4772E"));
        foreach (Component part in new Component[] { life, duel, darkness, hurt }) SetLayer(part.gameObject, 5);
    }

    // Balas no canto, que só aparecem depois que o jogador pega a pistola
    static void BuildGunHud(GameHud hud, PlayerGun gun)
    {
        RectTransform panel = Panel(hud.transform, "Pistola", new Vector2(1f, 0f), new Vector2(-36f, 36f), new Vector2(376f, 104f));
        Text bullets = Label(panel, "Balas", "7 / 0", 46, Hex("FFF6E0"), TextAnchor.MiddleCenter, new Rect(0f, 42f, 376f, 58f));
        Text keys = Label(panel, "Teclas", "", 22, Hex("F0BE3C"), TextAnchor.MiddleCenter, new Rect(0f, 8f, 376f, 36f));
        panel.gameObject.SetActive(false);

        GunHud view = hud.gameObject.AddComponent<GunHud>();
        Set(view, "gun", gun);
        Set(view, "hud", hud);
        Set(view, "panel", panel.gameObject);
        Set(view, "bulletsText", bullets);
        Set(view, "keysText", keys);
        Set(view, "normal", Hex("FFF6E0"));
        Set(view, "low", Hex("E0452F"));
        SetLayer(panel.gameObject, 5);

        // O X que aparece em volta da mira quando o tiro vale, e a palavra embaixo
        RectTransform mark = (RectTransform)new GameObject("Acerto", typeof(RectTransform)).transform;
        Vector2 middle = new Vector2(0.5f, 0.5f);
        Pin(mark, hud.transform, middle, Vector2.zero, new Vector2(80f, 80f));
        Image[] lines = new Image[4];
        for (int i = 0; i < lines.Length; i++)
        {
            float angle = 45f + 90f * i;
            lines[i] = new GameObject("Risco " + (i + 1), typeof(RectTransform)).AddComponent<Image>();
            lines[i].raycastTarget = false;
            Pin(lines[i].rectTransform, mark, middle, Quaternion.Euler(0f, 0f, angle) * new Vector3(24f, 0f, 0f), new Vector2(20f, 5f));
            lines[i].rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
        mark.gameObject.SetActive(false);
        RectTransform wordBox = Panel(hud.transform, "Palavra do acerto", middle, new Vector2(0f, -140f), new Vector2(230f, 58f));
        Text word = Label(wordBox, "Palavra", "", 34, Hex("F0BE3C"), TextAnchor.MiddleCenter, new Rect(0f, 0f, 230f, 58f));
        wordBox.gameObject.SetActive(false);

        ShotHud shots = hud.gameObject.AddComponent<ShotHud>();
        Set(shots, "gun", gun);
        Set(shots, "mark", mark.gameObject);
        Set(shots, "lines", lines);
        Set(shots, "wordBox", wordBox.gameObject);
        Set(shots, "word", word);
        Set(shots, "special", Hex("F0BE3C"));
        Set(shots, "specialSound", Sound("acerto"));
        SetLayer(mark.gameObject, 5);
        SetLayer(wordBox.gameObject, 5);
    }

    // A raiva do jogador: a barra embaixo, à esquerda, e os riscos de velocidade na tela toda
    static void BuildRage(GameHud hud, GameManager game, PlayerAttack attack, PlayerHealth health, BossBrain boss)
    {
        PlayerRage rage = attack.gameObject.AddComponent<PlayerRage>();
        Set(rage, "game", game);
        Set(rage, "boss", boss.GetComponent<BossHealth>());
        Set(rage, "health", health);
        Set(rage, "controller", attack.GetComponent<PlayerController>());
        Set(rage, "attack", attack);
        Set(rage, "body", attack.GetComponent<CharacterController>());
        Set(rage, "view", attack.GetComponentInChildren<CameraShake>());
        Set(rage, "fullSound", Sound("raiva_cheia"));
        Set(rage, "chargeSound", Sound("investida"));
        Set(rage, "crashSound", Sound("trombada"));

        Color cream = Hex("FFF6E0"), gold = Hex("F0BE3C"), orange = Hex("E4772E");
        RectTransform panel = Panel(hud.transform, "Raiva", Vector2.zero, new Vector2(36f, 36f), new Vector2(330f, 94f));
        Label(panel, "Nome", "Raiva", 30, cream, TextAnchor.MiddleLeft, new Rect(24f, 44f, 120f, 44f));
        Text key = Label(panel, "Tecla", "Espaço!", 30, gold, TextAnchor.MiddleCenter, new Rect(186f, 44f, 136f, 44f));
        key.gameObject.SetActive(false);
        Bar(panel, "Fundo da raiva", new Vector2(22f, 20f), new Vector2(286f, 24f), new Color(1f, 1f, 1f, 0.14f));
        Image bar = Bar(panel, "Barra da raiva", new Vector2(22f, 20f), new Vector2(286f, 24f), orange);
        RawImage lines = Picture(hud.transform, "Velocidade", 1920f, 1080f);
        lines.color = new Color(1f, 1f, 1f, 0f);
        Cover(lines, hud.transform);

        RageHud view = hud.gameObject.AddComponent<RageHud>();
        Set(view, "rage", rage);
        Set(view, "hud", hud);
        Set(view, "bar", bar);
        Set(view, "keyText", key.gameObject);
        Set(view, "speedLines", lines);
        Set(view, "filling", orange);
        Set(view, "full", gold);
        SetLayer(panel.gameObject, 5);
        SetLayer(lines.gameObject, 5);
    }

    // Quantas provas já apareceram, o papel de quem acabou de achar uma e a pasta aberta com o Tab
    static void BuildEvidenceHud(GameHud hud, GameManager game, PlayerAttack player, BossBrain boss, EvidenceCase evidence, VictoryScreen ending)
    {
        Color gold = Hex("F0BE3C"), cream = Hex("FFF6E0");
        Vector2 middle = new Vector2(0.5f, 0.5f);
        RectTransform count = Panel(hud.transform, "Provas", Vector2.one, new Vector2(-36f, -180f), new Vector2(470f, 62f));
        Text counter = Label(count, "Quantas", "Provas (Tab): 0 de " + evidence.Total, 32, gold, TextAnchor.MiddleCenter, new Rect(0f, 0f, 470f, 62f));

        count.SetAsFirstSibling();   // o jornal do final passa por cima

        RectTransform found = Panel(hud.transform, "Prova achada", new Vector2(1f, 0.5f), new Vector2(-36f, -60f), new Vector2(580f, 372f));
        EvidencePage newPage = BuildPage(found, false);

        RectTransform folder = Panel(hud.transform, "Pasta", middle, Vector2.zero, new Vector2(1860f, 1044f));
        folder.GetComponent<Image>().color = Hex("B98645");
        Label(folder, "Titulo da pasta", "PARA ONDE FOI O AUMENTO?", 60, cream, TextAnchor.MiddleCenter, new Rect(0f, 912f, 1860f, 100f));
        Label(folder, "Como fecha", "Solte o Tab para fechar", 30, cream, TextAnchor.MiddleCenter, new Rect(0f, 16f, 1860f, 50f));
        EvidencePage[] pages = new EvidencePage[evidence.Total];
        for (int i = 0; i < pages.Length; i++)
        {
            Vector2 corner = new Vector2(36f + 604f * (i % 3), i < 3 ? 500f : 92f);
            RectTransform place = Panel(folder, "Papel " + (i + 1), Vector2.zero, corner, new Vector2(580f, 372f));
            pages[i] = BuildPage(place, true);
        }

        EvidenceHud view = hud.gameObject.AddComponent<EvidenceHud>();
        Set(view, "evidence", evidence);
        Set(view, "game", game);
        Set(view, "hud", hud);
        Set(view, "boss", boss.GetComponent<BossVoice>());
        Set(view, "ending", ending);
        Set(view, "counterText", counter);
        Set(view, "folder", folder.gameObject);
        Set(view, "pages", pages);
        Set(view, "newPage", newPage);
        Set(view, "sounds", Speaker(player.transform, "Papel", null, 0.8f, false));
        Set(view, "openSound", Sound("pasta"));
        Set(view, "completeSound", Sound("pasta_completa"));
        found.gameObject.SetActive(false);
        folder.gameObject.SetActive(false);
        foreach (Component part in new Component[] { count, found, folder }) SetLayer(part.gameObject, 5);
    }

    // Papel de 580 x 372. O lugar na pasta também tem o vazio, com a dica de onde procurar.
    static EvidencePage BuildPage(RectTransform place, bool inFolder)
    {
        Color ink = Hex("2B2F36"), red = Hex("C0392B");
        place.GetComponent<Image>().color = inFolder ? new Color(0.2f, 0.12f, 0.05f, 0.35f) : new Color(0f, 0f, 0f, 0f);

        RectTransform paper = Panel(place, "Folha", Vector2.zero, Vector2.zero, new Vector2(580f, 372f));
        paper.GetComponent<Image>().color = Hex("FFF6E0");
        paper.GetComponent<Image>().pixelsPerUnitMultiplier = 1f;
        Text title = Label(paper, "Titulo", "", 36, ink, TextAnchor.MiddleLeft, new Rect(30f, 304f, 520f, 54f));
        Bar(paper, "Linha", new Vector2(30f, 298f), new Vector2(520f, 4f), ink);
        Text body = Label(paper, "Texto", "", 27, ink, TextAnchor.MiddleLeft, new Rect(30f, 86f, 520f, 200f));
        Text amount = Label(paper, "Valor", "", 46, red, TextAnchor.MiddleLeft, new Rect(30f, 16f, 520f, 66f));

        EvidencePage page = place.gameObject.AddComponent<EvidencePage>();
        Set(page, "paper", paper.gameObject);
        Set(page, "titleText", title);
        Set(page, "bodyText", body);
        Set(page, "amountText", amount);
        if (!inFolder) return page;

        RectTransform blank = new GameObject("Falta", typeof(RectTransform)).GetComponent<RectTransform>();
        Pin(blank, place, Vector2.zero, Vector2.zero, new Vector2(580f, 372f));
        Label(blank, "Interrogacao", "?", 130, Hex("F0BE3C"), TextAnchor.MiddleCenter, new Rect(0f, 170f, 580f, 170f));
        Text hint = Label(blank, "Onde procurar", "", 34, Hex("FFF6E0"), TextAnchor.MiddleCenter, new Rect(0f, 50f, 580f, 110f));
        Set(page, "blank", blank.gameObject);
        Set(page, "hintText", hint);
        return page;
    }

    // Um pedido de aumento em papel, que leva o carimbo quando o chefe cai. Com todas as provas, um jornal.
    static VictoryScreen BuildVictoryScreen(GameHud hud, GameManager game, PlayerAttack player, EvidenceCase evidence)
    {
        Color ink = Hex("2B2F36"), pencil = Hex("6B6459");
        RectTransform paper = Panel(hud.transform, "Final", new Vector2(0.5f, 0.5f), new Vector2(0f, 20f), new Vector2(1040f, 620f));
        Image sheet = paper.GetComponent<Image>();
        sheet.color = Hex("FFF6E0");
        sheet.pixelsPerUnitMultiplier = 1f;

        Label(paper, "Titulo", "PEDIDO DE AUMENTO", 64, ink, TextAnchor.MiddleLeft, new Rect(60f, 500f, 920f, 90f));
        Bar(paper, "Linha", new Vector2(60f, 490f), new Vector2(920f, 6f), ink);
        Text request = Label(paper, "Valor pedido", "", 40, ink, TextAnchor.MiddleLeft, new Rect(60f, 416f, 920f, 56f));
        Text damage = Label(paper, "Prejuizo final", "", 40, ink, TextAnchor.MiddleLeft, new Rect(60f, 356f, 920f, 56f));
        Text raise = Label(paper, "Comparacao", "", 40, ink, TextAnchor.MiddleLeft, new Rect(60f, 296f, 920f, 56f));
        Text proofs = Label(paper, "Provas achadas", "", 40, ink, TextAnchor.MiddleLeft, new Rect(60f, 196f, 380f, 56f));
        Label(paper, "Convite", "Quem achar todas\nmuda esta história", 30, pencil, TextAnchor.MiddleLeft, new Rect(60f, 96f, 380f, 96f));
        RawImage stamp = Picture(paper, "Carimbo", 520f, 260f);
        stamp.rectTransform.anchoredPosition = new Vector2(200f, -110f);
        stamp.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 7f);
        Label(paper, "Recomeco", "Aperte R para jogar de novo ou continue quebrando", 30, pencil, TextAnchor.MiddleCenter, new Rect(0f, 14f, 1040f, 50f));
        paper.gameObject.SetActive(false);

        RectTransform news = Panel(hud.transform, "Jornal", new Vector2(0.5f, 0.5f), new Vector2(0f, -90f), new Vector2(1200f, 860f));
        news.GetComponent<Image>().color = Hex("EFE6CF");
        news.GetComponent<Image>().pixelsPerUnitMultiplier = 1f;
        Label(news, "Nome do jornal", "DIÁRIO DA FIRMA", 76, ink, TextAnchor.MiddleCenter, new Rect(0f, 744f, 1200f, 100f));
        Bar(news, "Linha de cima", new Vector2(50f, 738f), new Vector2(1100f, 6f), ink);
        Label(news, "Edicao", "Edição extra   •   Leia antes que o chefe leia", 28, pencil, TextAnchor.MiddleCenter, new Rect(0f, 694f, 1200f, 42f));
        Bar(news, "Linha de baixo", new Vector2(50f, 688f), new Vector2(1100f, 3f), ink);
        Label(news, "Manchete", "AUMENTO DA EQUIPE VIROU\nCARRO DO CHEFE", 66, ink, TextAnchor.MiddleCenter, new Rect(0f, 474f, 1200f, 206f));
        RawImage photo = Picture(news, "Jornal_chefe", 380f, 380f);
        Pin(photo.rectTransform, news, Vector2.zero, new Vector2(50f, 78f), new Vector2(380f, 380f));
        Label(news, "Noticia", "Seis provas mostram para onde foram os\nR$ 120.000 do reajuste: carro, picanha,\nquadros e um troféu que ele deu a si mesmo.\nA equipe vai receber tudo, com atrasados.", 32, ink,
              TextAnchor.MiddleLeft, new Rect(466f, 236f, 690f, 222f));
        Text newsDamage = Label(news, "Prejuizo no jornal", "", 34, ink, TextAnchor.MiddleLeft, new Rect(466f, 158f, 690f, 56f));
        Label(news, "Opiniao", "\"Valeu cada centavo\", diz a equipe.", 32, pencil, TextAnchor.MiddleLeft, new Rect(466f, 108f, 690f, 50f));
        RawImage firedStamp = Picture(news, "Carimbo_demissao", 340f, 170f);
        firedStamp.rectTransform.anchoredPosition = new Vector2(-362f, -278f);
        firedStamp.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 11f);
        Label(news, "Recomeco do jornal", "Aperte R para jogar de novo ou continue quebrando", 30, pencil, TextAnchor.MiddleCenter, new Rect(0f, 14f, 1200f, 50f));
        news.gameObject.SetActive(false);

        VictoryScreen victory = hud.gameObject.AddComponent<VictoryScreen>();
        Set(victory, "game", game);
        Set(victory, "hud", hud);
        Set(victory, "view", player.GetComponentInChildren<CameraShake>());
        Set(victory, "paper", paper.gameObject);
        Set(victory, "requestText", request);
        Set(victory, "damageText", damage);
        Set(victory, "raiseText", raise);
        Set(victory, "stamp", stamp);
        Set(victory, "evidenceText", proofs);
        Set(victory, "evidence", evidence);
        Set(victory, "newspaper", news.gameObject);
        Set(victory, "newspaperDamageText", newsDamage);
        Set(victory, "newspaperStamp", firedStamp);
        Set(victory, "paperSound", Sound("sala_destruida"));
        Set(victory, "stampSound", Sound("carimbo"));
        SetLayer(paper.gameObject, 5);
        SetLayer(news.gameObject, 5);
        return victory;
    }

    static Image Bar(RectTransform parent, string name, Vector2 position, Vector2 size, Color color)
    {
        RectTransform bar = Panel(parent, name, Vector2.zero, position, size);
        Image image = bar.GetComponent<Image>();
        image.pixelsPerUnitMultiplier = 1f;
        image.color = color;
        return image;
    }

    static Image Dot(Transform parent, string name, float size)
    {
        Image dot = new GameObject(name, typeof(RectTransform)).AddComponent<Image>();
        dot.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        dot.raycastTarget = false;
        Pin(dot.rectTransform, parent, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size, size));
        return dot;
    }

    static void Cover(Graphic graphic, Transform screen)
    {
        RectTransform rect = graphic.rectTransform;
        graphic.raycastTarget = false;
        rect.SetParent(screen, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = rect.sizeDelta = Vector2.zero;
        rect.SetAsFirstSibling();
    }

    // A imagem do andar tem 25 pixels por metro e aparece na metade do tamanho, para continuar nítida em telas grandes
    static readonly string[] MapPictures =
        { "Mapa_andar", "Mapa_cone", "Mapa_seta", "Mapa_servidor", "Mapa_gerador", "Mapa_cofre", "Mapa_destruido", "Mapa_chefe" };

    // Mapa no canto de cima, à esquerda. Durante o jogo, o Minimap gira e põe cada coisa no lugar.
    static void BuildMap(Transform screen, PlayerAttack player, Transform furniture, Breakable[] vitals, BossBrain boss, EvidenceCase evidence)
    {
        GameObject corner = new GameObject("Mapa", typeof(RectTransform), typeof(RectMask2D));
        Pin((RectTransform)corner.transform, screen, new Vector2(0f, 1f), new Vector2(12f, -12f), new Vector2(480f, 480f));
        corner.GetComponent<RectMask2D>().softness = new Vector2Int(24, 24);   // com zoom, o mapa some aos poucos na borda

        RawImage floor = Picture(corner.transform, "Mapa_andar", 512f, 256f);

        // Modelo da marca dos móveis: o Minimap faz uma cópia para cada coisa que quebra
        Image mark = new GameObject("Marca", typeof(RectTransform)).AddComponent<Image>();
        mark.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        mark.type = Image.Type.Sliced;
        mark.color = new Color(1f, 0.96f, 0.88f, 0.3f);
        mark.raycastTarget = false;
        Pin(mark.rectTransform, floor.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(10f, 10f));
        mark.gameObject.SetActive(false);

        // A ordem aqui é a ordem do desenho: cone embaixo dos ícones e seta por cima de tudo
        RawImage cone = Picture(corner.transform, "Mapa_cone", 256f, 256f);
        RawImage[] icons =
        {
            Picture(corner.transform, "Mapa_servidor", 32f, 32f),
            Picture(corner.transform, "Mapa_gerador", 32f, 32f),
            Picture(corner.transform, "Mapa_cofre", 32f, 32f),
        };
        RawImage[] envelopes = new RawImage[evidence.Total];
        for (int i = 0; i < envelopes.Length; i++)
        {
            envelopes[i] = Picture(corner.transform, "Mapa_prova", 28f, 28f);
            envelopes[i].gameObject.SetActive(false);
        }
        RawImage bossIcon = Picture(corner.transform, "Mapa_chefe", 36f, 36f);
        bossIcon.gameObject.SetActive(false);
        RawImage arrow = Picture(corner.transform, "Mapa_seta", 32f, 32f);

        Minimap minimap = corner.AddComponent<Minimap>();
        Set(minimap, "map", floor.rectTransform);
        Set(minimap, "arrow", arrow.rectTransform);
        Set(minimap, "cone", cone.rectTransform);
        Set(minimap, "mark", mark.rectTransform);
        Set(minimap, "vitalIcons", icons);
        Set(minimap, "destroyedIcon", LoadPicture("Mapa_destruido"));
        Set(minimap, "player", player.transform);
        Set(minimap, "furniture", furniture);
        Set(minimap, "vitalPoints", vitals);
        Set(minimap, "bossIcon", bossIcon);
        Set(minimap, "boss", boss);
        Set(minimap, "evidenceIcons", envelopes);
        Set(minimap, "evidence", Enumerable.Range(0, evidence.Total).Select(i => evidence[i]).ToArray());
        SetLayer(corner, 5);
    }

    static RawImage Picture(Transform parent, string name, float width, float height)
    {
        RawImage image = new GameObject(name, typeof(RectTransform)).AddComponent<RawImage>();
        image.texture = LoadPicture(name);
        image.raycastTarget = false;
        Pin(image.rectTransform, parent, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(width, height));
        return image;
    }

    static Texture2D LoadPicture(string name)
    {
        string path = root + "/Imagens/" + name + ".png";
        if (AssetImporter.GetAtPath(path) is TextureImporter importer &&
            importer.textureCompression != TextureImporterCompression.Uncompressed)
        {
            importer.textureCompression = TextureImporterCompression.Uncompressed;   // compressão mancha linha fina
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Trilinear;   // nítido também quando a janela do jogo é pequena
            importer.mipMapBias = -0.5f;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static RectTransform Panel(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size)
    {
        Image panel = new GameObject(name, typeof(RectTransform)).AddComponent<Image>();
        panel.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        panel.type = Image.Type.Sliced;
        panel.pixelsPerUnitMultiplier = 0.35f;   // cantos mais redondos
        panel.color = new Color(0.09f, 0.1f, 0.115f, 0.92f);
        panel.raycastTarget = false;
        Pin(panel.rectTransform, parent, anchor, position, size);
        return panel.rectTransform;
    }

    static Text Label(RectTransform parent, string name, string text, int size, Color color, TextAnchor align, Rect area)
    {
        Font font = AssetDatabase.LoadAssetAtPath<Font>(root + "/Fontes/Baloo2_700Bold.ttf");
        Text label = new GameObject(name, typeof(RectTransform)).AddComponent<Text>();
        label.font = font != null ? font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.text = text;
        label.fontSize = size;
        label.color = color;
        label.alignment = align;
        label.horizontalOverflow = HorizontalWrapMode.Overflow;
        label.verticalOverflow = VerticalWrapMode.Overflow;
        label.raycastTarget = false;
        Pin(label.rectTransform, parent, Vector2.zero, area.position, area.size);
        return label;
    }

    // Prende o elemento num canto da tela (ou do painel)
    static void Pin(RectTransform rect, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
    {
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
    }

    // ------------------------------------------------------------------ utilidades

    static void Put(Transform child, Transform parent, Vector3 position, Quaternion rotation)
    {
        child.SetParent(parent, false);
        child.localPosition = position;
        child.localRotation = rotation;
    }

    static void SetLayer(GameObject target, int layer)
    {
        foreach (Transform child in target.GetComponentsInChildren<Transform>(true)) child.gameObject.layer = layer;
    }

    // Caixa que envolve todas as malhas, nas medidas do próprio objeto
    static Bounds LocalBounds(GameObject target)
    {
        Bounds total = new Bounds();
        bool first = true;
        foreach (MeshFilter filter in target.GetComponentsInChildren<MeshFilter>(true))
        {
            Bounds mesh = filter.sharedMesh.bounds;
            for (int corner = 0; corner < 8; corner++)
            {
                Vector3 side = new Vector3((corner & 1) == 0 ? -1f : 1f, (corner & 2) == 0 ? -1f : 1f, (corner & 4) == 0 ? -1f : 1f);
                Vector3 world = filter.transform.TransformPoint(mesh.center + Vector3.Scale(mesh.extents, side));
                Vector3 local = target.transform.InverseTransformPoint(world);
                if (first) total = new Bounds(local, Vector3.zero);
                else total.Encapsulate(local);
                first = false;
            }
        }
        return total;
    }

    static AudioClip Sound(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>(root + "/Sons/" + name + ".wav");

    // golpe_1, golpe_2, golpe_3...
    static AudioClip[] Sounds(string name)
    {
        List<AudioClip> clips = new List<AudioClip>();
        for (AudioClip clip = Sound(name + "_1"); clip != null; clip = Sound(name + "_" + (clips.Count + 1))) clips.Add(clip);
        return clips.ToArray();
    }

    static Color Hex(string hex) => ColorUtility.TryParseHtmlString("#" + hex, out Color color) ? color : Color.magenta;

    // Preenche um campo [SerializeField], como se fosse no Inspector
    static void Set(Component target, string field, object value)
    {
        SerializedObject data = new SerializedObject(target);
        SerializedProperty property = data.FindProperty(field);
        if (property == null)
        {
            Debug.LogError("O script " + target.GetType().Name + " não tem o campo " + field, target);
            return;
        }

        switch (value)
        {
            case int number:
                property.intValue = number;
                break;
            case float amount:
                property.floatValue = amount;
                break;
            case string words:
                property.stringValue = words;
                break;
            case bool flag:
                property.boolValue = flag;
                break;
            case Color color:
                property.colorValue = color;
                break;
            case Vector3 vector:
                property.vector3Value = vector;
                break;
            case Tool tool:
                property.enumValueIndex = (int)tool;
                break;
            case Object[] list:
                property.arraySize = list.Length;
                for (int i = 0; i < list.Length; i++)
                    property.GetArrayElementAtIndex(i).objectReferenceValue = list[i];
                break;
            case Object reference:
                property.objectReferenceValue = reference;
                break;
        }
        data.ApplyModifiedPropertiesWithoutUndo();
        Record(target);
    }

    // Mudança feita numa cópia de prefab some ao salvar a cena se o Unity não for avisado
    static void Record(Component target)
    {
        if (PrefabUtility.IsPartOfPrefabInstance(target)) PrefabUtility.RecordPrefabInstancePropertyModifications(target);
    }
}
