using UnityEngine;
using System;

public class Place : MonoBehaviour, InteractableWithHint
{
    [SerializeField] private Good _flower;
    [SerializeField] private bool _isFull;
    [SerializeField] private FlowerType _flowerType;

    public event Action<Place> RemovedGood;

    public bool IsFull => _isFull;
    public bool HasGood => _flower != null;

    public FlowerType FlowersType => _flowerType;

    public Transform Transform => transform;

    private void Awake()
    {
        if (_flower != null)
        {
            SetGood(_flower);
            _flower.MovedToAnotherShelf += RemoveGood;
        }
    }

    public Good GetGood()
    {
        return _flower;
    }

    public void SetGood(Good good)
    {
        if (_flower == null || good == _flower)
        {
            _isFull = true;
            _flower = good;
            _flower.transform.position = transform.position;
            _flower.SetPosition();
        }
    }

    public void RemoveGood()
    {
        if (_flower != null)
        {
            _flower.MovedToAnotherShelf -= RemoveGood;
            _isFull = false;
            _flower = null;
            RemovedGood?.Invoke(this);
        }
    }

    private void OnDestroy()
    {
        if (_flower != null)
        {
            _flower.MovedToAnotherShelf -= RemoveGood;
        }
    }
}

