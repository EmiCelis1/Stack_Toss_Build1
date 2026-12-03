using UnityEngine;
using Dino.Utility.Audio;

public class SceneMusic : MonoBehaviour
{
    private static SceneMusic _instance;

    [SerializeField] private AudioManagerData _data;
    [SerializeField] private string _musicName = "MenuMusic";

    private AudioSource _source;

    private void Awake()
    {
        if (_instance != null)
        {
            // Ya existe un reproductor persistente: le pasamos la nueva pista y nos destruimos
            _instance.ChangeMusic(_data, _musicName);
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        _source = gameObject.AddComponent<AudioSource>();
        _source.playOnAwake = false;
        _source.loop = true;

        ChangeMusic(_data, _musicName);
    }

    private void ChangeMusic(AudioManagerData data, string musicName)
    {
        var d = data.GetAudioData(musicName);
        if (d == null || d.clip == null)
        {
            Debug.LogWarning($"Audio '{musicName}' no encontrado o sin clip");
            return;
        }

        // Si ya suena esta misma pista, no la reinicia
        if (_source.isPlaying && _source.clip == d.clip) return;

        _source.outputAudioMixerGroup = data.MusicAudioMixerGroup;
        _source.clip = d.clip;
        _source.volume = d.volume;
        _source.pitch = d.pitch;
        _source.Play();
    }
}