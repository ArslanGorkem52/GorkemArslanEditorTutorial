using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 20.0f; // Hız ayarı
    private Rigidbody rb;

    void Start()
    {
        // Topun fizik motorunu (Rigidbody) başlatıyoruz
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // Klavyeden sağ-sol ve ileri-geri tuşlarını oku
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        // Hareket yönünü belirle
        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);

        // Topu o yöne doğru it
        rb.AddForce(movement * speed);
    }

    // Küpe çarptığında çalışacak kısım:
    void OnTriggerEnter(Collider other)
    {
        // Eğer çarptığın şeyin etiketi "PickUp" ise onu gizle
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
        }
    }
}