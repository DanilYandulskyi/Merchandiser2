using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class Level : MonoBehaviour
{
    [SerializeField] private List<Platform> _platform;
    [SerializeField] private List<Good> _goods;
    [SerializeField] private Image _levelCompleteImage;
    [SerializeField] private Image _levelFailedImage;
    [SerializeField] private PlacementHint _hint;
    [SerializeField] private HintButton _button;

    [SerializeField] private LayerMask _flowerLayerMask;
    [SerializeField] private float _scanRadius = 5000f;
    [SerializeField] private float _lastInteractedTime = 0;
    [SerializeField] private float _timeToShowHint = 5f;

    private void OnEnable()
    {
        foreach (var good in _goods)
        {
            _button.HintClicked += ShowHint;
            good.Initialize();
            good.MovedToAnotherShelf += RefeshTime;
        }

        foreach (var platform in _platform)
        {
            if (platform.TryGetComponent(out GoodDestroyer goodDestroyer))
            {
                goodDestroyer.DestroyingFinished += ScanForGoods;
            }

            platform.Initialize();
        }
    }

    private void Update()
    {
        _lastInteractedTime += Time.deltaTime;

        if (_hint.IsActive == false && _lastInteractedTime >= _timeToShowHint)
        {
            ShowHintForGood();
            _lastInteractedTime = 0;
        }
    }

    private void OnDisable()
    {
        foreach (var platform in _platform)
        {
            if (platform != null && platform.TryGetComponent(out GoodDestroyer goodDestroyer))
            {
                goodDestroyer.DestroyingFinished -= ScanForGoods;
            }
        }

        foreach (var good in _goods)
        {
            good.MovedToAnotherShelf -= RefeshTime;
        }
    }

    private void RefeshTime()
    {
        _lastInteractedTime = 0;
    }

    private void ShowHint()
    {
        _hint.AnalyzeTargetGood();
    }

    private void ScanForGoods()
    {
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(Vector3.zero, _scanRadius, _flowerLayerMask);
        if (hitColliders.Length == 0)
        {
        }
    }

    private void ShowHintForGood()
    {
        List<Good> enabledGoods = new List<Good>();
        foreach (var good in _goods)
        {
            if (good != null && good.IsEnabled)
                enabledGoods.Add(good);
        }

        if (enabledGoods.Count == 0)
            return;

        Good targetGood = enabledGoods[0];

        foreach (var platform in _platform)
        {
            if (platform.TryGetPlace(out Place place))
            {
                if (place.FlowersType == targetGood.Type && platform.AbleToAdd(place, targetGood))
                {
                    return;
                }
            }
        }
    }
}
