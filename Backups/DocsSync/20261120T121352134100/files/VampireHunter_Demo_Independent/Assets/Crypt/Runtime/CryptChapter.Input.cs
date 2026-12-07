using System;
using UnityEngine;

namespace VampireHunter.Crypt
{
    public sealed partial class CryptChapter
    {
        CryptInputFrame inputFrame;
        public Vector2 MovementInput => inputFrame.Move;
        public bool DodgePressed => inputFrame.Dodge;
        public bool OwnsPointerInput => true;
#if UNITY_EDITOR
        // Inject sampled frames into the production Update path for deterministic combination tests.
        [NonSerialized] public Func<CryptInputFrame> InputOverride;
#endif
        public bool IsHudPoint(Vector2 point)
        {
            var gui=new Vector2(point.x/Screen.width*1440,(Screen.height-point.y)/Screen.height*900);
            return gui.y>785 || gui.y<105 || new Rect(1090,110,330,220).Contains(gui);
        }
        void ReadAndProcessInput()
        {
#if UNITY_EDITOR
            inputFrame=InputOverride!=null?InputOverride():CryptInputFrame.Read();
#else
            inputFrame=CryptInputFrame.Read();
#endif
            if(inputFrame.Escape){if(ModalOpen)CloseModal();else TogglePreparation();return;}
            if(health.IsDead || !CanRequestAction)return;
            // Explicit actions take precedence over locomotion; the motor remains the only mover.
            if(inputFrame.Burst && TryPointerBurst())return;
            if(inputFrame.Potion && TryHeal(false))return;
            if(inputFrame.Regenerate && TryHeal(true))return;
            if(inputFrame.Absorb && TryAbsorb())return;
            if(inputFrame.Dodge)
            {
                var forward=Vector3.ProjectOnPlane(movement.viewCamera.transform.forward,Vector3.up).normalized;
                var right=Vector3.ProjectOnPlane(movement.viewCamera.transform.right,Vector3.up).normalized;
                var direction=(right*inputFrame.Move.x+forward*inputFrame.Move.y).normalized;
                if(movement.TryDodge(direction.sqrMagnitude>.01f?direction:transform.forward))return;
            }
            if(inputFrame.Move.sqrMagnitude>.01f)
            {
                if(TryCancelBasicAttack()){movement.TakeManualControl();GetComponent<HunterGameplayAnimator>()?.SetState("Run");}
                return;
            }
            if(inputFrame.Click && !TryCryptInteractionClick(inputFrame.Pointer,inputFrame.PointerOverUI))movement.TryWorldClick(inputFrame.Pointer,inputFrame.PointerOverUI);
        }
        bool TryPointerBurst()
        {
            if(inputFrame.PointerOverUI || IsHudPoint(inputFrame.Pointer))
            {Notice="Move the pointer onto visible ground to aim Blood Burst.";return false;}
            if(Physics.Raycast(movement.viewCamera.ScreenPointToRay(inputFrame.Pointer),out var hit,100,movement.groundMask))return TryBurst(hit.point);
            Notice="Aim at visible ground within 8 metres.";return false;
        }
    }
}
