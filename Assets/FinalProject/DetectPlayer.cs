using UnityEngine;

public class DetectPlayer : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        // Debug.Log(collision.gameObject.name);

        PlayerController pc = collision.gameObject.GetComponentInParent<PlayerController>();
        if (pc)
        {
            Debug.Log("Hit player");
            EndlessBarrelsManager.Instance.RemoveLife(); 
            Destroy(gameObject);
        }
    }
}
