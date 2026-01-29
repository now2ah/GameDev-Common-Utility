using UnityEngine;
using System.Collections.Generic;

namespace GDC.Utils
{
    public class SoundManager : MonoSingleton<SoundManager>
    {
        [Header("Audio Sources")]
        private AudioSource _bgmSource;
        private List<AudioSource> _sfxSources = new List<AudioSource>();

        [Header("Settings")]
        [Range(0f, 1f)] public float masterVolume = 1f;
        [Range(0f, 1f)] public float bgmVolume = 1f;
        [Range(0f, 1f)] public float sfxVolume = 1f;
        [Range(1, 5)] public int channels = 5;

        protected override void Awake()
        {
            base.Awake();
            InitSources();
        }

        private void InitSources()
        {
            // BGM Source 설정
            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.loop = true;
            _bgmSource.playOnAwake = false;

            // SFX Source 풀링 (기본 5개 생성)
            for (int i = 0; i < channels; i++)
            {
                AddSFXSource();
            }
        }

        private AudioSource AddSFXSource()
        {
            AudioSource newSource = gameObject.AddComponent<AudioSource>();
            newSource.playOnAwake = false;
            _sfxSources.Add(newSource);
            return newSource;
        }

        // --- BGM 제어 ---
        public void PlayBGM(AudioClip clip)
        {
            if (_bgmSource.clip == clip) return;

            _bgmSource.clip = clip;
            _bgmSource.volume = masterVolume * bgmVolume;
            _bgmSource.Play();
        }

        public void StopBGM() => _bgmSource.Stop();

        // --- SFX 제어 ---
        public void PlaySFX(AudioClip clip, float volumeScale = 1f)
        {
            if (clip == null) return;

            // 재생 중이지 않은 Source 찾기
            AudioSource targetSource = _sfxSources.Find(s => !s.isPlaying);

            if (targetSource == null)
            {
                targetSource = AddSFXSource();
            }

            targetSource.volume = masterVolume * sfxVolume * volumeScale;
            targetSource.PlayOneShot(clip);
        }

        // --- 볼륨 조절 ---
        public void SetMasterVolume(float volume)
        {
            masterVolume = Mathf.Clamp01(volume);
            _bgmSource.volume = masterVolume * bgmVolume;
        }
    }
}