using UnityEngine;

public class GameOverTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        PlayerController pc = other.gameObject.GetComponentInParent<PlayerController>(); 
        if (pc)
        {
            EndlessBarrelsManager.Instance.OnGameOver(); 
        }
    }
}
