using UnityEngine;
using FMOD.Studio;
using FMODUnity;

[CreateAssetMenu(fileName = "EnemyAudioData", menuName = "Scriptable Objects/EnemyAudioData")]
public class EnemyAudioData : ScriptableObject
{
    [Header("Movement sounds")] public EventReference granadierWalkAudio;
    public EventReference spitchompWalkAudio;

    [Header("Grenadier Attack sounds")] public EventReference punchAudio;
    public EventReference grenadeAudio;
    public EventReference lightningAudio;
    public EventReference explosionAudio;

    [Header("Grenadier Damage & Death")] public EventReference grenadierDeathAudio;
    public EventReference damageAudio;
    
    [Header("Spitter & Chomper Attack sounds")]
    public EventReference biteAudio;

    public EventReference spitAudio;

    [Header("Spitter & Chomper death sound")]
    public EventReference deathAudio;

}
