using UnityEngine;

namespace GDC.Utils
{
    /// <summary>
    /// Monobehaviour Singleton
    /// </summary>
    public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        private static T _instance;
        private static bool _isShuttingDown = false;
        private static readonly object _lock = new object();

        public static T Instance
        {
            get
            {
                if (_isShuttingDown)
                {
                    Debug.LogWarning($"[GDC.Utils] {typeof(T)}: 앱이 종료 중이므로 인스턴스에 접근할 수 없습니다.");
                    return null;
                }

                lock (_lock)
                {
                    if (_instance == null)
                    {
                        // 기존 FindObjectOfType 대신 최신 메서드 사용
                        // FindFirstObjectByType은 가장 먼저 발견되는 활성화된 오브젝트를 반환합니다.
                        _instance = Object.FindFirstObjectByType<T>();

                        if (_instance == null)
                        {
                            var singletonObject = new GameObject();
                            _instance = singletonObject.AddComponent<T>();
                            singletonObject.name = $"{typeof(T).Name} (Singleton)";

                            if (Application.isPlaying)
                            {
                                DontDestroyOnLoad(singletonObject);
                            }
                        }
                    }
                    return _instance;
                }
            }
        }

        protected virtual void Awake()
        {
            if (_instance == null)
            {
                _instance = this as T;
                if (transform.parent == null && Application.isPlaying)
                {
                    DontDestroyOnLoad(gameObject);
                }
            }
            else if (_instance != this)
            {
                // 중복 인스턴스 방지
                Destroy(gameObject);
            }
        }

        protected virtual void OnApplicationQuit()
        {
            _isShuttingDown = true;
        }

        protected virtual void OnDestroy()
        {
            // 이 인스턴스가 현재 싱글톤 인스턴스라면 셔다운 상태로 전환
            if (_instance == this)
            {
                _isShuttingDown = true;
            }
        }
    }
}