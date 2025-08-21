using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class Level : MonoBehaviour
{
    private const string SpawnTrigger = "Spawn";

    [SerializeField] private List<Platform> _shelfs;
    [SerializeField] private List<Item> _goods;
    [SerializeField] private Image _levelCompleteImage;
    [SerializeField] private Image _levelFailedImage;
    [SerializeField] private PointCounter _pointCounter;

    [SerializeField] private LayerMask _goodLayerMask;
    [SerializeField] private float _scanRadius = 5000f;
    [SerializeField] private Vector3 _scanCenter = Vector3.zero;

    [SerializeField] private StarCounter _starCounter; 

    private void OnEnable()
    {
        foreach (var good in _goods)
        {
            good.Initialize();
        }

        foreach (var shelf in _shelfs)
        {
            if (shelf.TryGetComponent(out ItemDestroyer goodDestroyer))
            {
                goodDestroyer.DestroyingFinished += _pointCounter.AddPoints;
                goodDestroyer.DestroyingFinished += ScanForGoods;
            }

            shelf.Initialize();
        }
    }

    private void OnDisable()
    {
        foreach (var shelf in _shelfs)
        {
            if (shelf != null)
            {
                if (shelf.TryGetComponent(out ItemDestroyer goodDestroyer))
                {
                    goodDestroyer.DestroyingFinished -= _pointCounter.AddPoints;
                    goodDestroyer.DestroyingFinished -= ScanForGoods;
                }
            }
        }
    }

    private void ScanForGoods()
    {
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(_scanCenter, _scanRadius, _goodLayerMask);

        if (hitColliders.Length == 0)
        {
            if (CheckThreeStars() == false)
            {
                _levelFailedImage.gameObject.SetActive(true);

                _levelFailedImage.gameObject.TryGetComponent(out Animator animator);

                animator.SetTrigger(SpawnTrigger);
            }
        }
    }

    private bool CheckThreeStars()
    {
        if (_starCounter.CurrentStars >= 3)
        {
            _levelCompleteImage.gameObject.SetActive(true);

            _levelCompleteImage.gameObject.TryGetComponent(out Animator animator);

            animator.SetTrigger(SpawnTrigger);

            return true;
        }

        return false;
    }
}