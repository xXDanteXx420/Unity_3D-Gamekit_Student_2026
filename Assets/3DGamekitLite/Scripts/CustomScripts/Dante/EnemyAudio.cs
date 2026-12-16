using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class EnemyAudio : MonoBehaviour
{
    public EnemyAudioData enemyAudioData;
    
    private EventInstance punchInstance;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PunchAttackPlay(GameObject meleeObj)
    {
        punchInstance = RuntimeManager.CreateInstance(enemyAudioData.punchAudio);
        RuntimeManager.AttachInstanceToGameObject(punchInstance, meleeObj);

        punchInstance.start();
        
        punchInstance.release();
        punchInstance.clearHandle();
    }
}
