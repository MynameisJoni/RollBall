using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
 public GameObject player;

 private Vector3 offset;

 void Start()
    {
        offset = transform.position - player.transform.position; // Calcular el offset inicial
    }

 void LateUpdate()
    {
        transform.position = player.transform.position + offset;  // Actualizar la posición de la cámara
    }
}