using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LostExplorer
{
    /// <summary>Menu: Tools > Lost Explorer > Set Up Guardian Animations. Running it again is safe.</summary>
    public static class GuardianAnimationSetup
    {
        private static readonly string[] ClipNames = { "Idle", "Walk", "Attack", "AttackLeft", "AttackRight", "AttackUp", "Block", "Die" };

        [MenuItem("Tools/Lost Explorer/Set Up Guardian Animations")]
        public static void Run()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[Guardian] Stop Play mode first.");
                return;
            }

            string modelPath = FindModel();
            if (modelPath == null)
            {
                Debug.LogError("[Guardian] RealGuardian_Rigged.fbx was not found.");
                return;
            }

            if (!ImportClips(modelPath)) return;
            Dictionary<string, AnimationClip> clips = LoadClips(modelPath);
            foreach (string name in ClipNames)
            {
                if (clips.ContainsKey(name)) continue;
                Debug.LogError("[Guardian] The clip " + name + " is missing. Did you replace the old FBX with the new one?");
                return;
            }

            AnimatorController controller = MakeController(clips);
            AssetDatabase.SaveAssets();
            Debug.Log("[Guardian] 8 animations are ready.");
            ConnectGuardian(modelPath, controller);
        }

        private static string FindModel()
        {
            foreach (string guid in AssetDatabase.FindAssets("RealGuardian_Rigged t:Model"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (Path.GetFileNameWithoutExtension(path) == "RealGuardian_Rigged") return path;
            }
            return null;
        }

        private static bool ImportClips(string modelPath)
        {
            var importer = (ModelImporter)AssetImporter.GetAtPath(modelPath);
            importer.animationType = ModelImporterAnimationType.Generic; // The clips are made for this model only.
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.importAnimation = true;

            ModelImporterClipAnimation[] clips = importer.defaultClipAnimations;
            if (clips.Length == 0)
            {
                Debug.LogError("[Guardian] This FBX has no animations. Replace the old FBX with the new one.");
                return false;
            }
            foreach (ModelImporterClipAnimation clip in clips)
            {
                clip.name = ShortName(clip.name);
                clip.loopTime = clip.name == "Idle" || clip.name == "Walk";
            }
            importer.clipAnimations = clips;
            importer.SaveAndReimport();
            return true;
        }

        private static string ShortName(string name)
        {
            int bar = name.LastIndexOf('|');
            return bar >= 0 ? name.Substring(bar + 1) : name;
        }

        private static Dictionary<string, AnimationClip> LoadClips(string modelPath)
        {
            var clips = new Dictionary<string, AnimationClip>();
            foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(modelPath))
            {
                var clip = asset as AnimationClip;
                if (clip != null && !clip.name.StartsWith("__preview__")) clips[clip.name] = clip;
            }
            return clips;
        }

        private static AnimatorController MakeController(Dictionary<string, AnimationClip> clips)
        {
            string script = AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets("GuardianAnimationSetup t:MonoScript")[0]);
            string folder = Path.GetDirectoryName(Path.GetDirectoryName(script)).Replace('\\', '/');
            string path = folder + "/Guardian.controller";
            AssetDatabase.DeleteAsset(path);

            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter(new AnimatorControllerParameter
            {
                name = "Rate", type = AnimatorControllerParameterType.Float, defaultFloat = 1f
            });

            AnimatorState move = controller.CreateBlendTreeInController("Move", out BlendTree tree);
            tree.blendType = BlendTreeType.Simple1D;
            tree.blendParameter = "Speed";
            tree.useAutomaticThresholds = false;
            tree.AddChild(clips["Idle"], 0f);
            tree.AddChild(clips["Walk"], GuardianAnimator.WalkClipSpeed);
            move.speedParameterActive = true;
            move.speedParameter = "Rate";

            AnimatorStateMachine machine = controller.layers[0].stateMachine;
            machine.defaultState = move;
            foreach (string trigger in new[] { "Attack", "Block", "Die" })
                controller.AddParameter(trigger, AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Style", AnimatorControllerParameterType.Int);

            var actions = new List<string>(GuardianAnimator.AttackClips) { "Block", "Die" };
            foreach (string action in actions)
            {
                int style = System.Array.IndexOf(GuardianAnimator.AttackClips, action);
                AnimatorState state = machine.AddState(action);
                state.motion = clips[action];

                AnimatorStateTransition start = machine.AddAnyStateTransition(state);
                start.AddCondition(AnimatorConditionMode.If, 0f, style >= 0 ? "Attack" : action);
                if (style >= 0) start.AddCondition(AnimatorConditionMode.Equals, style, "Style");
                start.hasExitTime = false;
                start.hasFixedDuration = true;
                start.duration = 0.08f;
                start.canTransitionToSelf = false;
                if (action == "Die") continue; // It stays on the ground.

                AnimatorStateTransition end = state.AddTransition(move);
                end.hasExitTime = true;
                end.exitTime = 0.85f;
                end.hasFixedDuration = true;
                end.duration = 0.12f;
            }
            return controller;
        }

        private static void ConnectGuardian(string modelPath, AnimatorController controller)
        {
            var guardian = Object.FindAnyObjectByType<GuardianController>();
            if (guardian == null)
            {
                Debug.LogWarning("[Guardian] No guardian in this scene yet. Add the guardian, then run this menu again.");
                return;
            }

            Animator animator = guardian.GetComponentInChildren<Animator>(true);
            if (animator == null)
            {
                Transform model = FindModelRoot(guardian.transform);
                if (model == null)
                {
                    Debug.LogError("[Guardian] The guardian has no RealGuardian_Rigged model inside it.");
                    return;
                }
                animator = model.gameObject.AddComponent<Animator>();
            }

            foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(modelPath))
                if (asset is Avatar avatar) animator.avatar = avatar;
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;

            GuardianAnimator driver = guardian.GetComponent<GuardianAnimator>();
            if (driver == null) driver = guardian.gameObject.AddComponent<GuardianAnimator>();
            driver.Setup(animator);

            EditorUtility.SetDirty(animator);
            EditorUtility.SetDirty(driver);
            EditorSceneManager.MarkSceneDirty(guardian.gameObject.scene);
            Debug.Log("[Guardian] The guardian is connected. Save the scene, then press Play.");
        }

        // The model root is the object that holds the skeleton and the mesh.
        private static Transform FindModelRoot(Transform guardian)
        {
            foreach (Transform part in guardian.GetComponentsInChildren<Transform>(true))
                if (part != guardian && part.name.StartsWith("RealGuardian_Rigged")) return part;
            return null;
        }
    }
}
