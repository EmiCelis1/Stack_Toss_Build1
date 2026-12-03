using UnityEngine;
using UnityEngine.UI;
using Dino.Utility.Audio;

[RequireComponent(typeof(Button))]
public class ButtonSFX : MonoBehaviour
{
    [SerializeField] private string _soundName = "Click";

    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(PlaySfx);
    }

    private void OnDestroy()
    {
        _button.onClick.RemoveListener(PlaySfx);
    }

    private void PlaySfx()
    {
        if (AudioManager.Instance == null) return;
        AudioManager.Instance.PlaySound(_soundName);
    }
}