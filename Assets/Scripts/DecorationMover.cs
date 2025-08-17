using System.Collections;
using UnityEngine;

public class DecorationMover : MonoBehaviour
{
    [SerializeField] private float _initialSpeed = 2f;  
    
    private float _currentSpeed;      
    private float _amplitude = 1f;  
    private float _frequency = 2f;  

    private Vector3 _startPostion;
    private float _xDirection = 1;

    private void Start()
    {
        _currentSpeed = _initialSpeed;
        _startPostion = transform.position;
    }

    public void RefreshPosition()
    {
        _startPostion = transform.position;
    }

    public void ChangeDirection()
    {
        StartCoroutine(Stop());
        _xDirection = -_xDirection;
    }

    public void SinMove()
    {
        float x = transform.position.x + _xDirection * (_currentSpeed * Time.deltaTime);
        float y = _startPostion.y + Mathf.Sin(Time.time * _frequency) * _amplitude;
        transform.position = new Vector3(x, y, transform.position.z);
    }

    public void HorizontalMove(Vector2 direction)
    {
        transform.Translate(direction.normalized * _currentSpeed * Time.deltaTime);
    }

    private IEnumerator Stop()
    {
        _currentSpeed = 0;
        yield return new WaitForSeconds(Random.Range(3, 6));

        _currentSpeed = _initialSpeed;
    }

    public void ReturnToStartPosition()
    {
        transform.position = _startPostion;
    }
}
