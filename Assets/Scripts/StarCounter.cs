using TMPro;
using UnityEngine;

public class StarCounter : MonoBehaviour
{
    public static StarCounter Instance => Instance;
    static StarCounter instance;

    [Header("星取得数")]
    [Tooltip("取得必要数"), SerializeField] int needCount = 10;
    [Tooltip("星取得テキスト"), SerializeField] TextMeshProUGUI starText;
    int count;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        count = needCount;
    }

    // Update is called once per frame
    void Update()
    {
        starText.text = count.ToString() + " / " + needCount.ToString();
    }

    void GetStar()
    {
        count--;

        Debug.Log("残りコイン必要数：" + count);
    }
    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }
}
