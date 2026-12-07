using UnityEngine;

namespace VampireHunter.Crypt
{
    public sealed partial class CryptChapter
    {
        readonly RaycastHit[] interactionHits=new RaycastHit[64];
        GUIStyle interactionHintStyle;
        bool PickInteraction(Vector2 pointer,out DemoInteractable target,out string action)
        {
            target=null;action=null;
            if(!movement || !movement.viewCamera || IsHudPoint(pointer))return false;
            int count=Physics.RaycastNonAlloc(movement.viewCamera.ScreenPointToRay(pointer),interactionHits,200,~0,QueryTriggerInteraction.Collide);
            int first=-1;float distance=float.PositiveInfinity;
            for(int i=0;i<count;i++)
            {
                var collider=interactionHits[i].collider;
                if(!collider || collider.transform.IsChildOf(transform))continue;
                if(interactionHits[i].distance<distance){distance=interactionHits[i].distance;first=i;}
            }
            if(first<0)return false;
            // Only inspect the nearest actual surface. Walls and rubble still block selection.
            var hit=interactionHits[first].collider;
            var proxy=hit.GetComponentInParent<CryptClickTarget>();
            target=proxy?proxy.target:hit.GetComponentInParent<DemoInteractable>();
            var interaction=target?target.GetComponent<CryptInteractable>():null;
            if(!interaction){target=null;return false;}
            action=interaction.action;
            if(action=="echo" && !progress.infected){target=null;action=null;return false;}
            return true;
        }
        bool TryCryptInteractionClick(Vector2 pointer,bool overUI)
        {
            if(overUI || !CanRequestAction || !PickInteraction(pointer,out var target,out var action))return false;
            if(Action=="Basic Attack" && !TryCancelBasicAttack())return false;
            if(action=="seal" && progress.infected || action=="echo" && progress.echoAttuned){movement.SelectEnemy(null);movement.TakeManualControl();Interact(action);return true;}
            if(!target.isActiveAndEnabled)return false;
            movement.BeginInteraction(target);return true;
        }
        public string InteractionHintAt(Vector2 pointer)
        {
            if(!PickInteraction(pointer,out var target,out var action))return null;
            if(action=="seal")return progress.infected?"BLOOD SEAL / Already investigated":"ANCIENT BLOOD SEAL / Left click to investigate";
            if(action=="echo")
            {
                if (setPieces && setPieces.PassageOpening) return "OLD HUNTER SEAL / Gate opening";
                return progress.echoAttuned?"OLD HUNTER SEAL / Attuned - passage open":"OLD HUNTER SEAL / Left click to attune";
            }
            return "Left click / "+target.evidenceText;
        }
        void DrawInteractionHint()
        {
            if(!CanRequestAction || menu || ModalOpen || DemoGameplayGate.InputBlocked || EvidenceInspection.IsOpen || inputFrame.PointerOverUI)return;
            string hint=InteractionHintAt(Input.mousePosition);if(string.IsNullOrEmpty(hint))return;
            if(interactionHintStyle==null)interactionHintStyle=new GUIStyle(GUI.skin.label){fontSize=17,alignment=TextAnchor.MiddleCenter,wordWrap=true};
            float x=Mathf.Clamp(Input.mousePosition.x/Screen.width*1440+18,20,1010);
            float y=Mathf.Clamp((Screen.height-Input.mousePosition.y)/Screen.height*900-57,110,720);
            var rect=new Rect(x,y,410,48);Panel(rect);GUI.color=gold;GUI.Label(new Rect(x+8,y+3,394,42),hint,interactionHintStyle);GUI.color=Color.white;
        }
        string ProgressNotice()
        {
            if(!progress.infected)return "Descend into the crypt. Investigate the ancient seal.";
            if(!progress.echoAttuned)return "Already infected. Follow the pulsing veins back to the old hunter seal.";
            if(!progress.cleared)return "The northern passage is open. Continue north to 05 and prepare for the guardian.";
            if(!progress.fragment)return "Ritual silenced. Recover the antidote fragment from the altar.";
            if(!progress.survivorHeard)return "The fragment is saved. Speak to the survivor on the right.";
            return "Fragment and testimony saved. Follow the northern passage to finish this playtest.";
        }
    }
}
