using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(GoodDestroyer))]
public class Platform : MonoBehaviour
{
    [SerializeField] private List<Place> _frontPlaces = new List<Place>();
    [SerializeField] private List<Place> _backPlaces = new List<Place>();

    [SerializeField] private GoodDestroyer _itemDestroyer;
    [SerializeField] private ParticlePlayer _particles;

    private Dictionary<Place, Good> _backItemsDictionary = new Dictionary<Place, Good>();

    private bool _isSwitchingLines = false;

    public IReadOnlyList<Place> FrontPlaces => _frontPlaces;

    public void Initialize()
    {
        SetGoodsToPlaces(_backPlaces, _backItemsDictionary);

        DisableBackGoods();

        _itemDestroyer = GetComponent<GoodDestroyer>();
        //_itemDestroyer.DestroyingFinished += _particles.PlayParticles;

        foreach (var place in _frontPlaces)
        {
            place.RemovedGood += OnFrontPlaceRemovedGood;
            _itemDestroyer.DestroyingFinished += place.RemoveGood;
        }

        _itemDestroyer.DestroyingFinished += SwitchLines;
    }

    public bool HasBackItems()
    {
        foreach (var place in _backPlaces)
        {
            if (place.HasGood)
                return true;
        }
        return false;
    }

    private void SetGoodsToPlaces(List<Place> places, Dictionary<Place, Good> goodsDictionary)
    {
        foreach (var place in places)
        {
            if (place.HasGood == true)
            {
                Good good = place.GetGood();

                if (goodsDictionary.ContainsKey(place) == false)
                {
                    goodsDictionary.Add(place, good);
                }
            }
        }
    }

    private void DisableBackGoods()
    {
        foreach (var place in _backPlaces)
        {
            if (place.HasGood == true)
            {
                place.GetGood().Disable();
            }
        }
    }

    public bool AbleToAdd(Place place, Good good)
    {
        return TryGetPlace(out place) == true && IsGoodOnFrontLine(good) == false;
    }

    public bool TryAdd(Good good, Place place)
    {
        if (TryGetPlace(out place) == true && IsGoodOnFrontLine(good) == false)
        {
            good.transform.parent = transform;
            place.SetGood(good);

            if (IsFrontLineFull() == true)
            {
                HandleFullFrontLine();
            }

            return true;
        }

        return false;
    }

    public bool TryGetPlace(out Place place)
    {
        foreach (var placeCandidate in _frontPlaces)
        {
            if (placeCandidate.IsFull == false)
            {
                place = placeCandidate;
                return true;
            }
        }

        place = null;
        return false;
    }

    private bool IsGoodOnFrontLine(Good good)
    {
        foreach (var place in _frontPlaces)
        {
            if (place.HasGood == true && place.GetGood() == good)
                return true;
        }

        return false;
    }

    private bool IsFrontLineFull()
    {
        foreach (var place in _frontPlaces)
        {
            if (place.IsFull == false)
            {
                return false;
            }
        }

        return true;
    }

    private void HandleFullFrontLine()
    {
        if (_frontPlaces.Count == 0)
            return;

        Good firstGood = _frontPlaces[0].HasGood == true ? _frontPlaces[0].GetGood() : null;

        if (firstGood == null)
            return;

        string goodName = firstGood.Name;

        foreach (var place in _frontPlaces)
        {
            if (place.HasGood == false || place.GetGood().Name.ToLower() != goodName.ToLower())
            {
                return;
            }
        }

        List<Good> goods = new List<Good>();

        foreach (var place in _frontPlaces)
        {
            goods.Add(place.GetGood());
        }

        _itemDestroyer.DestroyGoods(goods);
    }

    private void SwitchLines()
    {
        if (_isSwitchingLines == true)
            return;

        _isSwitchingLines = true;

        for (int i = 0; i < _backPlaces.Count; i++)
        {
            Place backPlace = _backPlaces[i];

            if (_backItemsDictionary.ContainsKey(backPlace) == true)
            {
                Good backGood = _backItemsDictionary[backPlace];
                backGood.Enable();
                backPlace.RemoveGood();
                TryGetPlace(out Place frontPlace);

                if (TryGetPlace(out frontPlace))
                {
                    TryAdd(backGood, frontPlace);
                    backGood.MovedToAnotherShelf += frontPlace.RemoveGood;
                }
            }
        }

        _backItemsDictionary.Clear();
        _isSwitchingLines = false;
    }


    private void OnFrontPlaceRemovedGood(Place place)
    {
        if (_isSwitchingLines == true)
            return;

        if (AreAllFrontPlacesEmpty())
        {
            SwitchLines();
        }
    }

    public int CountGoodsOfType(string name)
    {
        int count = 0;

        foreach (var place in _frontPlaces) 
        {
            if (place.IsFull && place.GetGood().Name == name)
            {
                count++;
            }
        }

        return count;
    }


    public bool AreAllFrontPlacesEmpty()
    {
        foreach (var place in _frontPlaces)
        {
            if (place.IsFull == true)
            {
                return false;
            }
        }

        return true;
    }

    private void OnDestroy()
    {
        foreach (var place in _frontPlaces)
        {
            place.RemovedGood -= OnFrontPlaceRemovedGood;
            _itemDestroyer.DestroyingFinished -= place.RemoveGood;
        }

        _itemDestroyer.DestroyingFinished -= SwitchLines;
    }
}