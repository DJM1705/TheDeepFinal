using UnityEngine;

namespace TheDeep
{
    public class WeaponSprintSway : MonoBehaviour
    {
        [Header("References")]
        public FPController controller;   // Reference to your movement controller
        public Transform weapon;          // Weapon sprite transform
        public Transform lightPoint;      // Flashlight object

        [Header("Offsets")]
        public Vector3 normalOffset = Vector3.zero;
        public Vector3 sprintOffset = new Vector3(0.15f, -0.1f, 0f);

        [Header("Sway Settings")]
        public float normalSway = 0.02f;
        public float sprintSway = 0.06f;

        [Header("Shake Settings")]
        public float sprintShakeAmount = 0.02f;
        public float sprintShakeSpeed = 20f;

        [Header("Smoothing")]
        public float offsetLerpSpeed = 8f;

        private Vector3 targetOffset;

        void Start()
        {
            targetOffset = normalOffset;
        }

        void Update()
        {
            bool sprinting = controller.Sprinting;

            // Choose offset based on sprinting
            targetOffset = sprinting ? sprintOffset : normalOffset;

            // Smoothly move weapon to offset
            Vector3 finalPos = Vector3.Lerp(
                weapon.localPosition,
                targetOffset,
                Time.deltaTime * offsetLerpSpeed
            );

            // Add shake when sprinting
            if (sprinting)
            {
                float shakeX = Mathf.Sin(Time.time * sprintShakeSpeed) * sprintShakeAmount;
                float shakeY = Mathf.Cos(Time.time * sprintShakeSpeed) * sprintShakeAmount;
                finalPos += new Vector3(shakeX, shakeY, 0f);
            }

            weapon.localPosition = finalPos;

            // Flashlight follows weapon
            lightPoint.localPosition = weapon.localPosition;
        }
    }
}