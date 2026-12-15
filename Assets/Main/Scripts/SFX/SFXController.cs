using System.Collections.Generic;
using UnityEngine;

public enum SFX
{
    gun,
    bulletImpact,
    footstep,
    sBackground,
    sBuzz,
    dAmbience,
    dHorrorAmbience,
    dWater,
    dCrickets
}

public class SFXController : MonoBehaviour
{
    [SerializeField] private Dictionary<SFX, List<AudioClip>> sounds = new();

    public AudioClip GetAudioClip(SFX id)
    {
        List<AudioClip> sfxList = sounds[id];

        return sfxList[Random.Range(0, sfxList.Count)];
    }
}
