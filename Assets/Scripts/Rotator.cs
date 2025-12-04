using UnityEngine;

public class Rotator : MonoBehaviour
{

 void Update()
    {
        transform.Rotate (new Vector3 (15, 30, 45) * Time.deltaTime); // Rotar el objeto en cada frame
    }
 
}