using UnityEngine;

namespace GameFramework
{
    public class ParticleCom : MonoBehaviour
    {
        [SerializeField] int orderLayer = 0;
        private ParticleSystem[] particles;

        public void Play()
        {
            if (particles == null)
            {
                particles = transform.GetComponentsInChildren<ParticleSystem>();
                for (int i = 0; i < particles.Length; i++)
                {
                    var renderer = particles[i].GetComponent<Renderer>();
                    if (renderer != null)
                    {
                        renderer.sortingOrder = orderLayer;
                    }

                }
            }
            for (int i = 0; i < particles.Length; i++)
            {
                var particle = particles[i];
                particle.Play();
            }
        }
    }
}
