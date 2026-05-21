using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEditor.Rendering.LookDev;


namespace TheDeep
{
    [RequireComponent(typeof(CharacterController))]
    public class FPController : MonoBehaviour
    {

        [Header("Movement Perameters")]
        public float MaxSpeed => SprintInput ? SprintSpeed : WalkSpeed;
        public float Acceleration = 15f;

        [SerializeField] float WalkSpeed = 3.5f;
        [SerializeField] float SprintSpeed = 8f;

        public Vector3 CurrentVelocity {  get; private set; }
        public float CurrentSpeed { get; private set; }

        public bool Sprinting
        {
            get
            {
                return SprintInput && CurrentSpeed > 0.1f;
            }
        }


        [Header("Looking Perameters")]
        public Vector2 LookSensitivity = new Vector2(0.1f, 0.1f);

        public float PitchLimit = 85f;

        [SerializeField] float currentPitch = 0f;

        public float CurrentPitch
        {
            get => currentPitch;

            set
            {
                currentPitch = Mathf.Clamp(value, -PitchLimit, PitchLimit);
            }
        }

        [Header("Camera Perameters")]
        [SerializeField] float CameraNormalFOV = 60f;
        [SerializeField] float CameraSprintFOV = 80f;
        [SerializeField] float CameraFOVSmoothing = 3f;

        float TargetCameraFOV
        {
            get
            {
                return Sprinting ? CameraSprintFOV : CameraNormalFOV;
            }
        }


        [Header("input")]
        public Vector2 MoveInput;
        public Vector2 LookInput;
        public bool SprintInput;
        

        [Header("Components")]
        [SerializeField] CinemachineCamera fpCamera;
        [SerializeField] CharacterController characterController;

        #region Unity Methods

        void OnValidate()
        {
            if (characterController == null)
            {
                characterController = GetComponent<CharacterController>();
            }
        }

        void Update()
        {
            MoveUpdate();
            LookUpdate();
            CameraUpdate();
        }

        #endregion


        #region Controller Methods

        void MoveUpdate()
        {
            Vector3 motion = transform.forward * MoveInput.y + transform.right * MoveInput.x;
            motion.y = 0f;
            motion.Normalize();

            if (motion.sqrMagnitude >= 0.01f)
            {
                CurrentVelocity = Vector3.MoveTowards(CurrentVelocity, motion * MaxSpeed, Acceleration * Time.deltaTime);
            }
            else
            {
                CurrentVelocity = Vector3.MoveTowards(CurrentVelocity, Vector3.zero , Acceleration * Time.deltaTime);
            }

            float  verticalVelocity = Physics.gravity.y * 1000f * Time.deltaTime;

            Vector3 fullVelocity = new Vector3(CurrentVelocity.x, verticalVelocity, CurrentVelocity.z);

            characterController.Move(fullVelocity * Time.deltaTime);

            // Updating Speed
            CurrentSpeed = CurrentVelocity.magnitude;
        }

        void LookUpdate()
        {
            Vector2 input = new Vector2(LookInput.x * LookSensitivity.x, LookInput.y * LookSensitivity.y);

            // Looking up and down
            CurrentPitch -= input.y;

            fpCamera.transform.localRotation = Quaternion.Euler(CurrentPitch, 0f, 0f);

            // Looking left and right
            transform.Rotate(Vector3.up * input.x);
        }

        void CameraUpdate()
        {
            fpCamera.Lens.FieldOfView = Mathf.Lerp(fpCamera.Lens.FieldOfView, TargetCameraFOV, CameraFOVSmoothing * Time.deltaTime);
        }

        #endregion
    }
}