using UnityEngine;

namespace GDC.UI
{
    public abstract class UIBase : MonoBehaviour
    {
        public bool IsPopup { get; protected set; } = true;

        public virtual void OnInitialize() { }
        public virtual void OnShow() => gameObject.SetActive(true);
        public virtual void OnHide() => gameObject.SetActive(false);
        public virtual void OnClose() => Destroy(gameObject);
    }
}