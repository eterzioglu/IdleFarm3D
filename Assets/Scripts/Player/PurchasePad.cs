using UnityEngine;
using System.Collections;

public class PurchasePad : MonoBehaviour
{
    private Coroutine moneyCoroutine;

    private IEnumerator MoneySpend()
    {
        while (true)
        {
            GoldManager.Instance.TrySpendGold(10);
            GameLogger.Log("Player is on the purchase pad and spent 10 gold.");
            yield return new WaitForSeconds(.1f);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMoneyStack stack = other.GetComponentInChildren<PlayerMoneyStack>();
            if (stack != null) stack.SetSpendTarget(transform);

            if (moneyCoroutine == null)
                moneyCoroutine = StartCoroutine(MoneySpend());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMoneyStack stack = other.GetComponentInChildren<PlayerMoneyStack>();
            if (stack != null) stack.SetSpendTarget(null);

            if (moneyCoroutine != null)
            {
                StopCoroutine(moneyCoroutine);
                moneyCoroutine = null;
            }
        }
    }
}
