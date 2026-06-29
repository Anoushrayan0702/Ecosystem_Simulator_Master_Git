using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimulationCamera : MonoBehaviour {
    [Header("Movement")]
    public float moveSpeed = 20f;
    
    [Header("Selection")]
    public Animal selectedAnimal;
    public Vector3 followOffset = new Vector3(0, 5, -5);

    [Header("Mouse Settings")]
    public float lookSensitivity = 2f;
    private bool isLocked = true;
    private float pitch = 0f;
    private float yaw = 0f;

    void Start(){
        UpdateCursorState();
    }

    void Update() {
        // 1. TOGGLE LOCK
        if(Input.GetKeyDown(KeyCode.L)){
            isLocked = !isLocked;
            UpdateCursorState();
        }
        // 2. CAMERA ROTATION
        if (isLocked && selectedAnimal == null) {
            yaw += Input.GetAxis("Mouse X") * lookSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * lookSensitivity;
            pitch = Mathf.Clamp(pitch, -80f, 80f); // Prevents flipping upside down

            transform.eulerAngles = new Vector3(pitch, yaw, 0f);
        }
        // 3. CLICK TO SELECT
        if (Input.GetMouseButtonDown(0)) {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit)) {
                Animal a = hit.collider.GetComponentInParent<Animal>();
                if (a != null){
                    selectedAnimal = a;
                    followOffset = transform.position - selectedAnimal.transform.position;    
                }
                else selectedAnimal = null; // Clicked ground, deselect
            }
        }
        // 4. FOLLOW OR FLY
        //Scroll Code
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f) {
            // Zoom in or out by changing the Y and Z of the offset
            followOffset.y -= scroll * 50f;
            followOffset.z += scroll * 50f; 
            // Clamp it so you don't go through the ground
            followOffset.y = Mathf.Clamp(followOffset.y, 2f, 40f);
            followOffset.z = Mathf.Clamp(followOffset.z, -40f, -2f);
        }
        //Actual Follow Code        
        if (selectedAnimal != null) {
            // Smoothly follow the animal
            transform.position = Vector3.Lerp(transform.position, selectedAnimal.transform.position + followOffset, Time.deltaTime * 5f);
            
            // Press Escape to stop following
            if (Input.GetKeyDown(KeyCode.Escape)) selectedAnimal = null;
        } else {
            FreeFly();
        }

    }
    void UpdateCursorState() {
        if (isLocked) {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        } else {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void FreeFly() {
        // 1. Planar Movement (WASD)
        //Forward Vector
        Vector3 forward = transform.forward;
        forward.y = 0;
        forward = forward.normalized;

        //Right Vector
        Vector3 right = transform.right;
        right.y = 0;
        right = right.normalized;

        // 2. Vertical Movement (Space/Shift)
        float upDown = 0;
        if (Input.GetKey(KeyCode.Space)) upDown = 1f;      // Fly Up
        if (Input.GetKey(KeyCode.LeftShift)) upDown = -1f; // Fly Down

        //Combine with Inputs
        Vector3 moveDir = (forward * Input.GetAxis("Vertical")) + (right * Input.GetAxis("Horizontal"));
        transform.position += (moveDir + (Vector3.up * upDown)) * moveSpeed * Time.deltaTime;
    }
}
