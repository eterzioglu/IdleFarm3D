using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(BoxCollider))]
public class MoneyPile : MonoBehaviour
{
    [Header("Visual")]
    [SerializeField] private Transform pileOrigin;           
    [SerializeField] private int columns = 2;
    [SerializeField] private int rows = 3;
    [SerializeField] private float spacingX = 0.45f;
    [SerializeField] private float spacingZ = 0.25f;
    [SerializeField] private float layerHeight = 0.08f;
    [SerializeField] private int valuePerBill = 10;
    [SerializeField] private int maxVisibleBills = 60;

    [Header("Collect")]
    [SerializeField] private float collectInterval = 0.05f;

    public int StoredAmount { get; private set; }
    public event Action<int> OnAmountChanged;

    private readonly List<GameObject> bills = new List<GameObject>();
    private PlayerMoneyStack playerStack;
    private Coroutine collectRoutine;

    private int PerLayer => Mathf.Max(1, columns * rows);

    private void Awake()
    {
        GetComponent<BoxCollider>().isTrigger = true;
        if (pileOrigin == null) pileOrigin = transform;
    }

#region Test

    private void Start()
    {
        StartCoroutine(TestAddMoney());
    }   

    private IEnumerator TestAddMoney()
    {
        while (true)
        {
            AddMoney(UnityEngine.Random.Range(1, 100));
            yield return new WaitForSeconds(1f);
        }
    }
#endregion

    public void AddMoney(int amount)
    {
        if (amount <= 0) return;
        StoredAmount += amount;
        RefreshVisuals();
        OnAmountChanged?.Invoke(StoredAmount);
    }

    private void RefreshVisuals()
    {
        int target = Mathf.Min(Mathf.CeilToInt(StoredAmount / (float)Mathf.Max(1, valuePerBill)), maxVisibleBills);
        while (bills.Count < target)
        {
            GameObject bill = MoneyPool.Instance.Get();
            bill.transform.SetParent(pileOrigin, false);
            bill.transform.localPosition = SlotPosition(bills.Count);
            bill.transform.localRotation = Quaternion.identity;
            MoneyPool.SetWorldScale(bill.transform, MoneyPool.Instance.BillScale);
            bills.Add(bill);
        }
    }

    private Vector3 SlotPosition(int index)
    {
        int layer = index / PerLayer;
        int inLayer = index % PerLayer;
        return new Vector3((inLayer % columns) * spacingX, layer * layerHeight, (inLayer / columns) * spacingZ);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerStack = other.GetComponentInChildren<PlayerMoneyStack>();
        if (playerStack == null)
        {
            GameLogger.Log("Player has no PlayerMoneyStack component.", LogLevel.Warning);
            return;
        }

        if (collectRoutine == null)
            collectRoutine = StartCoroutine(CollectLoop());
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) playerStack = null;
    }

    private IEnumerator CollectLoop()
    {
        while (playerStack != null && StoredAmount > 0)
        {
            if (bills.Count == 0) RefreshVisuals();
            if (bills.Count == 0) break;

            int give = Mathf.Min(valuePerBill, StoredAmount);
            GameObject bill = bills[bills.Count - 1];
            bills.RemoveAt(bills.Count - 1);

            StoredAmount -= give;
            OnAmountChanged?.Invoke(StoredAmount);
            playerStack.ReceiveBill(bill, give);

            yield return new WaitForSeconds(collectInterval);
        }

        collectRoutine = null;
    }

    private void OnDisable()
    {
        collectRoutine = null;
        playerStack = null;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Transform origin = pileOrigin != null ? pileOrigin : transform;
        Gizmos.color = Color.green;
        for (int i = 0; i < PerLayer; i++)
            Gizmos.DrawWireCube(origin.TransformPoint(SlotPosition(i)), new Vector3(0.4f, 0.05f, 0.2f));
    }
#endif
}
