using System.Collections.Generic;
using System.IO;
using LostExplorer.Island;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LostExplorer
{
    /// <summary>Menu: Tools > Lost Explorer > Set Up Explorer Animations. Running it again is safe.</summary>
    public static class ExplorerAnimationSetup
    {
        private static readonly string[] ClipNames = { "Idle", "Walk", "Run", "Kick", "Dodge", "Hit" };

        [MenuItem("Tools/Lost Explorer/Set Up Explorer Animations")]
        public static void Run()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[Explorer] Stop Play mode first.");
                return;
            }

            string modelPath = FindModel();
            if (modelPath == null)
            {
                Debug.LogError("[Explorer] RealExplorer_Rigged.fbx was not found.");
                return;
            }

            if (!ImportClips(modelPath)) return;
            Dictionary<string, AnimationClip> clips = LoadClips(modelPath);
            foreach (string name in ClipNames)
            {
                if (clips.ContainsKey(name)) continue;
                Debug.LogError("[Explorer] The clip " + name + " is missing. Did you replace the old FBX with the new one?");
                return;
            }

            AnimatorController controller = MakeController(clips);
            AssetDatabase.SaveAssets();
            Debug.Log("[Explorer] 6 animations are ready.");
            ConnectPlayer(modelPath, controller);
        }

        private static string FindModel()
        {
            string islandPath = "Assets/Screens/Island/Models/RealExplorer_Rigged.fbx";
            if (File.Exists(islandPath)) return islandPath;
            foreach (string guid in AssetDatabase.FindAssets("RealExplorer_Rigged t:Model"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (Path.GetFileNameWithoutExtension(path) == "RealExplorer_Rigged") return path;
            }
            return null;
        }

        private static bool ImportClips(string modelPath)
        {
            var importer = (ModelImporter)AssetImporter.GetAtPath(modelPath);
            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.importAnimation = true;

            ModelImporterClipAnimation[] clips = importer.defaultClipAnimations;
            if (clips.Length == 0)
            {
                Debug.LogError("[Explorer] This FBX has no animations. Replace the old FBX with the new one.");
                return false;
            }
            foreach (ModelImporterClipAnimation clip in clips)
            {
                clip.name = ShortName(clip.name);
                clip.loopTime = clip.name == "Idle" || clip.name == "Walk" || clip.name == "Run";
                // Keep the body movement in the pose. The player object moves by code.
                clip.lockRootRotation = true;
                clip.keepOriginalOrientation = true;
                clip.lockRootHeightY = true;
                clip.keepOriginalPositionY = true;
                clip.lockRootPositionXZ = true;
                clip.keepOriginalPositionXZ = true;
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
            string script = AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets("ExplorerAnimationSetup t:MonoScript")[0]);
            string folder = Path.GetDirectoryName(Path.GetDirectoryName(script)).Replace('\\', '/');
            string path = folder + "/Explorer.controller";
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
            tree.AddChild(clips["Walk"], ExplorerAnimator.WalkClipSpeed);
            tree.AddChild(clips["Run"], ExplorerAnimator.RunClipSpeed);
            move.speedParameterActive = true;
            move.speedParameter = "Rate";

            AnimatorStateMachine machine = controller.layers[0].stateMachine;
            machine.defaultState = move;
            foreach (string action in new[] { "Kick", "Dodge", "Hit" })
            {
                controller.AddParameter(action, AnimatorControllerParameterType.Trigger);
                AnimatorState state = machine.AddState(action);
                state.motion = clips[action];

                AnimatorStateTransition start = machine.AddAnyStateTransition(state);
                start.AddCondition(AnimatorConditionMode.If, 0f, action);
                start.hasExitTime = false;
                start.hasFixedDuration = true;
                start.duration = 0.08f;
                start.canTransitionToSelf = false;

                AnimatorStateTransition end = state.AddTransition(move);
                end.hasExitTime = true;
                end.exitTime = 0.85f;
                end.hasFixedDuration = true;
                end.duration = 0.12f;
            }
            return controller;
        }

        private static void ConnectPlayer(string modelPath, AnimatorController controller)
        {
            var player = Object.FindAnyObjectByType<IslandPlayerController>();
            if (player == null || player.model == null)
            {
                Debug.LogWarning("[Explorer] No player in this scene. Open the Island scene and run this menu again.");
                return;
            }

            Avatar avatar = null;
            foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(modelPath))
                if (asset is Avatar found) avatar = found;
            if (avatar == null || !avatar.isValid || !avatar.isHuman)
            {
                Debug.LogError("[Explorer] The Humanoid avatar is not valid. Click the FBX, open Rig, and send a screenshot.");
                return;
            }

            GameObject model = player.model.gameObject;
            Animator animator = model.GetComponent<Animator>();
            if (animator == null) animator = model.AddComponent<Animator>();
            animator.avatar = avatar;
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;

            ExplorerAnimator explorer = player.GetComponent<ExplorerAnimator>();
            if (explorer == null) explorer = player.gameObject.AddComponent<ExplorerAnimator>();
            explorer.Setup(animator, player.model);
            player.walkSpeed = 2f;
            player.runSpeed = 4.5f;
            EditorUtility.SetDirty(player);

            EditorUtility.SetDirty(animator);
            EditorUtility.SetDirty(explorer);
            EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
            Debug.Log("[Explorer] The player is connected. Save the scene, then press Play.");
        }
    }
}
