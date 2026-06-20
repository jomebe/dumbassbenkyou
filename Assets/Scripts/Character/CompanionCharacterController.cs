using System.Collections;
using UnityEngine;

namespace DumbassBenkyou
{
    public enum CompanionEmotion { Neutral, Happy, Sleepy, Encouraging, Surprised }

    public sealed class CompanionCharacterController : MonoBehaviour
    {
        public CompanionEmotion Emotion { get; private set; }
        private Transform head;
        private Transform leftEye;
        private Transform rightEye;
        private Renderer bodyRenderer;
        private Vector3 baseScale;
        private Quaternion headBaseRotation;
        private float nextBlink;
        private float nextLook;
        private Coroutine emotionRoutine;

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
            var breath = 1f + Mathf.Sin(Time.time * 1.55f) * 0.009f;
            transform.localScale = new Vector3(baseScale.x, baseScale.y * breath, baseScale.z);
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
            var left = leftEye.localScale; var right = rightEye.localScale;
            leftEye.localScale = new Vector3(left.x, 0.012f, left.z);
            rightEye.localScale = new Vector3(right.x, 0.012f, right.z);
            yield return new WaitForSeconds(0.12f);
            leftEye.localScale = left; rightEye.localScale = right;
        }

        private IEnumerator LookAround()
        {
            var target = headBaseRotation * Quaternion.Euler(Random.Range(-3f, 3f), Random.Range(-7f, 7f), 0f);
            for (var t = 0f; t < 1f; t += Time.deltaTime * 1.5f) { head.localRotation = Quaternion.Slerp(head.localRotation, target, t); yield return null; }
            yield return new WaitForSeconds(Random.Range(0.5f, 1.5f));
            for (var t = 0f; t < 1f; t += Time.deltaTime * 1.5f) { head.localRotation = Quaternion.Slerp(head.localRotation, headBaseRotation, t); yield return null; }
        }

        private void OnMouseDown()
        {
            SetEmotion(CompanionEmotion.Surprised, 0.7f);
            DialogueManager.Instance.Say("ClickReaction", true);
            ProgressionManager.Instance.CharacterInteraction();
        }

        public void SetEmotion(CompanionEmotion emotion, float duration = 2.4f)
        {
            if (emotionRoutine != null) StopCoroutine(emotionRoutine);
            emotionRoutine = StartCoroutine(EmotionSequence(emotion, duration));
        }

        private IEnumerator EmotionSequence(CompanionEmotion emotion, float duration)
        {
            Emotion = emotion;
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

