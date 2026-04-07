using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct Musictrack
{
    public string trackName;
    public AudioClip clip;
}

public class MusicTracks : MonoBehaviour
{
    public Musictrack[] tracks;

    public AudioClip GetClipFromName(string trackName)
    {
        foreach (var track in tracks)
        {
            if (track.trackName == trackName)
            {
                return track.clip;
            }
        }

        return null;
    }
}
