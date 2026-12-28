using System;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float xMax = 30.0f;
    [SerializeField] private float xMin = 10.0f;

    private void LateUpdate()
    {
        float playerXPos = playerTransform.position.x;
        Vector3 cameraPos = transform.position;

        playerXPos = Mathf.Clamp(playerXPos, xMin, xMax);
        transform.position = new Vector3(playerXPos, cameraPos.y, cameraPos.z);
    }
}