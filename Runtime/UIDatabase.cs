using System.Collections.Generic;
using UnityEngine;

namespace GDC.UI
{
    [CreateAssetMenu(fileName = "UIDatabase", menuName = "GDC/UI/Database")]
    public class UIDatabase : ScriptableObject
    {
        // UI 타입별로 프리팹을 매핑
        public List<UIBase> uiPrefabs = new List<UIBase>();

        public T GetPrefab<T>() where T : UIBase
        {
            foreach (var prefab in uiPrefabs)
            {
                if (prefab is T) return prefab as T;
            }
            return null;
        }
    }
}