using UnityEngine;

public class Repawnplayer : MonoBehaviour
{
    [Header("プレイヤーリスポーン")]
    [Tooltip("リスポーンポイント"), SerializeField]
    private Transform respawnPoint;

    private CharacterController cc;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cc = GetComponent<CharacterController>();
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Respawn") == true) { 
            cc.enabled = false;
            transform.position = respawnPoint.position;
            cc.enabled = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
