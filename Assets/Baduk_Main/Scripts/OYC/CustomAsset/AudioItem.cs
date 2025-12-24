using UnityEngine;
using System;
namespace OYC.CustomAsset
{
    //[CreateAssetMenu(menuName = "OYC/AudioEvent")]
    public class AudioItem : ScriptableObject
    {
        public AudioClip[] audios;
        [HideInInspector]
        public Vector2 volume = new Vector2(1f,1f);
        [HideInInspector]
        public Vector2 pictch = new Vector2(1f, 1f);
        public bool isOneShot = true;
        virtual public void Play(AudioSource target)
        {
            Play(target, UnityEngine.Random.Range(0, audios.Length * 3) % audios.Length);
        }
        virtual public void Play(AudioSource target,int index)
        {
            if (audios.Length == 0)
            {
                string errorMsg = "OYC_AudioItem({0})=> Target={1},audios.Length=0";
                errorMsg = string.Format(errorMsg, name, target.name);
                throw new Exception(errorMsg);
            }
            if (target.isPlaying) target.Stop();
            if (isOneShot == true)
            {
                target.PlayOneShot(audios[index], UnityEngine.Random.Range(volume.x, volume.y));
            }
            else
            {
                target.clip = audios[index];
                target.volume = UnityEngine.Random.Range(volume.x, volume.y);
                target.pitch = UnityEngine.Random.Range(pictch.x, pictch.y);
                target.Play();
            }
        }

    }
}