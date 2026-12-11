using UnityEngine;

public class pickup : MonoBehaviour
{
    [SerializeField]
    private GameObject getEffectPrefab;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Instantiate(getEffectPrefab,transform.position,Quaternion.identity);

            Destroy(gameObject);
        }
    }
}
