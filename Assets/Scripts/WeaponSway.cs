using UnityEngine;

namespace TheDeep
{
    public class WeaponSway : MonoBehaviour
    {
        [Header("References")]
        public FPController controller;
        public Transform weapon;
        public Transform lightPoint;

        [Header("Sway Settings")]
        public float baseSwayAmount = 0.01f;
        public float sprintSwayMultiplier = 2f;
        public float swaySpeed = 4f;

        [Header("Sprint Offset")]
        public Vector3 sprintOffset = new Vector3(0.15f, -0.1f, 0f);

        private Vector3 startPos;

        void Start()
        {
            startPos = weapon.localPosition;
        }

        void Update()
        {
            // 1. Choose sway amount
            float swayAmount = controller.Sprinting
                ? baseSwayAmount * sprintSwayMultiplier
                : baseSwayAmount;

            // 2. Base sway
            float swayX = Mathf.Sin(Time.time * swaySpeed) * swayAmount;
            float swayY = Mathf.Cos(Time.time * swaySpeed) * swayAmount;

            Vector3 swayPos = new Vector3(swayX, swayY, 0f);

            // 3. Add sprint offset ONLY when sprinting
            Vector3 offset = controller.Sprinting ? sprintOffset : Vector3.zero;

            // 4. Final position = start + offset + sway
            Vector3 finalPos = startPos + offset + swayPos;

            weapon.localPosition = finalPos;

            // 5. Flashlight follows weapon
            lightPoint.localPosition = finalPos;
        }
    }
}