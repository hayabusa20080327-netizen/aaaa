using TMPro;
using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    [Header("¯‚ÌŽ©“®¶¬")]
    [SerializeField] float interval = 2.0f;
    [SerializeField] GameObject starPrefab;

    [Header("—”’n“_")]
    [SerializeField] Transform StartPoint;
    [SerializeField] Transform EndPoint;

    [Header("¶¬‚·‚ée")]
    [SerializeField] Transform parent;




    float timer;
    // Update is called once per frame
    void Update()
    {
        timer +=Time.deltaTime;
        if (timer > interval) { 
            timer = 0;
            Instantiate(starPrefab, GetPoint(), Quaternion.identity,parent);
        }
    }
    Vector3 GetPoint() { 
        Vector3 sPos=StartPoint.position;
        Vector3 ePos=EndPoint.position;
        float x = Random.Range(sPos.x, ePos.x);
        float y = Random.Range(sPos.y, ePos.y);
        float z = Random.Range(sPos.z, ePos.z);
        return new Vector3(x,y,z);
    }

}
