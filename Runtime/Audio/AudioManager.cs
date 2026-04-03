using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework
{
    public class AudioManager : SingletonBehaviour<AudioManager>
    {
        private AudioSource musicAudioSource;
        private AudioSource soundAudioSource;

        private List<AudioMono> audioSourceBehaviours;

        public float musicVolume = 0.5f;
        public float soundVolume = 1f;

        protected override void Init()
        {
            audioSourceBehaviours = new List<AudioMono>();

            musicAudioSource = new GameObject("musicAudioSource").AddComponent<AudioSource>();
            musicAudioSource.transform.SetParent(transform);
            SetBgCom(musicAudioSource);

            soundAudioSource = new GameObject("soundAudioSource").AddComponent<AudioSource>();
            soundAudioSource.transform.SetParent(transform);
            SetSoundCom(soundAudioSource);
        }

        private void SetBgCom(AudioSource audioSource)
        {
            audioSource.loop = true;
            audioSource.rolloffMode = AudioRolloffMode.Linear;
            audioSource.volume = musicVolume;
        }

        private void SetSoundCom(AudioSource audioSource)
        {
            audioSource.loop = false;
            audioSource.playOnAwake = false;
            audioSource.rolloffMode = AudioRolloffMode.Linear;
            audioSource.volume = musicVolume;
        }

        /// <summary>
        /// 切换背景音乐
        /// </summary>
        public void ChangeBg(AudioClip clip)
        {
            if (clip == null)
                return;
            if (musicAudioSource.clip != clip)
            {
                musicAudioSource.clip = clip;
                musicAudioSource.Play();
            }
        }

        public void StopBg()
        {
            musicAudioSource.clip = null;
            musicAudioSource.Stop();
        }

        public void PauseBg()
        {
            musicAudioSource.Pause();
        }

        public void UnPauseBg()
        {
            musicAudioSource.UnPause();
        }

        /// <summary>
        /// 播放音效
        /// </summary>
        public void PlaySound(AudioClip clip, bool isShot = true)
        {
            if (clip == null)
                return;
            if (isShot)
                soundAudioSource.PlayOneShot(clip);
            else
            {
                soundAudioSource.clip = clip;
                soundAudioSource.Play();
            }
        }

        public void StopSound()
        {
            soundAudioSource.clip = null;
            soundAudioSource.Stop();
        }

        public void PauseSound()
        {
            soundAudioSource.Pause();
        }

        public void UnPauseSound()
        {
            soundAudioSource.UnPause();
        }

        //设置音乐音量
        public void SetMusicVolume(float v)
        {
            musicVolume = v;
            musicAudioSource.volume = musicVolume;

            foreach (var asb in audioSourceBehaviours)
            {
                if (asb && asb.isBackgroubdMusic)
                    asb.SetVolume(v);
            }
        }

        //设置音效音量
        public void SetSoundVolume(float v)
        {
            soundVolume = v;
            soundAudioSource.volume = soundVolume;

            foreach (var asb in audioSourceBehaviours)
            {
                if (asb && !asb.isBackgroubdMusic)
                    asb.SetVolume(v);
            }
        }

        public void AddAudioSource(AudioMono sourceBehaviour)
        {
            if (audioSourceBehaviours.Contains(sourceBehaviour)) return;
            audioSourceBehaviours.Add(sourceBehaviour);
            sourceBehaviour.SetVolume(sourceBehaviour.isBackgroubdMusic ? musicVolume : soundVolume);
        }

        public void RemoveAudioSource(AudioMono sourceBehaviour)
        {
            audioSourceBehaviours?.Remove(sourceBehaviour);
        }

        public AudioMono CreateAudioSource(bool isBackground, Transform parent = null)
        {
            GameObject obj = new("AudioBehaviour");
            var ab = obj.AddComponent<AudioMono>();
            if (!parent) parent = transform;
            obj.transform.SetParent(parent);
            AudioSource audioSource = obj.GetComponent<AudioSource>();
            ab.audioSource = audioSource;
            if (isBackground) SetBgCom(audioSource);
            else SetSoundCom(audioSource);
            return ab;

        }
    }
}
