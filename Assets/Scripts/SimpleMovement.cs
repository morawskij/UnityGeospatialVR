using UnityEngine;
using UnityEngine.InputSystem;
using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProceduralMeshes {
    public class SimpleMovement : MonoBehaviour
    {

        public float moveSensibility = 0.04f;
        public float rotationSensibility = 0.1f;
        public InputAction moveAction;
        public InputAction rotateYAction;
        public InputAction rotateXAction;
        public ProceduralMeshSimplerApproach terrain;
        private Vector3 moveInput;
        private float rotateY;
        private float rotateX;
        private float pitch;
        private float yaw;
        private bool movementSpeedCorrected = false;


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            pitch = transform.eulerAngles.x;
            yaw = transform.eulerAngles.y;
        }

        void OnEnable()
        {
            moveAction.Enable();
            rotateXAction.Enable();
            rotateYAction.Enable();
        }

        // Update is called once per frame
        void Update()
        {
            pitch = transform.eulerAngles.x;
            yaw = transform.eulerAngles.y;
            EventSystem eventSystem = EventSystem.current;
            GameObject selectedObject = eventSystem != null
                ? eventSystem.currentSelectedGameObject
                : null;

            if (selectedObject != null &&
                selectedObject.GetComponentInParent<InputField>() != null)
            {
                return;
            }            
            if (!movementSpeedCorrected)
            {
                try
                {
                    moveSensibility*=terrain.overallScaleFactor;
                    movementSpeedCorrected = true;
                }
                catch
                {
                    return;
                }
            }
            moveInput = moveAction.ReadValue<Vector3>();
            transform.Translate(moveInput * (moveSensibility/Mathf.Pow(2,terrain.deepestLevel)), Space.Self);
            rotateX = rotateXAction.ReadValue<float>();
            rotateY = rotateYAction.ReadValue<float>();

            pitch = Mathf.Repeat(pitch + rotateX * rotationSensibility, 360f);
            yaw = Mathf.Repeat(yaw + rotateY * rotationSensibility, 360f);

            transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }
    }
}