using System.Collections.Generic;
using UnityEngine;
using GDC.Utils;

namespace GDC.UI
{
    public class UIManager : MonoSingleton<UIManager>
    {
        [Header("UI Data")]
        [SerializeField] private UIDatabase _uiDatabase; // 인스펙터에서 할당
        [SerializeField] private RectTransform _uiRoot;

        // 생성된 UI 인스턴스 캐싱 (Key: 클래스 타입)
        private Dictionary<System.Type, UIBase> _uiCache = new Dictionary<System.Type, UIBase>();
        private Stack<UIBase> _popupStack = new Stack<UIBase>();

        protected override void Awake()
        {
            base.Awake();
            if (_uiRoot == null)
                _uiRoot = Object.FindFirstObjectByType<Canvas>()?.GetComponent<RectTransform>();
        }

        /// <summary>
        /// 클래스 타입만으로 UI를 열 수 있습니다.
        /// </summary>
        public T ShowUI<T>() where T : UIBase
        {
            System.Type type = typeof(T);

            // 1. 캐시 확인
            if (!_uiCache.TryGetValue(type, out UIBase ui))
            {
                // 2. 데이터베이스에서 프리팹 찾기
                T prefab = _uiDatabase.GetPrefab<T>();
                if (prefab == null)
                {
                    Debug.LogError($"[UIManager] {type.Name} 프리팹이 데이터베이스에 없습니다.");
                    return null;
                }

                // 3. 생성 및 초기화
                ui = Instantiate(prefab, _uiRoot);
                ui.OnInitialize();
                _uiCache.Add(type, ui);
            }

            ui.OnShow();

            if (ui.IsPopup)
                _popupStack.Push(ui);

            return ui as T;
        }

        public void CloseRecentUI()
        {
            if (_popupStack.Count > 0)
            {
                _popupStack.Pop().OnHide();
            }
        }

        public void HideUI<T>() where T : UIBase
        {
            if (_uiCache.TryGetValue(typeof(T), out UIBase ui))
            {
                ui.OnHide();
            }
        }
    }
}