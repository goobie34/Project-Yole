//using FMOD;
//using FMOD.Studio;
//using FMODUnity;
//using UnityEngine;

//[RequireComponent (typeof(Collider))]
//public class MusicFadeOutZone : MonoBehaviour
//{
//    string triggerTag = "Player";
//    TagHandle tagHandle;
//    EventReference snapshotEvent;
//    EventInstance snapshotInstance;

//    //Using TagHandle instead of string for performance
//    //https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Component.CompareTag.html
//    private void Start()
//    {
//        if (MusicManager.Instance == null)
//            throw new System.Exception("MusicManager singleton instance cannot be found.");
//    }
//    private void OnEnable()
//    {
//        tagHandle = TagHandle.GetExistingTag(triggerTag);
//    }

//    private void OnTriggerEnter(Collider other)
//    {
//        if (!other.gameObject.CompareTag(tagHandle)) return;
//        GUID guid = AudioManager.GetGUID(MusicManager.Instance.CurrentMusic);
//        musicEvent = default;
//        musicEvent.Guid = guid;
//        MusicManager.Instance.StopMusic();
//    }

//    private void OnTriggerExit(Collider other)
//    {
//        if (!other.gameObject.CompareTag(tagHandle)) return;

//        MusicManager.Instance.ChangeMusic(musicEvent);
//    }

//    private void OnDestroy()
//    {
//        AudioManager.CleanUp(boatTravelInstance);
//    }
//}
