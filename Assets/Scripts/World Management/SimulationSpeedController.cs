using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimulationSpeedController : MonoBehaviour {
    [Range(1, 100)] public float simSpeed = 1f;

    void Update() {
        // Optional: Press 'T' to toggle between 1x and 10x
        if (Input.GetKeyDown(KeyCode.KeypadPlus)) {
            simSpeed = Mathf.Min(simSpeed + 1f, 30f);
            Time.timeScale = simSpeed;
        }
        if (Input.GetKeyDown(KeyCode.KeypadMinus)) {
            simSpeed = Mathf.Max(simSpeed - 1f, 1f);
            Time.timeScale = simSpeed;
        }
    }
}
