using System.Collections.Generic;
using LostExplorer.Island;
using UnityEngine;
using UnityEngine.Rendering;

namespace LostExplorer
{
    /// <summary>
    /// The island starts grey and wakes up with the awakening level of the progress.
    /// The rules are in AwakeningRules, AwakeningLook and AwakeningMaterials.
    /// "Screens > Island > Add Awakening" adds this and fills the fields.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class IslandAwakening : MonoBehaviour
    {
        private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private static readonly int Smoothness = Shader.PropertyToID("_Smoothness");
        private static readonly int AsleepMap = Shader.PropertyToID("_AsleepMap");
        private static readonly int AsleepColor = Shader.PropertyToID("_AsleepColor");
        private static readonly int Cage = Shader.PropertyToID("_Cage");
        private static readonly int Middle = Shader.PropertyToID("_Middle");
        private static readonly int Soft = Shader.PropertyToID("_Soft");
        private static readonly int[] Rings =
        {
            Shader.PropertyToID("_Ring1"), Shader.PropertyToID("_Ring2"), Shader.PropertyToID("_Ring3")
        };

        [SerializeField] private ProgressManager progress;

        [Header("Where the waves start")]
        [SerializeField] private Transform spiritCage;
        [SerializeField] private Transform symbolStones;
        [SerializeField] private Transform ancientGate;

        [Header("Light and sky")]
        [SerializeField] private Light sun;
        [SerializeField] private Camera view;

        [Header("Materials")]
        [SerializeField] private Shader groundShader;
        [Tooltip("The materials of the MaterialsGallery that end with _asleep.")]
        [SerializeField] private Material[] asleepMaterials = new Material[0];

        private readonly AwakeningClock clock = new AwakeningClock();
        private readonly List<Sleeper> sleepers = new List<Sleeper>();
        private readonly List<Ground> grounds = new List<Ground>();

        // The gallery files never change. These copies live only while the scene runs.
        private readonly Dictionary<string, Material> copies = new Dictionary<string, Material>();

        private ProgressState state;
        private AwakeningLook fromLook, look;

        /// <summary>One renderer of a plant, a rock or the decoration.</summary>
        private sealed class Sleeper
        {
            public Renderer Renderer;
            public Material[] Awake, Asleep; // Both are null for flowers, which are hidden.
            public int WakeLevel;
            public float FromCage, FromStones, FromGate;
            public bool IsAwake = true;
        }

        /// <summary>The ground or the path: one large object that blends.</summary>
        private sealed class Ground
        {
            public Renderer Renderer;
            public Material Awake, Blend;
        }

        private void Start()
        {
            if (progress == null) progress = FindAnyObjectByType<ProgressManager>();
            if (progress == null || spiritCage == null || symbolStones == null || ancientGate == null)
            {
                Debug.LogError("[Awakening] The progress, the Spirit Cage, the Symbol Stones or the Ancient Gate is "
                    + "missing. Click Screens > Island > Add Gameplay, then Add Awakening.", this);
                enabled = false;
                return;
            }

            CopyMaterials();
            Collect();

            RenderSettings.fog = true;
            // The Island scene is saved with this mode, so its shaders are in the Web build. Other modes are not.
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.ambientMode = AmbientMode.Flat;

            state = progress.State;
            state.AwakeningLevelChanged += OnLevelChanged;
            clock.JumpTo(state.AwakeningLevel);
            look = fromLook = AwakeningLook.ForLevel(clock.Level);
            Show();
        }

        private void OnDestroy()
        {
            if (state != null) state.AwakeningLevelChanged -= OnLevelChanged;
            foreach (Sleeper sleeper in sleepers)
                if (sleeper.Renderer != null) SetAwake(sleeper, true);
            foreach (Ground ground in grounds)
            {
                if (ground.Renderer != null) ground.Renderer.sharedMaterial = ground.Awake;
                Destroy(ground.Blend);
            }
            foreach (Material copy in copies.Values) Destroy(copy);
            // Not the light and the fog: when the scene closes, RenderSettings already belong to the next scene.
        }

        private void Update()
        {
            if (!clock.IsMoving) return;
            clock.Tick(Time.deltaTime); // Game time, like the timer of the ending.
            Show();
        }

        private void OnLevelChanged(int level)
        {
            fromLook = look;
            clock.ChangeTo(level);
            if (!clock.IsMoving) Show(); // A reset.
        }

        private void Show()
        {
            foreach (Sleeper sleeper in sleepers)
            {
                bool awake = clock.IsAwake(sleeper.WakeLevel, sleeper.FromCage, sleeper.FromStones, sleeper.FromGate);
                if (awake != sleeper.IsAwake && sleeper.Renderer != null) SetAwake(sleeper, awake);
            }
            ShowGrounds();

            look = AwakeningLook.Mix(fromLook, AwakeningLook.ForLevel(clock.Level), clock.Progress);
            RenderSettings.fogColor = ToColor(look.Fog);
            RenderSettings.fogDensity = look.FogDensity;
            RenderSettings.ambientLight = ToColor(look.Shade);
            if (view != null) view.backgroundColor = ToColor(look.Sky);
            if (sun == null) return;
            sun.color = ToColor(look.Sun);
            sun.intensity = look.SunStrength;
        }

        private static void SetAwake(Sleeper sleeper, bool awake)
        {
            sleeper.IsAwake = awake;
            if (sleeper.Awake == null) sleeper.Renderer.enabled = awake;
            else sleeper.Renderer.sharedMaterials = awake ? sleeper.Awake : sleeper.Asleep;
        }

        private void ShowGrounds()
        {
            bool allAwake = clock.Level == AwakeningRules.LastLevel && !clock.IsMoving;
            foreach (Ground ground in grounds)
            {
                if (ground.Renderer == null) continue;
                ground.Renderer.sharedMaterial = allAwake ? ground.Awake : ground.Blend;
                if (allAwake) continue;
                ground.Blend.SetVector(Rings[0], Circle(spiritCage, clock.RingMetres(1)));
                ground.Blend.SetVector(Rings[1], Circle(symbolStones, clock.RingMetres(2)));
                ground.Blend.SetVector(Rings[2], Circle(ancientGate, clock.RingMetres(3)));
            }
        }

        // One copy for each asleep material, and one warning for everything that is missing.
        private void CopyMaterials()
        {
            foreach (Material material in asleepMaterials)
            {
                string awakeName = material == null ? "" : AwakeningMaterials.AwakeName(material.name);
                if (awakeName.Length == 0 || copies.ContainsKey(awakeName)) continue;
                var copy = new Material(material) { name = material.name + " (Awakening)" };
                if (AwakeningMaterials.TryGetBrightness(awakeName, out float brightness))
                    copy.SetColor(BaseColor, new Color(brightness, brightness, brightness).gamma);
                copies[awakeName] = copy;
            }

            var missing = new List<string>();
            foreach (string awakeName in AwakeningMaterials.Names)
                if (!copies.ContainsKey(awakeName)) missing.Add(awakeName + AwakeningMaterials.AsleepEnd);
            if (groundShader == null || !groundShader.isSupported) missing.Add("the shader AwakeningGround");
            if (sun == null) missing.Add("the sunlight");
            if (view == null) missing.Add("the camera");
            if (missing.Count > 0)
                Debug.LogWarning("[Awakening] Missing: " + string.Join(", ", missing)
                    + ". These parts do not fall asleep. Click Screens > Island > Add Awakening.", this);
        }

        private void Collect()
        {
            foreach (GameObject root in gameObject.scene.GetRootGameObjects())
            foreach (Renderer part in root.GetComponentsInChildren<Renderer>(true))
            {
                if (IsAlwaysAwake(part.transform)) continue;
                if (IsGround(part.transform)) AddGround(part);
                else AddSleeper(part);
            }
        }

        private void AddSleeper(Renderer part)
        {
            Material[] awake = part.sharedMaterials;
            Material[] asleep = null;
            bool isFlower = false;
            for (int i = 0; i < awake.Length; i++)
            {
                if (awake[i] == null) continue;
                if (awake[i].name == AwakeningMaterials.Flowers) isFlower = true;
                if (!copies.TryGetValue(awake[i].name, out Material copy)) continue;
                if (asleep == null) asleep = (Material[])awake.Clone();
                asleep[i] = copy;
            }
            if (asleep == null && !isFlower) return;

            // The place of the whole model, so a trunk and its leaves wake up together.
            Vector3 place = ModelOf(part.transform).position;
            sleepers.Add(new Sleeper
            {
                Renderer = part,
                Awake = isFlower ? null : awake,
                Asleep = isFlower ? null : asleep,
                WakeLevel = AwakeningRules.WakeLevel(place.x, place.z, spiritCage.position.x, spiritCage.position.z),
                FromCage = DistanceTo(spiritCage, place),
                FromStones = DistanceTo(symbolStones, place),
                FromGate = DistanceTo(ancientGate, place)
            });
        }

        private void AddGround(Renderer part)
        {
            Material awake = part.sharedMaterial;
            if (awake == null || groundShader == null || !groundShader.isSupported
                || !copies.TryGetValue(awake.name, out Material asleep)) return;

            var blend = new Material(groundShader) { name = awake.name + " (Awakening)" };
            CopyTexture(awake, blend, BaseMap);
            CopyTexture(asleep, blend, AsleepMap);
            blend.SetColor(BaseColor, awake.GetColor(BaseColor));
            blend.SetColor(AsleepColor, asleep.GetColor(BaseColor));
            blend.SetFloat(Smoothness, awake.GetFloat(Smoothness));
            blend.SetFloat(Soft, AwakeningRules.SoftMetres);
            blend.SetVector(Cage, Circle(spiritCage, AwakeningRules.CageMetres));
            blend.SetVector(Middle,
                new Vector4(AwakeningRules.MiddleX, AwakeningRules.MiddleZ, AwakeningRules.MiddleMetres));
            grounds.Add(new Ground { Renderer = part, Awake = awake, Blend = blend });
        }

        private static void CopyTexture(Material from, Material to, int name)
        {
            to.SetTexture(name, from.GetTexture(BaseMap));
            to.SetTextureScale(name, from.GetTextureScale(BaseMap));
            to.SetTextureOffset(name, from.GetTextureOffset(BaseMap));
        }

        private static bool IsAlwaysAwake(Transform part)
        {
            if (part.GetComponentInParent<IslandPlayerController>(true) != null
                || part.GetComponentInParent<GuardianController>(true) != null) return true;
            for (; part != null; part = part.parent)
                if (AwakeningMaterials.IsAlwaysAwake(part.name)) return true;
            return false;
        }

        private static bool IsGround(Transform part) =>
            part.name == AwakeningMaterials.GroundName
            || (part.name == AwakeningMaterials.PathName && part.parent != null
                && part.parent.name == AwakeningMaterials.DecorationName);

        // "Decoration" has a folder for each kind, and the models are inside. All other models have no parent.
        private static Transform ModelOf(Transform part)
        {
            Transform model = part, folder = null, above = null;
            while (model.parent != null)
            {
                above = folder;
                folder = model;
                model = model.parent;
            }
            if (model.name != AwakeningMaterials.DecorationName) return model;
            return above != null ? above : part;
        }

        private static float DistanceTo(Transform from, Vector3 place) =>
            AwakeningRules.Distance(from.position.x, from.position.z, place.x, place.z);

        private static Vector4 Circle(Transform middle, float metres) =>
            new Vector4(middle.position.x, middle.position.z, metres);

        private static Color ToColor(LookColor color) => new Color(color.Red, color.Green, color.Blue);
    }
}
