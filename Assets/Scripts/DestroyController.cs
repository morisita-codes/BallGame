using UnityEngine;

public class DestroyController : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Pin")
        {
            Destroy(other.gameObject);
            Debug.Log("ピンを削除しました");
        }
        if (other.gameObject.tag == "Ball")
        {
            Destroy(other.gameObject);
            Debug.Log("ボールを削除しました");
        }
    }
}
