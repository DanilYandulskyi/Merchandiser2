using UnityEngine;

public class ParticlePlayer : MonoBehaviour
{
    [SerializeField] private ParticleSystem[] _particleSystems;

    public void PlayParticles()
    {
        foreach (var particleSystem in _particleSystems)
        {
            particleSystem.Play();
        }
    }
}
