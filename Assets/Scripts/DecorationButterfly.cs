using UnityEngine;

[RequireComponent(typeof(DecorationMover))]
public class DecorationButterfly : MonoBehaviour
{
    [SerializeField] private DecorationMover _mover;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Transform _minimalPosition, _maximalPosition;

    private void Awake()
    {
        _mover = GetComponent<DecorationMover>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        _mover.SinMove();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PatrolPoint patrolPoint))
        {
            _spriteRenderer.flipX = !_spriteRenderer.flipX;
            transform.position = new Vector3(transform.position.x, 
              Random.Range(_minimalPosition.position.y, _maximalPosition.position.y));
            _mover.ChangeDirection();
            _mover.RefreshPosition();
        }
    }
}
