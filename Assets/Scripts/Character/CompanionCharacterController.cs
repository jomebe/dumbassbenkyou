using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DumbassBenkyou
{
    public enum CompanionEmotion { Neutral, Happy, Sleepy, Encouraging, Surprised }
    public enum CompanionState { Idle, FocusReading, BreakNapping, Stretching, Excited }

    public sealed class CompanionCharacterController : MonoBehaviour
    {
        public CompanionEmotion Emotion { get; private set; }
        public CompanionState CurrentState { get; private set; } = CompanionState.Idle;
        private CompanionState baseState = CompanionState.Idle;
        private float temporaryStateEndTime = -1f;

        private Transform head;
        private Transform leftEye;
        private Transform rightEye;
        private Transform spine;
        private Transform leftArm;
        private Transform rightArm;
        private Transform tail;
        private Renderer bodyRenderer;
        private readonly List<(SkinnedMeshRenderer renderer, int index)> blinkShapes = new List<(SkinnedMeshRenderer, int)>();
        private bool importedModel;
        private Transform importedRoot;
        private Vector3 importedBasePosition;
        private Quaternion importedBaseRotation;
        private Quaternion spineBaseRotation;
        private Quaternion leftArmBaseRotation;
        private Quaternion rightArmBaseRotation;
        private Quaternion tailBaseRotation;
        private Vector3 baseScale;
        private Quaternion headBaseRotation;
        private float nextBlink;
        private float nextLook;
        private Coroutine emotionRoutine;

        private int currentIdleMotion = -1;
        private float idleMotionStartTime = 0f;
        private float idleMotionDuration = 4f;
        private float nextIdleMotionTime = 0f;
        private GameObject scalpFiller;
        private float lookAroundPitch = 0f;
        private float lookAroundYaw = 0f;
        private float targetLookAroundPitch = 0f;
        private float targetLookAroundYaw = 0f;
        private Quaternion targetEmotionRotation = Quaternion.identity;

        private void Start()
        {
            if (TimerManager.Instance != null)
            {
                TimerManager.Instance.Changed += UpdateBaseState;
                TimerManager.Instance.Completed += OnTimerCompleted;
            }
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.LineSpoken += OnLineSpoken;
            }
            UpdateBaseState();
        }

        private void OnDestroy()
        {
            if (TimerManager.Instance != null)
            {
                TimerManager.Instance.Changed -= UpdateBaseState;
                TimerManager.Instance.Completed -= OnTimerCompleted;
            }
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.LineSpoken -= OnLineSpoken;
            }
        }

        private void UpdateBaseState()
        {
            if (TimerManager.Instance == null) return;
            var timer = TimerManager.Instance;
            if (timer.IsActive && timer.IsRunning)
            {
                baseState = timer.Mode == TimerMode.Focus ? CompanionState.FocusReading : CompanionState.BreakNapping;
            }
            else
            {
                baseState = CompanionState.Idle;
            }
        }

        private void OnTimerCompleted()
        {
            PlayTemporaryState(CompanionState.Excited, 6.5f);
        }

        private void OnLineSpoken(string line)
        {
            if (line.Contains("!") || line.Contains("완료"))
            {
                PlayTemporaryState(CompanionState.Excited, 3.5f);
            }
        }

        public void PlayTemporaryState(CompanionState tempState, float duration)
        {
            CurrentState = tempState;
            temporaryStateEndTime = Time.time + duration;
        }

        private void UpdateCurrentState()
        {
            if (Time.time < temporaryStateEndTime)
            {
                // Keeping temporary state
            }
            else
            {
                CurrentState = baseState;
            }
        }

        public void Construct(Material skin, Material sweater, Material hair, Material dark)
        {
            gameObject.name = "Momo - Original Procedural Companion";
            baseScale = transform.localScale;
            bodyRenderer = Part(PrimitiveType.Capsule, "Sweater", new Vector3(0f, 1.18f, 0f), new Vector3(0.75f, 0.78f, 0.62f), sweater).GetComponent<Renderer>();
            Part(PrimitiveType.Sphere, "Head", new Vector3(0f, 2.18f, 0f), new Vector3(0.78f, 0.84f, 0.75f), skin);
            head = transform.Find("Head");
            headBaseRotation = head.localRotation;
            Part(PrimitiveType.Sphere, "Hair cap", new Vector3(0f, 2.48f, 0.04f), new Vector3(0.82f, 0.42f, 0.78f), hair);
            Part(PrimitiveType.Sphere, "Hair side L", new Vector3(-0.37f, 2.25f, 0.04f), new Vector3(0.22f, 0.65f, 0.45f), hair);
            Part(PrimitiveType.Sphere, "Hair side R", new Vector3(0.37f, 2.25f, 0.04f), new Vector3(0.22f, 0.65f, 0.45f), hair);
            leftEye = Part(PrimitiveType.Sphere, "Eye L", new Vector3(-0.17f, 2.22f, -0.36f), new Vector3(0.07f, 0.10f, 0.04f), dark);
            rightEye = Part(PrimitiveType.Sphere, "Eye R", new Vector3(0.17f, 2.22f, -0.36f), new Vector3(0.07f, 0.10f, 0.04f), dark);
            Part(PrimitiveType.Cube, "Smile", new Vector3(0f, 2.03f, -0.38f), new Vector3(0.18f, 0.025f, 0.025f), dark).localRotation = Quaternion.Euler(0f, 0f, -4f);
            Part(PrimitiveType.Capsule, "Arm L", new Vector3(-0.48f, 1.30f, -0.02f), new Vector3(0.20f, 0.58f, 0.20f), sweater).localRotation = Quaternion.Euler(0f, 0f, -14f);
            Part(PrimitiveType.Capsule, "Arm R", new Vector3(0.48f, 1.30f, -0.02f), new Vector3(0.20f, 0.58f, 0.20f), sweater).localRotation = Quaternion.Euler(0f, 0f, 14f);
            Part(PrimitiveType.Capsule, "Leg L", new Vector3(-0.22f, 0.45f, 0f), new Vector3(0.26f, 0.52f, 0.26f), dark);
            Part(PrimitiveType.Capsule, "Leg R", new Vector3(0.22f, 0.45f, 0f), new Vector3(0.26f, 0.52f, 0.26f), dark);
            var collider = gameObject.AddComponent<CapsuleCollider>();
            collider.center = new Vector3(0f, 1.35f, 0f); collider.height = 2.7f; collider.radius = 0.55f;
            nextBlink = Time.time + Random.Range(2f, 5f);
            nextLook = Time.time + Random.Range(4f, 8f);
        }

        public void AttachImportedModel(GameObject prefab)
        {
            gameObject.name = "Shibahu Companion";
            importedModel = true;
            baseScale = transform.localScale;
            var model = Instantiate(prefab, transform);
            model.name = "Shibahu Model";
            importedRoot = model.transform;
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            model.transform.localScale = Vector3.one;

            var renderers = model.GetComponentsInChildren<Renderer>(true);
            ApplyImportedMaterials(renderers);
            if (renderers.Length > 0)
            {
                var bounds = renderers[0].bounds;
                for (var i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
                var scale = bounds.size.y > 0.01f ? 2.65f / bounds.size.y : 1f;
                model.transform.localScale = Vector3.one * scale;
                bounds = renderers[0].bounds;
                for (var i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
                model.transform.position += Vector3.up * (transform.position.y - bounds.min.y);
                bodyRenderer = renderers[0];
            }

            ApplySeatedPose(model.transform);

            foreach (var candidate in model.GetComponentsInChildren<Transform>(true))
            {
                if (head == null && candidate.name.ToLowerInvariant().Contains("head")) head = candidate;
            }
            if (head == null) head = model.transform;
            headBaseRotation = head.localRotation;
            importedBasePosition = importedRoot.localPosition;
            importedBaseRotation = importedRoot.localRotation;
            spineBaseRotation = spine != null ? spine.localRotation : Quaternion.identity;
            leftArmBaseRotation = leftArm != null ? leftArm.localRotation : Quaternion.identity;
            rightArmBaseRotation = rightArm != null ? rightArm.localRotation : Quaternion.identity;
            tailBaseRotation = tail != null ? tail.localRotation : Quaternion.identity;

            foreach (var skinned in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (skinned.sharedMesh == null) continue;
                for (var i = 0; i < skinned.sharedMesh.blendShapeCount; i++)
                {
                    var shape = skinned.sharedMesh.GetBlendShapeName(i).ToLowerInvariant();
                    if (shape.Contains("blink") || shape.Contains("eye_close") || shape.Contains("mabataki")) blinkShapes.Add((skinned, i));
                }
            }

            var collider = gameObject.AddComponent<CapsuleCollider>();
            collider.center = new Vector3(0f, 1.3f, 0f); collider.height = 2.6f; collider.radius = 0.55f;
            nextBlink = Time.time + Random.Range(2f, 5f);
            nextLook = Time.time + Random.Range(4f, 8f);

            ApplyOutfitsAndHair();
        }

        public void ApplyOutfitsAndHair()
        {
            if (!importedModel || importedRoot == null) return;
            var customization = SaveManager.Instance.Data.customization;
            var outfit = customization.companionOutfit;
            if (string.IsNullOrEmpty(outfit)) outfit = "Casual";
            var hair = customization.companionHair;
            if (string.IsNullOrEmpty(hair)) hair = "Hair B";

            if (scalpFiller == null && head != null)
            {
                scalpFiller = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                scalpFiller.name = "Hair Scalp Filler";
                scalpFiller.transform.SetParent(head, false);
                var col = scalpFiller.GetComponent<Collider>();
                if (col != null) Destroy(col);
                
                var r = scalpFiller.GetComponent<Renderer>();
                r.material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard") ?? Shader.Find("Diffuse"));
                if (r.material.HasProperty("_Glossiness")) r.material.SetFloat("_Glossiness", 0.05f);
                if (r.material.HasProperty("_Smoothness")) r.material.SetFloat("_Smoothness", 0.05f);
            }

            if (scalpFiller != null)
            {
                var r = scalpFiller.GetComponent<Renderer>();
                if (hair == "None")
                {
                    scalpFiller.SetActive(false);
                }
                else
                {
                    scalpFiller.SetActive(true);
                    SetMaterialTexture(r.material, null);
                    // Use average hair texture colors to seamlessly fill the scalp gap without red/orange UV mapping glitches
                    Color hairColor = hair == "Hair A" ? new Color(0.223f, 0.760f, 0.563f) : new Color(0.311f, 0.596f, 0.679f);
                    SetMaterialColor(r.material, hairColor);
                }
            }

            foreach (var smr in importedRoot.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var name = smr.name.ToLowerInvariant();
                bool active = true;

                // Handle Hair
                if (name.Contains("haira"))
                {
                    active = hair == "Hair A";
                }
                else if (name.Contains("hairb"))
                {
                    active = hair == "Hair B";
                }

                // Handle Outfits
                if (name.Contains("jacket") || name.Contains("shoes"))
                {
                    active = active && (outfit == "Full");
                }
                else if (name.Contains("dogtag") || name.Contains("shirts") || name.Contains("pants") || name.Contains("socks"))
                {
                    active = active && (outfit == "Casual" || outfit == "Full");
                }

                smr.gameObject.SetActive(active);
            }
        }

        private void ApplySeatedPose(Transform model)
        {
            var hips = FindBone(model, "Shibahu_Hips");
            var leftUpLeg = FindBone(model, "Shibahu_LeftUpLeg");
            var rightUpLeg = FindBone(model, "Shibahu_RightUpLeg");
            var leftLeg = FindBone(model, "Shibahu_LeftLeg");
            var rightLeg = FindBone(model, "Shibahu_RightLeg");
            spine = FindBone(model, "Shibahu_Spine1");
            leftArm = FindBone(model, "Shibahu_LeftArm");
            rightArm = FindBone(model, "Shibahu_RightArm");
            var leftForeArm = FindBone(model, "Shibahu_LeftForeArm");
            var rightForeArm = FindBone(model, "Shibahu_RightForeArm");
            tail = FindBone(model, "Shibahu_Tail1");

            RotateBone(hips, -5f, 0f, 0f);
            RotateBone(leftUpLeg, -68f, -4f, 2f);
            RotateBone(rightUpLeg, -68f, 4f, -2f);
            RotateBone(leftLeg, 76f, 0f, 0f);
            RotateBone(rightLeg, 76f, 0f, 0f);
            RotateBone(spine, 7f, 0f, 0f);
            RotateBone(leftArm, 18f, -8f, -22f);
            RotateBone(rightArm, 18f, 8f, 22f);
            RotateBone(leftForeArm, -42f, 0f, 0f);
            RotateBone(rightForeArm, -42f, 0f, 0f);
            model.localPosition += Vector3.down * 0.28f;
        }

        private static Transform FindBone(Transform root, string exactName)
        {
            foreach (var candidate in root.GetComponentsInChildren<Transform>(true))
                if (candidate.name == exactName) return candidate;
            return null;
        }

        private static void RotateBone(Transform bone, float x, float y, float z)
        {
            if (bone != null) bone.localRotation *= Quaternion.Euler(x, y, z);
        }

        private static void ApplyImportedMaterials(Renderer[] renderers)
        {
            var textures = new Dictionary<string, Texture2D>
            {
                { "body", Resources.Load<Texture2D>("Models/Shibahu/Textures/Shibahu_body_dif") },
                { "cosa", Resources.Load<Texture2D>("Models/Shibahu/Textures/Shibahu_cosA_dif") },
                { "cosb", Resources.Load<Texture2D>("Models/Shibahu/Textures/Shibahu_cosB_dif") },
                { "face", Resources.Load<Texture2D>("Models/Shibahu/Textures/Shibahu_face_dif") },
                { "haira", Resources.Load<Texture2D>("Models/Shibahu/Textures/Shibahu_hairA_dif") },
                { "hairb", Resources.Load<Texture2D>("Models/Shibahu/Textures/Shibahu_hairB_dif") },
                { "base", Resources.Load<Texture2D>("Models/Shibahu/Textures/base_msk") },
                { "cheek", Resources.Load<Texture2D>("Models/Shibahu/Textures/Shibahu_cheek_msk") }
            };

            var standardShader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard") ?? Shader.Find("Legacy Shaders/Diffuse") ?? Shader.Find("Diffuse");
            var unlitTextureShader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Texture");
            var unlitTransparentShader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Transparent");

            foreach (var renderer in renderers)
            {
                var materials = renderer.materials;
                foreach (var material in materials)
                {
                    var name = material.name.ToLowerInvariant();
                    if (name.Contains("line"))
                    {
                        material.shader = standardShader;
                        var darkColor = new Color(0.04f, 0.025f, 0.03f, 1f);
                        SetMaterialColor(material, darkColor);
                        SetMaterialTexture(material, null);
                    }
                    else
                    {
                        foreach (var pair in textures)
                        {
                            if (!name.Contains(pair.Key) || pair.Value == null) continue;
                            
                            if (pair.Key == "face")
                            {
                                material.shader = unlitTextureShader;
                            }
                            else if (pair.Key == "cheek")
                            {
                                material.shader = unlitTransparentShader;
                            }
                            else
                            {
                                material.shader = standardShader;
                            }

                            SetMaterialTexture(material, pair.Value);
                            if (pair.Key == "body")
                            {
                                SetMaterialColor(material, new Color(0.93f, 0.72f, 0.58f));
                            }
                            else
                            {
                                SetMaterialColor(material, Color.white);
                            }
                            break;
                        }
                    }
                    if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0f);
                    if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", 0.15f);
                    if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.15f);
                }
                renderer.materials = materials;
            }
        }

        private static void SetMaterialTexture(Material mat, Texture2D tex)
        {
            mat.mainTexture = tex;
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
        }

        private static void SetMaterialColor(Material mat, Color col)
        {
            mat.color = col;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", col);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", col);
        }

        private Transform Part(PrimitiveType type, string partName, Vector3 localPosition, Vector3 localScale, Material material)
        {
            var part = GameObject.CreatePrimitive(type);
            part.name = partName;
            part.transform.SetParent(transform, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;
            part.GetComponent<Renderer>().sharedMaterial = material;
            var collider = part.GetComponent<Collider>();
            if (collider) Destroy(collider);
            return part.transform;
        }

        private void Update()
        {
            var breath = 1f + Mathf.Sin(Time.time * 1.55f) * 0.014f;
            transform.localScale = new Vector3(baseScale.x, baseScale.y * breath, baseScale.z);
            
            UpdateCurrentState();

            if (importedModel && importedRoot != null)
            {
                var time = Time.time;
                var idle = Mathf.Sin(time * 0.85f);
                var secondary = Mathf.Sin(time * 1.35f + 0.7f);

                // Base values
                float headPitch = 0f;
                float headYaw = 0f;
                float headRoll = 0f;
                float spinePitch = 7f + secondary * 3.2f;
                float spineYaw = idle * 2.0f;
                float spineRoll = idle * 2.2f;

                float leftArmPitch = secondary * 3.2f;
                float leftArmYaw = 0f;
                float leftArmRoll = idle * 2.4f;

                float rightArmPitch = -secondary * 3f;
                float rightArmYaw = 0f;
                float rightArmRoll = -idle * 2.4f;

                float tailYaw = idle * 12f;
                float tailRoll = secondary * 7f;

                float bodyBob = idle * 0.025f;

                // Motion modifiers to apply to bones for idle variations
                float motionHeadPitch = 0f;
                float motionHeadYaw = 0f;
                float motionHeadRoll = 0f;
                float motionSpinePitch = 0f;
                float motionSpineYaw = 0f;
                float motionSpineRoll = 0f;
                float motionLeftArmPitch = 0f;
                float motionLeftArmYaw = 0f;
                float motionLeftArmRoll = 0f;
                float motionRightArmPitch = 0f;
                float motionRightArmYaw = 0f;
                float motionRightArmRoll = 0f;
                float motionTailYaw = 0f;
                float motionTailRoll = 0f;
                float motionBodyBob = 0f;

                // Update Idle motion state
                if (CurrentState == CompanionState.Idle)
                {
                    if (time >= nextIdleMotionTime)
                      {
                        currentIdleMotion = Random.Range(0, 20);
                        idleMotionStartTime = time;
                        idleMotionDuration = Random.Range(3f, 5.5f);
                        nextIdleMotionTime = time + idleMotionDuration + Random.Range(3f, 7f);
                    }
                    if (time >= idleMotionStartTime + idleMotionDuration)
                    {
                        currentIdleMotion = -1;
                    }

                    if (currentIdleMotion >= 0)
                    {
                        float motionTime = time - idleMotionStartTime;
                        float t = Mathf.Clamp01(motionTime / idleMotionDuration);
                        float ease = Mathf.SmoothStep(0f, 1f, Mathf.PingPong(t * 2f, 1f));

                        switch (currentIdleMotion)
                        {
                            case 0: // Look Left
                                motionHeadYaw = -35f * ease;
                                motionTailYaw = Mathf.Sin(time * 3f) * 8f * ease;
                                break;
                            case 1: // Look Right
                                motionHeadYaw = 35f * ease;
                                motionTailYaw = Mathf.Sin(time * 3f) * 8f * ease;
                                break;
                            case 2: // Look Up
                                motionHeadPitch = -25f * ease;
                                motionSpinePitch = -4f * ease;
                                break;
                            case 3: // Tilt Head Left
                                motionHeadRoll = -22f * ease;
                                motionHeadYaw = -5f * ease;
                                break;
                            case 4: // Tilt Head Right
                                motionHeadRoll = 22f * ease;
                                motionHeadYaw = 5f * ease;
                                break;
                            case 5: // Scratch Head Left
                                motionLeftArmPitch = -75f * ease;
                                motionLeftArmRoll = (30f + Mathf.Sin(time * 15f) * 12f) * ease;
                                motionHeadRoll = -10f * ease;
                                break;
                            case 6: // Scratch Head Right
                                motionRightArmPitch = -75f * ease;
                                motionRightArmRoll = (-30f - Mathf.Sin(time * 15f) * 12f) * ease;
                                motionHeadRoll = 10f * ease;
                                break;
                            case 7: // Yawn and Stretch both arms
                                motionLeftArmPitch = -65f * ease;
                                motionLeftArmRoll = 25f * ease;
                                motionRightArmPitch = -65f * ease;
                                motionRightArmRoll = -25f * ease;
                                motionSpinePitch = -8f * ease;
                                motionHeadPitch = -15f * ease;
                                motionBodyBob = ease * 0.03f;
                                break;
                            case 8: // Happy tail wagging
                                motionTailYaw = Mathf.Sin(time * 12f) * 35f * ease;
                                motionTailRoll = Mathf.Cos(time * 12f) * 10f * ease;
                                motionBodyBob = Mathf.Sin(time * 6f) * 0.02f * ease;
                                break;
                            case 9: // Sigh / Slouch
                                motionSpinePitch = 12f * ease;
                                motionHeadPitch = 15f * ease;
                                motionBodyBob = -ease * 0.02f;
                                break;
                            case 10: // Nod twice
                                motionHeadPitch = (Mathf.Sin(t * Mathf.PI * 4f) * 12f + 12f) * ease;
                                break;
                            case 11: // Shake head twice
                                motionHeadYaw = Mathf.Sin(t * Mathf.PI * 4f) * 15f * ease;
                                break;
                            case 12: // Adjust nose/face with right hand
                                motionRightArmPitch = -55f * ease;
                                motionRightArmRoll = -15f * ease;
                                motionRightArmYaw = -10f * ease;
                                motionHeadPitch = 5f * ease;
                                break;
                            case 13: // Wave left hand
                                motionLeftArmPitch = -55f * ease;
                                motionLeftArmRoll = (35f + Mathf.Sin(time * 10f) * 15f) * ease;
                                break;
                            case 14: // Wave right hand
                                motionRightArmPitch = -55f * ease;
                                motionRightArmRoll = (-35f - Mathf.Sin(time * 10f) * 15f) * ease;
                                break;
                            case 15: // Shrug
                                motionSpinePitch = 6f * ease;
                                motionLeftArmPitch = -15f * ease;
                                motionRightArmPitch = -15f * ease;
                                motionHeadPitch = 5f * ease;
                                break;
                            case 16: // Dozing off (drops head and jerks up)
                                float drop = t < 0.7f ? (t / 0.7f) : (1.0f - (t - 0.7f) / 0.3f);
                                motionHeadPitch = 28f * drop;
                                motionSpinePitch = 8f * drop;
                                break;
                            case 17: // Inspect desk (look down)
                                motionHeadPitch = 30f * ease;
                                motionSpinePitch = 14f * ease;
                                break;
                            case 18: // Sway side to side
                                motionSpineRoll = Mathf.Sin(time * 4f) * 6f * ease;
                                motionSpineYaw = Mathf.Cos(time * 4f) * 4f * ease;
                                break;
                            case 19: // Look back at tail (left)
                                motionHeadYaw = -55f * ease;
                                motionHeadPitch = 5f * ease;
                                motionTailYaw = 25f * ease;
                                break;
                        }
                    }
                }
                else
                {
                    currentIdleMotion = -1;
                }

                // Adjust based on state
                switch (CurrentState)
                {
                    case CompanionState.FocusReading:
                        headPitch = 25f + Mathf.Sin(time * 0.3f) * 4f;
                        headYaw = Mathf.Cos(time * 0.2f) * 6f;
                        spinePitch = 12f + Mathf.Sin(time * 0.7f) * 1.5f;

                        var pageTurn = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(time * 0.15f)), 16f);
                        rightArmPitch = -pageTurn * 35f;
                        rightArmRoll = -pageTurn * 15f;

                        tailYaw = Mathf.Sin(time * 0.4f) * 5f;
                        tailRoll = Mathf.Cos(time * 0.4f) * 3f;
                        bodyBob = Mathf.Sin(time * 0.7f) * 0.01f;
                        break;

                    case CompanionState.BreakNapping:
                        var sleepCycle = Mathf.Sin(time * 0.5f);
                        headPitch = 32f + sleepCycle * 3f;
                        spinePitch = 4f + sleepCycle * 1.2f;
                        spineYaw = 0f;
                        spineRoll = 0f;

                        leftArmPitch = -5f;
                        rightArmPitch = -5f;

                        tailYaw = Mathf.Sin(time * 0.1f) * 2f;
                        tailRoll = 0f;
                        bodyBob = sleepCycle * 0.008f;
                        break;

                    case CompanionState.Stretching:
                        var stretchTime = Mathf.PingPong(time * 0.4f, 1f);
                        var ease = Mathf.SmoothStep(0f, 1f, stretchTime);

                        headPitch = -25f * ease;
                        spinePitch = -5f * ease;

                        leftArmPitch = -80f * ease;
                        leftArmRoll = 35f * ease;
                        rightArmPitch = -80f * ease;
                        rightArmRoll = -35f * ease;

                        tailYaw = Mathf.Sin(time * 3f) * 15f * ease;
                        bodyBob = ease * 0.05f;
                        break;

                    case CompanionState.Excited:
                        headPitch = -8f + Mathf.Sin(time * 4f) * 5f;
                        headYaw = Mathf.Cos(time * 4f) * 8f;
                        spinePitch = 7f + Mathf.Sin(time * 3.5f) * 4f;

                        leftArmPitch = Mathf.Sin(time * 5f) * 15f;
                        rightArmPitch = Mathf.Cos(time * 5f) * 15f;

                        tailYaw = Mathf.Sin(time * 8f) * 45f;
                        tailRoll = Mathf.Cos(time * 8f) * 15f;
                        bodyBob = Mathf.Sin(time * 5f) * 0.04f;
                        break;

                    case CompanionState.Idle:
                    default:
                        var gesture = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(time * 0.55f)), 8f);
                        rightArmPitch = -secondary * 3f - gesture * 16f;
                        rightArmYaw = gesture * 4f;
                        break;
                }

                // Smoothly update lookAround variables using frame-rate independent easing
                lookAroundPitch = Mathf.Lerp(lookAroundPitch, targetLookAroundPitch, 1f - Mathf.Exp(-5f * Time.deltaTime));
                lookAroundYaw = Mathf.Lerp(lookAroundYaw, targetLookAroundYaw, 1f - Mathf.Exp(-5f * Time.deltaTime));

                float damp = 1f - Mathf.Exp(-5f * Time.deltaTime);

                importedRoot.localPosition = Vector3.Lerp(importedRoot.localPosition, importedBasePosition + Vector3.up * (bodyBob + motionBodyBob), damp);
                importedRoot.localRotation = Quaternion.Slerp(importedRoot.localRotation, importedBaseRotation * Quaternion.Euler(0f, idle * 1.4f, secondary * 1.0f), damp);
                if (spine != null)
                {
                    var targetSpine = spineBaseRotation * Quaternion.Euler(spinePitch + motionSpinePitch, spineYaw + motionSpineYaw, spineRoll + motionSpineRoll);
                    spine.localRotation = Quaternion.Slerp(spine.localRotation, targetSpine, damp);
                }
                if (leftArm != null)
                {
                    var targetLeftArm = leftArmBaseRotation * Quaternion.Euler(leftArmPitch + motionLeftArmPitch, leftArmYaw + motionLeftArmYaw, leftArmRoll + motionLeftArmRoll);
                    leftArm.localRotation = Quaternion.Slerp(leftArm.localRotation, targetLeftArm, damp);
                }
                if (rightArm != null)
                {
                    var targetRightArm = rightArmBaseRotation * Quaternion.Euler(rightArmPitch + motionRightArmPitch, rightArmYaw + motionRightArmYaw, rightArmRoll + motionRightArmRoll);
                    rightArm.localRotation = Quaternion.Slerp(rightArm.localRotation, targetRightArm, damp);
                }
                if (tail != null)
                {
                    var targetTail = tailBaseRotation * Quaternion.Euler(0f, tailYaw + motionTailYaw, tailRoll + motionTailRoll);
                    tail.localRotation = Quaternion.Slerp(tail.localRotation, targetTail, damp);
                }
                if (head != null)
                {
                    Quaternion targetHead;
                    if (Emotion != CompanionEmotion.Neutral)
                    {
                        targetHead = headBaseRotation * targetEmotionRotation;
                    }
                    else
                    {
                        targetHead = headBaseRotation * Quaternion.Euler(headPitch + motionHeadPitch + lookAroundPitch, headYaw + motionHeadYaw + lookAroundYaw, headRoll + motionHeadRoll);
                    }
                    head.localRotation = Quaternion.Slerp(head.localRotation, targetHead, damp);
                }

                // Update scalp filler transform to match head bone exactly with a compact flat dome scale
                if (scalpFiller != null && scalpFiller.activeSelf)
                {
                    scalpFiller.transform.position = head.position + head.up * 0.19f - head.forward * 0.03f;
                    scalpFiller.transform.localScale = new Vector3(0.24f / head.lossyScale.x, 0.11f / head.lossyScale.y, 0.24f / head.lossyScale.z);
                    scalpFiller.transform.rotation = head.rotation;
                }
            }

            if (Time.time >= nextBlink) StartCoroutine(Blink());
            if (Time.time >= nextLook)
            {
                nextLook = Time.time + Random.Range(5f, 10f);
                StartCoroutine(LookAround());
            }
        }

        private IEnumerator Blink()
        {
            nextBlink = Time.time + Random.Range(2.5f, 6f);
            if (importedModel)
            {
                foreach (var shape in blinkShapes) shape.renderer.SetBlendShapeWeight(shape.index, 100f);
                yield return new WaitForSeconds(0.12f);
                foreach (var shape in blinkShapes) shape.renderer.SetBlendShapeWeight(shape.index, 0f);
                yield break;
            }
            var left = leftEye.localScale; var right = rightEye.localScale;
            leftEye.localScale = new Vector3(left.x, 0.012f, left.z);
            rightEye.localScale = new Vector3(right.x, 0.012f, right.z);
            yield return new WaitForSeconds(0.12f);
            leftEye.localScale = left; rightEye.localScale = right;
        }

        private IEnumerator LookAround()
        {
            targetLookAroundPitch = Random.Range(-3f, 3f);
            targetLookAroundYaw = Random.Range(-7f, 7f);
            yield return new WaitForSeconds(Random.Range(0.8f, 1.8f));
            targetLookAroundPitch = 0f;
            targetLookAroundYaw = 0f;
        }

        private void OnMouseDown()
        {
            SetEmotion(CompanionEmotion.Surprised, 0.7f);
            DialogueManager.Instance.Say("ClickReaction", true);
            ProgressionManager.Instance.CharacterInteraction();
            PlayTemporaryState(Random.value > 0.5f ? CompanionState.Excited : CompanionState.Stretching, 3.2f);
        }

        public void SetEmotion(CompanionEmotion emotion, float duration = 2.4f)
        {
            if (emotionRoutine != null) StopCoroutine(emotionRoutine);
            emotionRoutine = StartCoroutine(EmotionSequence(emotion, duration));
        }

        private IEnumerator EmotionSequence(CompanionEmotion emotion, float duration)
        {
            Emotion = emotion;
            if (importedModel)
            {
                var pose = emotion switch
                {
                    CompanionEmotion.Happy => Quaternion.Euler(-4f, 0f, 4f),
                    CompanionEmotion.Sleepy => Quaternion.Euler(7f, 0f, -3f),
                    CompanionEmotion.Encouraging => Quaternion.Euler(-3f, -6f, 0f),
                    CompanionEmotion.Surprised => Quaternion.Euler(-8f, 0f, 0f),
                    _ => Quaternion.identity
                };
                targetEmotionRotation = pose;
                yield return new WaitForSeconds(duration);
                targetEmotionRotation = Quaternion.identity;
                Emotion = CompanionEmotion.Neutral;
                yield break;
            }
            var eyeY = emotion switch { CompanionEmotion.Happy => 0.05f, CompanionEmotion.Sleepy => 0.025f, CompanionEmotion.Surprised => 0.14f, _ => 0.10f };
            leftEye.localScale = new Vector3(0.07f, eyeY, 0.04f);
            rightEye.localScale = new Vector3(0.07f, eyeY, 0.04f);
            if (emotion == CompanionEmotion.Encouraging) bodyRenderer.material.color = new Color(0.48f, 0.72f, 0.62f);
            yield return new WaitForSeconds(duration);
            Emotion = CompanionEmotion.Neutral;
            leftEye.localScale = new Vector3(0.07f, 0.10f, 0.04f);
            rightEye.localScale = new Vector3(0.07f, 0.10f, 0.04f);
            bodyRenderer.material.color = new Color(0.62f, 0.39f, 0.35f);
        }
    }
}
