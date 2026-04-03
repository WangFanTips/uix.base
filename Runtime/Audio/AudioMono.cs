using UnityEngine;

namespace GameFramework
{
    [RequireComponent(typeof(AudioSource))]
    public class AudioMono : MonoBehaviour
    {
        public AudioSource audioSource;
        public bool isBackgroubdMusic = false;

        public void Start()
        {
            if (!audioSource) audioSource = GetComponent<AudioSource>();
            AudioManager.Instance.AddAudioSource(this);
        }

        private void OnDestroy()
        {
            AudioManager.Instance.RemoveAudioSource(this);
        }

        public void SetLoop(bool loop)
        {
            audioSource.loop = loop;
        }

        //设置音乐音量
        public void SetVolume(float v)
        {
            if (!audioSource) return;
            audioSource.volume = v;
        }

        public void Play(AudioClip clip)
        {
            if (!audioSource) return;
            audioSource.clip = clip;
            Play();
        }

        public void Play(AudioClip clip,bool loop)
        {
            if (!audioSource) return;
            SetLoop(loop);
            Play(clip);
        }


        public void Play()
        {
            if (!audioSource) return;
            audioSource.Play();
        }

        public void Pause()
        {
            if (!audioSource) return;
            audioSource.Pause();
        }

        public void UnPause()
        {
            if (!audioSource) return;
            audioSource.UnPause();
        }

        public void SetClip(AudioClip clip)
        {
            if (!audioSource) return;
            audioSource.clip = clip;
            Play();
        }

        public void Stop()
        {
            if (!audioSource) return;
            audioSource.Stop();
        }
    }
}
