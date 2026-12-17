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

    public EventReference ellenDeathAudio;
    public EventReference respawnAudio;

    private EventInstance meleeInstance;

    public void MeleeAttackPlay(int comboValue, GameObject meleeObj)
    {
        meleeInstance = RuntimeManager.CreateInstance(attackMeleeAudio);
        RuntimeManager.AttachInstanceToGameObject(meleeInstance, meleeObj);

        meleeInstance.setParameterByName("ComboValue", comboValue);

        meleeInstance.start();

        meleeInstance.release();
        meleeInstance.clearHandle();
        //Debug.Log("Play Melee Combo: " + comboValue);
        
    }
    
    public void TakeDamagePlay(GameObject gameObject)
    {
        RuntimeManager.PlayOneShotAttached(takeDamageAudio, gameObject);
    }
    
    public void FootstepAudioPlay(GameObject footObj)
    {
        RaycastHit hit;
        if (Physics.Raycast(footObj.transform.position, Vector3.down, out hit, 1f))
        {
            Debug.Log("Footstep on: " + hit.collider.tag);
            Debug.DrawRay(footObj.transform.position, Vector3.down*1, Color.green, 1f);

            EventInstance eventInstance = RuntimeManager.CreateInstance(footstepAudio);
            RuntimeManager.AttachInstanceToGameObject(eventInstance, footObj);
            switch (hit.collider.tag)
            {
                case "Grass":
                    eventInstance.setParameterByName("Surface", 0f);
                    break;
                case "Dirt":
                    eventInstance.setParameterByName("Surface", 1f);
                    break;
                case "Metal":
                    eventInstance.setParameterByName("Surface", 2f);
                    break;
                default:
                    eventInstance.setParameterByName("Surface", 0f);
                    break;
            }

            eventInstance.start();
            eventInstance.release();
        }
        else
        {
            Debug.Log("No hit...");
            Debug.DrawRay(footObj.transform.position, Vector3.down*1, Color.red, 5f);
        }
    }
    
    public void JumpPlay(GameObject gameObject)
    {
        RuntimeManager.PlayOneShotAttached(jumpAudio, gameObject);
    }
    
    public void LandPlay(GameObject gameObject)
    {
        RuntimeManager.PlayOneShotAttached(landAudio, gameObject);
    }
    
    public void DeathPlay(GameObject gameObject)
    {
        RuntimeManager.PlayOneShotAttached(ellenDeathAudio, gameObject);
    }
    
    public void RespawnPlay()
    {
        RuntimeManager.PlayOneShot(respawnAudio);
    }
}
