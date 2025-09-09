using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlacementHint : MonoBehaviour
{
    [SerializeField] private List<Platform> _platform;
    [SerializeField] private List<Good> _goods;
    [SerializeField] private TextMeshProUGUI _textForGood;
    [SerializeField] private TextMeshProUGUI _textForPlace;
    [SerializeField] private Animator _textForGoodAnimator;
    [SerializeField] private Animator _textForPlaceAnimator;

    private GameObject _currentHint;
    private InteractableWithHint _currentObject;

    public bool IsActive => _currentHint != null;

    public void AnalyzeMostFrequentGood()
    {
        if (_goods.Count == 0)
            return;

        Good targetGood = _goods.Find(good => good.IsDragging);
        if (targetGood == null)
            return;

        Platform bestPlatform = null;
        Platform emptyPlatform = null;

        int maxCount = 0;

        foreach (var platform in _platform)
        {
            if (platform.TryGetPlace(out Place place) == false)
                continue;

            int count = platform.CountGoodsOfType(targetGood.Name);

            if (platform.AbleToAdd(place, targetGood) && count > maxCount)
            {
                maxCount = count;
                bestPlatform = platform;
            }

            if (platform.AreAllFrontPlacesEmpty())
            {
                emptyPlatform = platform;
            }
        }

        if (bestPlatform != null && bestPlatform.TryGetPlace(out Place targetPlace))
        {
            ShowHint(targetPlace, 1);
        }
        else if (bestPlatform == null && emptyPlatform.TryGetPlace(out Place _targetPlace))
        {
            ShowHint(_targetPlace, 1);
        }
    }

    public void AnalyzeTargetGood()
    {
        Good targetGood = null;

        foreach (var platform in _platform)
        {
            foreach (var frontPlace in platform.FrontPlaces)
            {
                if (frontPlace.HasGood == false)
                    continue;

                Good good = frontPlace.GetGood();
                int countOnFront = platform.CountGoodsOfType(good.Name);

                if (countOnFront == 1 && platform.HasBackItems())
                {
                    targetGood = good;
                    break;
                }
            }

            if (targetGood != null)
                break;
        }

        if (targetGood == null)
        {
            int maxCount = -1;

            foreach (var platform in _platform)
            {
                foreach (var frontPlace in platform.FrontPlaces)
                {
                    if (frontPlace.HasGood == false)
                        continue;

                    Good good = frontPlace.GetGood();
                    int count = platform.CountGoodsOfType(good.Name);

                    if (count == 1)
                    {
                        targetGood = good;

                        break;
                    }

                    if (count > maxCount)
                    {
                        maxCount = count;
                        targetGood = good;
                    }
                }
            }
        }

        if (targetGood == null)
        {
            foreach (var platform in _platform)
            {
                foreach (var frontPlace in platform.FrontPlaces)
                {
                    if (frontPlace.HasGood == false)
                        continue;

                    Good good = frontPlace.GetGood();

                    if (good.IsEnabled)
                    {
                        targetGood = good;
                        break;
                    }
                }

                if (targetGood != null)
                    break;
            }
        }

        if (targetGood != null)
            ShowHint(targetGood, 2);
    }

    public void ShowHint(InteractableWithHint @object, float yOffset)
    {
        if (@object == null)
            return;

        if (@object is Good)
        {
            _textForGood.gameObject.SetActive(true);
            _textForGoodAnimator.Play("Spawn");
        }
        else
        {
            _textForPlace.gameObject.SetActive(true);
            _textForPlaceAnimator.Play("Spawn");
        }

        if (_currentObject == @object)
            return;

        HideHint();

        _currentObject = @object;
        _currentHint = Instantiate(
            gameObject,
            @object.Transform.position + Vector3.up * yOffset,
            gameObject.transform.rotation
        );
    }

    public void HideHint()
    {
        if (_currentHint != null)
        {
            _textForPlace.gameObject.SetActive(false);
            _textForGood.gameObject.SetActive(false);
            Destroy(_currentHint);
            _currentHint = null;
        }

        _currentObject = null;
    }
}

public interface InteractableWithHint
{
    Transform Transform { get; }
}
