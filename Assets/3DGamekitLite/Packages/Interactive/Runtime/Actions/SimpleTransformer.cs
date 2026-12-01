using UnityEngine;
using FMOD.Studio;
using FMODUnity;
    
namespace Gamekit3D.GameCommands
{
    public abstract class SimpleTransformer : GameCommandHandler
    {
        public enum LoopType
        {
            Once,
            PingPong,
            Repeat
        }

        public LoopType loopType;

        public float duration = 1;
        public AnimationCurve accelCurve;

        public bool activate = false;
        public SendGameCommand OnStartCommand, OnStopCommand;
        

        [Range(0, 1)]
        public float previewPosition;
        float time = 0f;
        float position = 0f;
        float direction = 1f;

        protected Platform m_Platform;
        private EventInstance eventInstance;
        public InteractableAudio interactablesAudio;

        private void Update()
        {
            if (interactablesAudio != null && Input.GetKeyDown(KeyCode.Alpha0))
            {
                eventInstance = interactablesAudio.DoorOpenPlay(eventInstance, gameObject);
            }    
            
            if (interactablesAudio != null && Input.GetKeyDown(KeyCode.Alpha1))
            {
                interactablesAudio.DoorClose(eventInstance);
            }
        }

        protected override void Awake()
        {
            base.Awake();

            m_Platform = GetComponentInChildren<Platform>();
        }

        public override void PerformInteraction()
        {
            activate = true;
            if (OnStartCommand != null) OnStartCommand.Send();
            Debug.Log(message:"door open!");
        }

        public void FixedUpdate()
        {
            if (activate)
            {
                time = time + (direction * Time.deltaTime / duration);
                switch (loopType)
                {
                    case LoopType.Once:
                        LoopOnce();
                        break;
                    case LoopType.PingPong:
                        LoopPingPong();
                        break;
                    case LoopType.Repeat:
                        LoopRepeat();
                        break;
                }
                PerformTransform(position);
            }
        }

        public virtual void PerformTransform(float position)
        {

        }

        void LoopPingPong()
        {
            position = Mathf.PingPong(time, 1f);
        }

        void LoopRepeat()
        {
            position = Mathf.Repeat(time, 1f);
        }

        void LoopOnce()
        {
            position = Mathf.Clamp01(time);
            if (position >= 1)
            {
                enabled = false;
                if (OnStopCommand != null) OnStopCommand.Send();
                direction *= -1;
                Debug.Log(message:"animation ended");
            }
        }
    }
}
