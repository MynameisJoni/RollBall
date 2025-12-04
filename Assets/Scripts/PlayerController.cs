using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
 private Rigidbody rb; 
 private int count;
 private float movementX;
 private float movementY;
 public float speed = 0;
 public TextMeshProUGUI countText;
 public GameObject winTextObject;

 void Start()
    {
        rb = GetComponent<Rigidbody>(); // Obtener el componente Rigidbody
        count = 0;
        SetCountText(); // Inicializar el contador en la UI
        winTextObject.SetActive(false); // Asegurarse de que el texto de victoria esté oculto al inicio
    }
 
 void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>(); // Obtener el vector de movimiento del input
        movementX = movementVector.x; // Asignar el valor X del movimiento
        movementY = movementVector.y; // Asignar el valor Y del movimiento
    }

 private void FixedUpdate() 
    {
        Vector3 movement = new Vector3 (movementX, 0.0f, movementY); // Crear un vector de movimiento en 3D
        rb.AddForce(movement * speed); // Aplicar fuerza al Rigidbody para mover el jugador
    }

 
 void OnTriggerEnter(Collider other) 
    {
 if (other.gameObject.CompareTag("PickUp")) // Verificar si el objeto tiene la etiqueta "PickUp"
        {
            other.gameObject.SetActive(false);// Desactivar el objeto recogible
            count = count + 1;
            SetCountText(); // Actualizar el contador en la UI
        }
    }

 void SetCountText() 
    {
        countText.text = "Count: " + count.ToString(); // Actualizar el texto del contador en la UI

    if (count >= 12)
        {
            winTextObject.SetActive(true); // Mostrar el texto de victoria si se han recogido suficientes objetos
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy")) // Verificar si el objeto tiene la etiqueta "Enemy"
    {
        Destroy(gameObject); // Destruir el objeto del jugador al colisionar con un enemigo
        winTextObject.gameObject.SetActive(true); // Mostrar el texto de derrota
        winTextObject.GetComponent<TextMeshProUGUI>().text = "Perdiste =("; // Cambiar el texto a "You Lose!"
    }
    }
}