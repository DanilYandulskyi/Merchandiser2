using System;
using System.Collections.Generic;
using UnityEngine;
using DialogueEditor;

[RequireComponent(typeof(FlowerMover))]
public class Good : MonoBehaviour, IMoveable, InteractableWithHint
{
    [SerializeField] private string _name = "Item";
    [SerializeField] private CapsuleCollider _collider;
    [SerializeField] private Camera _camera;
    [SerializeField] private SkinnedMeshRenderer _renderer;
    [SerializeField] private GoodAnimator _goodAnimator;
    [SerializeField] private Material _disabledMaterial;
    [SerializeField] private Material _enabledMaterial;
    [SerializeField] private FlowerType _type;
    [SerializeField] private PlacementHint _hint;
    [SerializeField] private bool _dragging = false;

    private Vector3 _offset;
    private FlowerMover _mover;
    private Vector3 _currentShelfPosition;
    private bool _isEnabled = true;

    public event Action MovedToAnotherShelf;

    public bool MovementFinished { get; private set; }
    public string Name => _name;
    public FlowerType Type => _type;
    public bool IsEnabled => _isEnabled;
    public bool IsDragging => _dragging;

    public Transform Transform => transform;

    public void Initialize()
    {
        _camera = Camera.main;
        _mover = GetComponent<FlowerMover>();
        _goodAnimator = GetComponent<GoodAnimator>();
        _collider = GetComponent<CapsuleCollider>();
    }

    private void OnMouseDown()
    {
        _offset = transform.position - GetMouseWorldPosition();
    }

    private void OnMouseDrag()
    {
        _dragging = true;

        transform.position = GetMouseWorldPosition() + _offset;
        Place nearestPlace = null;
        Collider[] colliders = Physics.OverlapSphere(transform.position, 123123f);

        foreach (var collider in colliders)
        {
            if (collider.gameObject.TryGetComponent(out Platform shelf))
            {
                if (shelf.TryGetPlace(out Place place))
                {
                    if (shelf.AbleToAdd(place, this))
                    {
                        if (place.FlowersType == _type)
                        {
                            nearestPlace = place; break;
                        }
                    }
                }
            }
        }

        if (nearestPlace != null)
            _hint.AnalyzeMostFrequentGood();
        else _hint.HideHint(); 
    }


    private void Update()
    {
        if (Time.deltaTime == 0 || ConversationManager.Instance.IsConversationActive)
            _collider.enabled = false;
        else if (Time.deltaTime != 0 && _isEnabled && !ConversationManager.Instance.IsConversationActive)
            _collider.enabled = true;
    }

    private void OnMouseUp()
    {
        _dragging = false;

        _hint.HideHint();

        Collider[] colliders = Physics.OverlapSphere(transform.position, 1f);

        foreach (var collider in colliders)
        {
            if (collider.gameObject.TryGetComponent(out Platform shelf))
            {
                if (shelf.TryGetPlace(out Place place))
                {
                    if (place.FlowersType == _type && shelf.AbleToAdd(place, this))
                    {
                        if (shelf.TryAdd(this, place))
                        {
                            MovedToAnotherShelf?.Invoke();
                            _currentShelfPosition = transform.position;
                            MovedToAnotherShelf += place.RemoveGood;
                            return;
                        }
                    }
                }
            }
        }

        transform.position = _currentShelfPosition;
    }

    public void FinishMovement()
    {
        MovementFinished = true;
    }

    public void SetPosition()
    {
        _currentShelfPosition = transform.position;
    }

    private Vector3 GetMouseWorldPosition()
    {
        Vector3 mouseScreenPosition = Input.mousePosition;
        mouseScreenPosition.z = Mathf.Abs(_camera.WorldToScreenPoint(transform.position).z);
        Vector3 worldPosition = _camera.ScreenToWorldPoint(mouseScreenPosition);
        worldPosition.z = transform.position.z;
        return worldPosition;
    }

    public void Enable()
    {
        List<Material> materials = new List<Material> { _enabledMaterial };
        _renderer.SetMaterials(materials);
        _isEnabled = true;
        _collider.enabled = true;
    }

    public void MoveToCentre()
    {
        _mover.StartMovingToZeroX(this);
    }

    public void Disable()
    {
        List<Material> materials = new List<Material> { _disabledMaterial };
        _isEnabled = false;
        _collider.enabled = false;
        _renderer.SetMaterials(materials);
    }

    private void OnDestroy()
    {
        MovedToAnotherShelf?.Invoke();
    }
}

public interface IMoveable
{
    void FinishMovement();
}

public enum FlowerType
{
    Flower,
    Vase
}
