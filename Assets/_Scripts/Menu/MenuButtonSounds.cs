using UnityEngine;

public class MenuButtonSounds : MonoBehaviour
{
    public void PlayHoverSound() => SoundSpawner.SpawnSound(transform.position, null, Sfx.MenuHover, 0, 0, 1f);

    public void PlaySelectSound() => SoundSpawner.SpawnSound(transform.position, null, Sfx.MenuSelect, 0, 0, 1f);
}
