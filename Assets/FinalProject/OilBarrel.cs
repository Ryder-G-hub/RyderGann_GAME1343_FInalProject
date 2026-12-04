using UnityEngine;

public class OilBarrel : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)   
    {
        //Debug.Log("Hit " + other.gameObject.name);

        BarrrelPrefab barrel = other.gameObject.GetComponentInParent<BarrrelPrefab>();

        if (barrel)
        {
            barrel.OnRemoveFromWorld(); 
        }
    }
}
