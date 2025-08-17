using UnityEngine;

[RequireComponent(typeof(DecorationMover))]
public class CloudsDecorations : MonoBehaviour
{
    [SerializeField] private PatrolPoint _patrolPoint;

    private DecorationMover _mover;

    private void Awake()
    {
        _mover = GetComponent<DecorationMover>();
    }

    private void Update()
    {
        _mover.HorizontalMove(Vector2.right);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PatrolPoint patrolPoint))
        {
            if (_patrolPoint == patrolPoint)
            {
                _mover.ReturnToStartPosition();
            }
        }
    }
}
