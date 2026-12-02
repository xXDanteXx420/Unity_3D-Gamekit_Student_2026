using UnityEngine;
using FMOD.Studio;
using FMODUnity;

[CreateAssetMenu(fileName = "CharacterAudioData", menuName = "Scriptable Objects/CharacterAudioData")]
public class CharacterAudioData : ScriptableObject
{
    [SerializeField]
    private EventReference attackMeleeAudio, takeDamageAudio, jumpAudio, landAudio, respawnAudio;

    [SerializeField] private EventInstance footstepAudio;

    public void AttackMeleePlay()
    {
        RuntimeManager.PlayOneShot(attackMeleeAudio);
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
