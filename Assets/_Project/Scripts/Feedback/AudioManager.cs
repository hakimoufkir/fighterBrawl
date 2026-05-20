using System;
using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioData[] m_backgroundMusicList;

    public AudioData[] m_sfxList;

    public static bool isMasterVolumeOn = true;

    [SerializeField]
    private AudioData m_currentMusic;

    [SerializeField]
    private AudioData m_prevMusic;

    private void Awake()
    {
        SetUpAudioArray(m_backgroundMusicList);

        SetUpAudioArray(m_sfxList);

        ClearCurrentPrevMusic();
    }

    private void SetUpAudioArray(AudioData[] audioDataList)
    {
        foreach (AudioData data in audioDataList)
        {
            GameObject child = new GameObject(data.m_name);
            child.transform.parent = transform;

            AudioSource audioSource = child.AddComponent<AudioSource>();

            data.m_object = child;
            data.m_audioSource = audioSource;
            data.m_audioSource.clip = data.m_audioClip;
            data.m_audioSource.volume = data.m_volume;
            data.m_audioSource.pitch = data.m_pitch;
            data.m_audioSource.loop = data.m_looping;
            data.m_audioSource.spatialBlend = data.m_spatial_blend;
            data.m_audioSource.playOnAwake = data.m_play_on_awake;
        }
    }

    private void ClearCurrentPrevMusic()
    {
        m_currentMusic = null;
        m_prevMusic = m_currentMusic;
    }

    public void PlayMusic(string musicName)
    {
        if (!isMasterVolumeOn)
            return;

        AudioData data = Array.Find(m_backgroundMusicList, bgm => bgm.m_name == musicName);
        if (data == null)
        {
            Debug.LogError($"Didn't find music: {musicName}");
            return;
        }

        m_prevMusic = m_currentMusic;
        m_currentMusic = data;
        PlayNextMusicTrack();
    }

    public void PlayMusic(int musicId)
    {
        if (!isMasterVolumeOn)
            return;

        if (musicId >= 0 && musicId < m_backgroundMusicList.Length)
        {
            m_prevMusic = m_currentMusic;
            m_currentMusic = m_backgroundMusicList[musicId];

            PlayNextMusicTrack();
            return;
        }

        Debug.LogError($"Didn't find music id: {musicId}");
    }

    private void PlayNextMusicTrack()
    {
        if (m_currentMusic == null || m_currentMusic.m_audioSource == null)
            return;

        m_currentMusic.m_audioSource.Play();
        if (!m_currentMusic.m_fade && m_prevMusic != null && m_prevMusic.m_audioSource != null)
        {
            m_prevMusic.m_audioSource.Stop();
        }
        if (m_currentMusic.m_fade)
        {
            StartCoroutine(FadeIn(m_currentMusic));
            if (m_prevMusic != null && m_prevMusic.m_audioSource != null)
            {
                StartCoroutine(FadeOut(m_prevMusic));
            }
        }
    }

    public void PlaySFX(string soundName)
    {
        if (!isMasterVolumeOn)
            return;

        AudioData data = Array.Find(m_sfxList, sfx => sfx.m_name == soundName);
        if (data == null)
        {
            Debug.LogError($"Didn't find sound: {soundName}");
            return;
        }

        if (data.m_randomPitch)
        {
            data.m_audioSource.pitch = UnityEngine.Random.Range(data.m_startPitch, data.m_endPitch);
        }
        data.m_audioSource.Play();
    }

    public void PlaySFX(int soundId)
    {
        if (!isMasterVolumeOn)
            return;

        if (soundId >= 0 && soundId < m_sfxList.Length)
        {
            m_sfxList[soundId].m_audioSource.Play();
            return;
        }

        Debug.LogError($"Didn't find sound id: {soundId}");
    }

    private IEnumerator FadeIn(AudioData _audioData)
    {
        _audioData.m_audioSource.volume = 0;
        float t_volume = _audioData.m_audioSource.volume;

        while (_audioData.m_audioSource.volume < _audioData.m_volume)
        {
            t_volume += _audioData.m_fadeInSpeed;
            _audioData.m_audioSource.volume = t_volume;
            yield return new WaitForSeconds(0.1f);
        }
    }

    private IEnumerator FadeOut(AudioData _audioData)
    {
        float t_volume = _audioData.m_audioSource.volume;

        while (_audioData.m_audioSource.volume > 0)
        {
            t_volume -= _audioData.m_fadeOutSpeed;
            _audioData.m_audioSource.volume = t_volume;
            yield return new WaitForSeconds(0.1f);
        }
        if (_audioData.m_audioSource.volume == 0)
        {
            _audioData.m_audioSource.Stop();
            _audioData.m_audioSource.volume = _audioData.m_volume;
        }
    }
}
