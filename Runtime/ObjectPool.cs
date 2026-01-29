using UnityEngine;
using System.Collections.Generic;

namespace GDC.Utils
{
    public interface IPoolable
    {
        void OnSpawn(); // 풀에서 나올 때 실행
    }

    public class ObjectPool : MonoSingleton<ObjectPool>
    {
        private Dictionary<string, Queue<GameObject>> _poolDict = new Dictionary<string, Queue<GameObject>>();

        // 오브젝트를 가져오는 핵심 메서드
        public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
        {
            string key = prefab.name;

            // 1. 해당 프리팹의 풀이 없다면 생성
            if (!_poolDict.ContainsKey(key))
            {
                _poolDict.Add(key, new Queue<GameObject>());
            }

            GameObject obj;

            // 2. 풀에 사용 가능한 오브젝트가 있는지 확인
            if (_poolDict[key].Count > 0)
            {
                obj = _poolDict[key].Dequeue();
            }
            else
            {
                // 3. 없으면 새로 생성 (자동 확장)
                obj = Instantiate(prefab, transform);
                obj.name = key;
            }

            obj.transform.SetPositionAndRotation(position, rotation);
            obj.SetActive(true);

            // IPoolable을 상속받았다면 초기화 함수 실행
            if (obj.TryGetComponent(out IPoolable poolable))
            {
                poolable.OnSpawn();
            }

            return obj;
        }

        // 오브젝트를 다시 풀로 반납
        public void Despawn(GameObject obj)
        {
            string key = obj.name;

            if (!_poolDict.ContainsKey(key))
            {
                Debug.LogWarning($"[GDC.Utils] Pool for {key} does not exist. Destroying object.");
                Destroy(obj);
                return;
            }

            obj.SetActive(false);
            _poolDict[key].Enqueue(obj);
        }
    }
}