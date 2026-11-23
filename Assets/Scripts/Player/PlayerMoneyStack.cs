using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class PlayerMoneyStack : MonoBehaviour
{
    [Header("Stack")]
    [SerializeField] private Transform stackPoint;          // Sırtta / kafa üstünde boş obje
    [SerializeField] private float billHeight = 0.08f;
    [SerializeField] private int valuePerBill = 10;         // Kuledeki bir banknot kaç altın
    [SerializeField] private int maxBills = 40;             // Üstü sadece altın sayısına yansır

    [Header("Fly")]
    [SerializeField] private float flyDuration = 0.25f;
    [SerializeField] private float flyArcHeight = 1.0f;

    public int Count => bills.Count;

    private readonly List<GameObject> bills = new List<GameObject>();
    private Transform spendTarget;                           

    private void Start()
    {
        if (stackPoint == null) stackPoint = transform;
        GoldManager.Instance.OnGoldChanged += SyncWithGold;
        SyncWithGold(GoldManager.Instance.Gold);             // Save'den gelen altını göster
    }

    private void OnDestroy()
    {
        if (GoldManager.Instance != null)
            GoldManager.Instance.OnGoldChanged -= SyncWithGold;
    }

    public void SetSpendTarget(Transform target) => spendTarget = target;

    public void ReceiveBill(GameObject bill, int goldValue)
    {
        StartCoroutine(FlyToStack(bill, goldValue));
    }

    private IEnumerator FlyToStack(GameObject bill, int goldValue)
    {
        bill.transform.SetParent(null, true);
        Vector3 start = bill.transform.position;
        Quaternion startRot = bill.transform.rotation;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / flyDuration;
            Vector3 end = stackPoint.TransformPoint(SlotPosition(bills.Count));
            Vector3 pos = Vector3.Lerp(start, end, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * flyArcHeight;
            bill.transform.position = pos;
            bill.transform.rotation = Quaternion.Slerp(startRot, stackPoint.rotation, t);
            yield return null;
        }

        if (bills.Count < maxBills)
            PlaceOnTop(bill);
        else
            MoneyPool.Instance.Release(bill);

        // Önce banknot eklendi, sonra altın: senkron fazladan banknot üretmez
        if (goldValue > 0) GoldManager.Instance.AddGold(goldValue);
    }

    private int DesiredCount(int gold)
    {
        if (gold <= 0) return 0;
        return Mathf.Min(Mathf.CeilToInt(gold / (float)Mathf.Max(1, valuePerBill)), maxBills);
    }

    private void SyncWithGold(int gold)
    {
        int desired = DesiredCount(gold);

        while (bills.Count > desired)
            RemoveTop();

        while (bills.Count < desired)
            PlaceOnTop(MoneyPool.Instance.Get());
    }

    private void PlaceOnTop(GameObject bill)
    {
        bill.transform.SetParent(stackPoint, false);
        bill.transform.localPosition = SlotPosition(bills.Count);
        bill.transform.localRotation = Quaternion.identity;
        MoneyPool.SetWorldScale(bill.transform, MoneyPool.Instance.BillScale);
        bills.Add(bill);
    }

    private void RemoveTop()
    {
        int last = bills.Count - 1;
        GameObject bill = bills[last];
        bills.RemoveAt(last);

        if (spendTarget != null)
            StartCoroutine(FlyAndRelease(bill, spendTarget));
        else
            MoneyPool.Instance.Release(bill);
    }

    private IEnumerator FlyAndRelease(GameObject bill, Transform target)
    {
        bill.transform.SetParent(null, true);
        Vector3 start = bill.transform.position;
        Vector3 startScale = bill.transform.localScale; // parent yok, local = dünya boyutu
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / flyDuration;
            Vector3 end = target != null ? target.position : start;
            Vector3 pos = Vector3.Lerp(start, end, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * flyArcHeight;
            bill.transform.position = pos;
            bill.transform.localScale = startScale * Mathf.Lerp(1f, 0.3f, t);
            yield return null;
        }

        MoneyPool.Instance.Release(bill);
    }

    private Vector3 SlotPosition(int index) => new Vector3(0f, index * billHeight, 0f);
}
