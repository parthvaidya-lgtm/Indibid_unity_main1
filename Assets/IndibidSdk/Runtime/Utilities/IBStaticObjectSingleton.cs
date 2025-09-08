using UnityEngine;

namespace IndibidSdk.Runtime.Utilities
{
    public class IBStaticObjectSingleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        protected static T s_Instance;
        protected static T Instance => GetInstance();

        public static bool IsInitialised => s_Instance != null;

        protected virtual bool m_DontDestroyOnLoad => true;

        private void Awake()
        {
            if (s_Instance == null)
            {
                s_Instance = this as T;
                
                OnAwake();

                if (m_DontDestroyOnLoad)
                    DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        protected static T GetInstance(string gameObjName = null)
        {
            if (IsInitialised) return s_Instance;

            CreateInstance(out s_Instance, gameObjName);
            return s_Instance;
        }

        private static void CreateInstance(out T instance, string gameObjectName)
        {
            instance = new GameObject(string.IsNullOrEmpty(gameObjectName) ? typeof(T).Name : gameObjectName).AddComponent<T>();
        }

        protected virtual void OnDestroy()
        {
            if (s_Instance == this) s_Instance = null;
            OnOnDestroy();
        }
        
        protected virtual void OnAwake() { }
        protected virtual void OnOnDestroy() {}
    }
}