using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

namespace LostExplorer.Island
{
    public class IslandPlayerController : MonoBehaviour
    {
        public Transform model;
        public Camera followCamera;
        public float walkSpeed = 4f;
        public float runSpeed = 7f;

        private float actionTimer;
        private int actionKind; // 1 kick, 2 dodge, 3 hit
        private Vector3 modelBasePos;
        private Text statusText;

        private void Start()
        {
            if (model != null) modelBasePos = model.localPosition;
            BuildHud();
            Debug.Log("[Island] Ready. WASD move, Shift run, J/click kick, Space dodge, H hit test.");
        }

        private void Update()
        {
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            Vector3 input = Vector3.zero;
            bool running = false;
            if (kb != null)
            {
                if (kb.wKey.isPressed) input += Vector3.forward;
                if (kb.sKey.isPressed) input += Vector3.back;
                if (kb.aKey.isPressed) input += Vector3.left;
                if (kb.dKey.isPressed) input += Vector3.right;
                running = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;
                if (kb.jKey.wasPressedThisFrame) StartAction(1, "Kick (procedural - Mixamo clip pending)");
                if (kb.spaceKey.wasPressedThisFrame) StartAction(2, "Dodge (procedural - Mixamo clip pending)");
                if (kb.hKey.wasPressedThisFrame) StartAction(3, "Hit reaction (procedural - Mixamo clip pending)");
            }
            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
                StartAction(1, "Kick (procedural - Mixamo clip pending)");

            float speed = running ? runSpeed : walkSpeed;
            if (input.sqrMagnitude > 0.001f)
            {
                input.Normalize();
                transform.position += input * speed * Time.deltaTime;
                transform.position = new Vector3(
                    Mathf.Clamp(transform.position.x, -22f, 22f), 0f,
                    Mathf.Clamp(transform.position.z, -18f, 24f));
                Quaternion target = Quaternion.LookRotation(input);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, Time.deltaTime * 10f);
                if (statusText != null && actionTimer <= 0f)
                    statusText.text = running ? "Running (procedural bob)" : "Walking (procedural bob)";
            }
            else if (statusText != null && actionTimer <= 0f)
                statusText.text = "Idle (procedural breathing)";

            AnimateModel(input.sqrMagnitude > 0.001f, running);
            UpdateCamera();
        }

        private void StartAction(int kind, string label)
        {
            actionKind = kind;
            actionTimer = kind == 2 ? 0.45f : 0.55f;
            if (statusText != null) statusText.text = label;
            Debug.Log("[Island] " + label);
        }

        private void AnimateModel(bool moving, bool running)
        {
            if (model == null) return;
            float t = Time.time;
            Vector3 pos = modelBasePos;
            Quaternion rot = Quaternion.identity;

            if (actionTimer > 0f)
            {
                actionTimer -= Time.deltaTime;
                float p = 1f - Mathf.Clamp01(actionTimer / 0.55f);
                float s = Mathf.Sin(p * Mathf.PI);
                if (actionKind == 1) { pos += Vector3.forward * 0.45f * s; rot = Quaternion.Euler(-18f * s, 0f, 0f); }
                else if (actionKind == 2) { pos += Vector3.right * 1.1f * s; rot = Quaternion.Euler(0f, 0f, -35f * s); }
                else if (actionKind == 3) { pos += Vector3.back * 0.35f * s; rot = Quaternion.Euler(14f * s, 0f, 8f * s); }
            }
            else if (moving)
            {
                float freq = running ? 11f : 7.5f;
                pos.y += Mathf.Abs(Mathf.Sin(t * freq)) * (running ? 0.16f : 0.09f);
                rot = Quaternion.Euler(running ? 10f : 5f, 0f, Mathf.Sin(t * freq) * 4f);
            }
            else
            {
                pos.y += Mathf.Sin(t * 2f) * 0.025f;
            }
            model.localPosition = pos;
            model.localRotation = rot;
        }

        private void UpdateCamera()
        {
            if (followCamera == null) followCamera = Camera.main;
            if (followCamera == null) return;
            Vector3 desired = transform.position + new Vector3(0f, 6.5f, -9.5f);
            followCamera.transform.position = Vector3.Lerp(
                followCamera.transform.position, desired, Time.deltaTime * 4f);
            followCamera.transform.LookAt(transform.position + Vector3.up * 1.4f);
        }

        private void BuildHud()
        {
            var canvasGo = new GameObject("IslandHUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            var panel = new GameObject("ObjectivePanel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(canvasGo.transform, false);
            var prt = panel.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(0.02f, 0.80f); prt.anchorMax = new Vector2(0.48f, 0.97f);
            prt.offsetMin = Vector2.zero; prt.offsetMax = Vector2.zero;
            panel.GetComponent<Image>().color = new Color(0.04f, 0.05f, 0.08f, 0.72f);

            statusText = MakeText(panel.transform, "Objective: Free the spirit bird\nWASD move  •  Shift run  •  J / Click kick  •  Space dodge",
                new Vector2(0f, 0.35f), Vector2.one, 30);
            MakeText(panel.transform, "Animations: procedural placeholder until Mixamo clips are added",
                Vector2.zero, new Vector2(1f, 0.35f), 22);
        }

        private Text MakeText(Transform parent, string text, Vector2 min, Vector2 max, int size)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = min; rt.anchorMax = max;
            rt.offsetMin = new Vector2(18f, 6f); rt.offsetMax = new Vector2(-18f, -6f);
            var t = go.GetComponent<Text>();
            t.text = text;
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = size; t.fontStyle = FontStyle.Bold;
            t.color = new Color(1f, 0.93f, 0.78f);
            t.alignment = TextAnchor.MiddleLeft;
            var sh = go.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.8f);
            sh.effectDistance = new Vector2(2f, -2f);
            return t;
        }
    }
}
