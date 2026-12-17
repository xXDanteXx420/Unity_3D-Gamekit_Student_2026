using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class EnemyAudio : MonoBehaviour
{
    public EnemyAudioData enemyAudioData;
    
    private EventInstance punchInstance;

    private EventInstance explosionInstance; 
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PunchAttackPlay(GameObject punchObj)
    {
        punchInstance = RuntimeManager.CreateInstance(enemyAudioData.punchAudio);
        RuntimeManager.AttachInstanceToGameObject(punchInstance, punchObj);

        punchInstance.start();
        
        punchInstance.release();
        punchInstance.clearHandle();
    }

    public void ExplosionPlay(GameObject explosionObj)
    {
        explosionInstance = RuntimeManager.CreateInstance(enemyAudioData.explosionAudio);
        RuntimeManager.AttachInstanceToGameObject(explosionInstance, explosionObj);

        explosionInstance.start();

        explosionInstance.release();
        explosionInstance.clearHandle();
        
    }

    public void FootstepPlay(Transform objectTransform)
    {
        RuntimeManager.PlayOneShot(enemyAudioData.granadierWalkAudio, objectTransform.position);
    }
    
    public void ShootPlay(Transform objectTransform)
    {
        RuntimeManager.PlayOneShot(enemyAudioData.grenadeAudio, objectTransform.position);
    }
    
    public void ShieldUpPlay(Transform objectTransform)
    {
        RuntimeManager.PlayOneShot(enemyAudioData.lightningAudio, objectTransform.position);
    }

    /*public void FootStepPlay(GameObject footObj)
    {
        RaycastHit hit;
        if (Physics.Raycast(footObj.transform.position, Vector3.down, out hit, 1f))
        {
            EventInstance eventInstance = RuntimeManager.CreateInstance(enemyAudioData.granadierWalkAudio);
            RuntimeManager.AttachInstanceToGameObject(eventInstance, footObj);
            
            eventInstance.start();
            eventInstance.release();
        }
        else
        {
            Debug.Log("No hit...");
            Debug.DrawRay(footObj.transform.position, Vector3.down*1, Color.red, 5f);
        }
    }*/
}
