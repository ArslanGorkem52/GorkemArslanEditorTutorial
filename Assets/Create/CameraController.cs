using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject player; // İşte o çıkmayan kutucuk bu satır sayesinde gelecek!
    private Vector3 offset;

    void Start()
    {
        offset = transform.position - player.transform.position;
    }

    void LateUpdate()
    {
        transform.position = player.transform.position + offset;
    }
}