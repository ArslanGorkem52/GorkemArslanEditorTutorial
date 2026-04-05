using UnityEngine;

public class Rotator : MonoBehaviour
{
    void Update()
    {
        // Küpü her saniye kendi ekseninde döndürür
        transform.Rotate(new Vector3(15, 30, 45) * Time.deltaTime);
    }
}