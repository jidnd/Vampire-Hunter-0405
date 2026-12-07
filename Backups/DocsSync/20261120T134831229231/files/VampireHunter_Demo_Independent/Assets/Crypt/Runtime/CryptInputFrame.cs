using UnityEngine;
using UnityEngine.EventSystems;

namespace VampireHunter.Crypt
{
    public struct CryptInputFrame
    {
        public Vector2 Move,Pointer;
        public bool Click,Burst,Potion,Regenerate,Absorb,Dodge,Escape,PointerOverUI;
        public static CryptInputFrame Read()
        {
            return new CryptInputFrame
            {
                Move=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical")),Pointer=Input.mousePosition,
                Click=Input.GetMouseButtonDown(0),Burst=Input.GetKeyDown(KeyCode.Q),Potion=Input.GetKeyDown(KeyCode.Alpha1),
                Regenerate=Input.GetKeyDown(KeyCode.Alpha2),Absorb=Input.GetKey(KeyCode.E),Dodge=Input.GetKeyDown(KeyCode.Space),Escape=Input.GetKeyDown(KeyCode.Escape),
                PointerOverUI=EventSystem.current!=null && EventSystem.current.IsPointerOverGameObject()
            };
        }
    }
}
