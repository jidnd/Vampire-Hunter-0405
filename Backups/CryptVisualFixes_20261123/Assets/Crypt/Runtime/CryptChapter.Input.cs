using System;
using UnityEngine;

namespace VampireHunter.Crypt
{
    public sealed partial class CryptChapter
    {
        // These bounds also drive the HUD drawing at the same reference resolution.
        static readonly Rect ChapterHud = new Rect(24, 20, 420, 77);
        static readonly Rect PreparationButton = new Rect(1220, 26, 190, 44);
        static readonly Rect ObjectiveHud = new Rect(1098, 115, 312, 178);
        static readonly Rect StatusHud = new Rect(24, 790, 1386, 96);
        static readonly Rect GuardianHud = new Rect(480, 28, 480, 66);
        static readonly Rect MemoryHud = new Rect(455, 718, 530, 35);
        static readonly Rect ActionHud = new Rect(495, 635, 450, 75);
        bool ShowPreparationButton => string.IsNullOrEmpty(Action) || Action == "Basic Attack";
        bool ShowGuardianHud => elite && progress.InCombat && elite.gameObject.activeSelf;
        bool ShowMemoryHud => setPieces && setPieces.MemoryPlaying && !menu && !ModalOpen;
        bool ShowActionHud => !string.IsNullOrEmpty(Action) && Action != "Basic Attack" && Action != "Hit";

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
            var gui = new Vector2(point.x * 1440 / Screen.width, (Screen.height - point.y) * 900 / Screen.height);
            return ChapterHud.Contains(gui) || ObjectiveHud.Contains(gui) || StatusHud.Contains(gui)
                || (ShowPreparationButton && PreparationButton.Contains(gui))
                || (ShowGuardianHud && GuardianHud.Contains(gui))
                || (ShowMemoryHud && MemoryHud.Contains(gui))
                || (ShowActionHud && ActionHud.Contains(gui));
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
