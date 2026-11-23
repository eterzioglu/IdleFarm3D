using UnityEngine;
using UnityEngine.Pool;

/// <summary>
/// Banknotlar için ortak pool. MoneyPile ve PlayerMoneyStack aynı objeleri paylaşır:
/// alandan oyuncuya geçen banknot yeniden oluşturulmaz, harcanan banknot pool'a döner.
/// </summary>
public class MoneyPool : MonoBehaviour
{
    public static MoneyPool Instance { get; private set; }

    [SerializeField] private GameObject billPrefab;
    [SerializeField] private int prewarmCount = 50;  
    [SerializeField] private int maxSize = 300;  

    private ObjectPool<GameObject> pool;
    public Vector3 BillScale => billPrefab.transform.localScale;

    public static void SetWorldScale(Transform t, Vector3 worldScale)
    {
        Vector3 p = t.parent != null ? t.parent.lossyScale : Vector3.one;
        t.localScale = new Vector3(
            p.x != 0f ? worldScale.x / p.x : worldScale.x,
            p.y != 0f ? worldScale.y / p.y : worldScale.y,
            p.z != 0f ? worldScale.z / p.z : worldScale.z);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        pool = new ObjectPool<GameObject>(
            createFunc: () => Instantiate(billPrefab, transform),
            actionOnGet: bill => bill.SetActive(true),
            actionOnRelease: bill =>
            {
                bill.SetActive(false);
                bill.transform.SetParent(transform, false);
                SetWorldScale(bill.transform, BillScale);
            },
            actionOnDestroy: bill => Destroy(bill),
            collectionCheck: Application.isEditor,  
            defaultCapacity: prewarmCount,
            maxSize: maxSize);

        Prewarm();
    }

    private void Prewarm()
    {
        var temp = new GameObject[prewarmCount];
        for (int i = 0; i < prewarmCount; i++) temp[i] = pool.Get();
        for (int i = 0; i < prewarmCount; i++) pool.Release(temp[i]);
    }

    public GameObject Get() => pool.Get();

    public void Release(GameObject bill)
    {
        if (bill != null) pool.Release(bill);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
