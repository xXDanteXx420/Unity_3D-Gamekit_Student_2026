using UnityEngine;
using FMOD.Studio;
using FMODUnity;

[CreateAssetMenu(fileName = "CharacterAudioData", menuName = "Scriptable Objects/CharacterAudioData")]
public class CharacterAudioData : ScriptableObject
{
    [Header("Movement sounds")] public EventReference footstepAudio;
    public EventReference jumpAudio;
    public EventReference landAudio;

    [Header("Attack sounds")] 
    public EventReference attackMeleeAudio;
    public EventReference attackRangedAudio;

    [Header("Damage & Respawn sounds")] 
    public EventReference takeDamageAudio;
    public EventReference respawnAudio;

    public void MeleeAttackPlay()
    {
        Debug.Log("Play Melee!");
        
    }
    
    public void TakeDamagePlay(GameObject gameObject)
    {
        RuntimeManager.PlayOneShotAttached(takeDamageAudio, gameObject);
    }
    
    public void FootstepPlay(GameObject footObj, string tag)
    {
        
    }
    
    public void JumpPlay()
    {
        RuntimeManager.PlayOneShot(jumpAudio);
    }
    
    public void LandPlay()
    {
        RuntimeManager.PlayOneShot(landAudio);
    }
    
    public void RespawnPlay()
    {
        RuntimeManager.PlayOneShot(respawnAudio);
    }
}
