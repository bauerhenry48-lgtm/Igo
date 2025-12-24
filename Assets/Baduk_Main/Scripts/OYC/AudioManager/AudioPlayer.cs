using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace OYC.Audio
{
    [RequireComponent(typeof(AudioSource))]
    public class AudioPlayer : MonoBehaviour
    {
        public OYC.CustomAsset.AudioItem[] sounds;
        public bool isPlayWhenStart = false;
        public static void PlaySound(string assetname,int index)
        {
            AudioPlayer[] audioPlayers = GameObject.FindObjectsByType<AudioPlayer>(FindObjectsSortMode.None);
            foreach(AudioPlayer source in audioPlayers)
            {
                foreach(OYC.CustomAsset.AudioItem sound in source.sounds)
                {
                    if(sound.name == assetname)
                    {
                        sound.Play(source.GetComponent<AudioSource>(), index);
                        return;
                    }
                }
            }
        }
        public static void PlaySound(string assetname)
        {
            AudioPlayer[] audioPlayers = GameObject.FindObjectsByType<AudioPlayer>(FindObjectsSortMode.None);
            foreach (AudioPlayer source in audioPlayers)
            {
                foreach (OYC.CustomAsset.AudioItem sound in source.sounds)
                {
                    if (sound.name == assetname)
                    {
                        sound.Play(source.GetComponent<AudioSource>());
                        return;
                    }
                }
            }
        }
        private void Start()
        {
            if (isPlayWhenStart)
            {
                AudioPlayer[] audioPlayers = GameObject.FindObjectsByType<AudioPlayer>(FindObjectsSortMode.None);
                foreach (AudioPlayer source in audioPlayers)
                {
                    foreach (OYC.CustomAsset.AudioItem sound in source.sounds)
                    {
                        if (sound.isOneShot == false)
                        {
                            sound.Play(source.GetComponent<AudioSource>());
                            return;
                        }
                    }
                }
            }
        }
    }
}