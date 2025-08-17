using UnityEngine;
using System;
using System.Collections.Generic;
using System.Collections;

public class ItemDestroyer : MonoBehaviour
{
    [SerializeField] private ParticleSystem _particleSystem;

    public event Action DestroyingFinished;

    public void DestroyGoods(List<Item> goods)
    {
        foreach (var good in goods)
        {
            good.MoveToCentre();
        }

        StartCoroutine(Destroy(goods));
    }

    private IEnumerator Destroy(List<Item> goods)
    {
        yield return new WaitUntil(() => AllGoodsMoved(goods));

        foreach (var good in goods)
        {
            Destroy(good.gameObject);
        }

        _particleSystem.Play();

        DestroyingFinished?.Invoke();
    }

    private bool AllGoodsMoved(List<Item> goods)
    {
        foreach (var good in goods)
        {
            if (good.MovementFinished == false)
                return false;
        }

        return true;
    }
}
