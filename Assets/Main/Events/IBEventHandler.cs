using System;
using System.Collections.Generic;
using IndibidSdk.Runtime.Events;
using IndibidSdk.Runtime.Utilities;
using UnityEngine;

namespace Indibid.Main.Events
{
    public class IBEventHandler : MonoBehaviour
    {
        private static Dictionary<object, Dictionary<string, List<IBInvokableActionBase>>> s_EventTable = new Dictionary<object, Dictionary<string, List<IBInvokableActionBase>>>();

        private static Dictionary<string, List<IBInvokableActionBase>> s_GlobalEventTable = new Dictionary<string, List<IBInvokableActionBase>>();

        private static void RegisterEvent(string eventName, IBInvokableActionBase invokableAction)
        {
            if (s_GlobalEventTable.TryGetValue(eventName, out var value))
            {
                value.Add(invokableAction);
                return;
            }
            value = new List<IBInvokableActionBase>();
            value.Add(invokableAction);
            s_GlobalEventTable.Add(eventName, value);
        }

        private static void RegisterEvent(object obj, string eventName, IBInvokableActionBase invokableAction)
        {
            if (!s_EventTable.TryGetValue(obj, out var value))
            {
                value = new Dictionary<string, List<IBInvokableActionBase>>();
                s_EventTable.Add(obj, value);
            }
            if (value.TryGetValue(eventName, out var value2))
            {
                value2.Add(invokableAction);
                return;
            }
            value2 = new List<IBInvokableActionBase>();
            value2.Add(invokableAction);
            value.Add(eventName, value2);
        }

        private static List<IBInvokableActionBase> GetActionList(string eventName)
        {
            if (s_GlobalEventTable.TryGetValue(eventName, out var value))
            {
                return value;
            }
            return null;
        }

        private static void CheckForEventRemoval(string eventName, List<IBInvokableActionBase> actionList)
        {
            if (actionList.Count == 0)
            {
                s_GlobalEventTable.Remove(eventName);
            }
        }

        private static List<IBInvokableActionBase> GetActionList(object obj, string eventName)
        {
            if (s_EventTable.TryGetValue(obj, out var value) && value.TryGetValue(eventName, out var value2))
            {
                return value2;
            }
            return null;
        }

        private static void CheckForEventRemoval(object obj, string eventName, List<IBInvokableActionBase> actionList)
        {
            if (actionList.Count == 0 && s_EventTable.TryGetValue(obj, out var value))
            {
                value.Remove(eventName);
                if (value.Count == 0)
                {
                    s_EventTable.Remove(obj);
                }
            }
        }

        public static void RegisterEvent(string eventName, Action action)
        {
            IBInvokableAction invokableAction = IBGenericObjectPool.Get<IBInvokableAction>();
            invokableAction.Initialize(action);
            RegisterEvent(eventName, invokableAction);
        }

        public static void RegisterEvent(object obj, string eventName, Action action)
        {
            IBInvokableAction invokableAction = IBGenericObjectPool.Get<IBInvokableAction>();
            invokableAction.Initialize(action);
            RegisterEvent(obj, eventName, invokableAction);
        }

        public static void RegisterEvent<T1>(string eventName, Action<T1> action)
        {
            IBInvokableAction<T1> invokableAction = IBGenericObjectPool.Get<IBInvokableAction<T1>>();
            invokableAction.Initialize(action);
            RegisterEvent(eventName, invokableAction);
        }

        public static void RegisterEvent<T1>(object obj, string eventName, Action<T1> action)
        {
            IBInvokableAction<T1> invokableAction = IBGenericObjectPool.Get<IBInvokableAction<T1>>();
            invokableAction.Initialize(action);
            RegisterEvent(obj, eventName, invokableAction);
        }

        public static void RegisterEvent<T1, T2>(string eventName, Action<T1, T2> action)
        {
            IBInvokableAction<T1, T2> invokableAction = IBGenericObjectPool.Get<IBInvokableAction<T1, T2>>();
            invokableAction.Initialize(action);
            RegisterEvent(eventName, invokableAction);
        }

        public static void RegisterEvent<T1, T2>(object obj, string eventName, Action<T1, T2> action)
        {
            IBInvokableAction<T1, T2> invokableAction = IBGenericObjectPool.Get<IBInvokableAction<T1, T2>>();
            invokableAction.Initialize(action);
            RegisterEvent(obj, eventName, invokableAction);
        }

        public static void RegisterEvent<T1, T2, T3>(string eventName, Action<T1, T2, T3> action)
        {
            IBInvokableAction<T1, T2, T3> invokableAction = IBGenericObjectPool.Get<IBInvokableAction<T1, T2, T3>>();
            invokableAction.Initialize(action);
            RegisterEvent(eventName, invokableAction);
        }

        public static void RegisterEvent<T1, T2, T3>(object obj, string eventName, Action<T1, T2, T3> action)
        {
            IBInvokableAction<T1, T2, T3> invokableAction = IBGenericObjectPool.Get<IBInvokableAction<T1, T2, T3>>();
            invokableAction.Initialize(action);
            RegisterEvent(obj, eventName, invokableAction);
        }

        public static void ExecuteEvent(string eventName)
        {
            List<IBInvokableActionBase> actionList = GetActionList(eventName);
            if (actionList != null)
            {
                for (int num = actionList.Count - 1; num >= 0; num--)
                {
                    try
                    {
                        (actionList[num] as IBInvokableAction).Invoke();
                    }
                    catch (Exception e)
                    {
                        Debug.LogError(e.ToString());
                    }
                    
                }
            }
        }

        public static void ExecuteEvent(object obj, string eventName)
        {
            List<IBInvokableActionBase> actionList = GetActionList(obj, eventName);
            if (actionList != null)
            {
                for (int num = actionList.Count - 1; num >= 0; num--)
                {
                    try
                    {
                        (actionList[num] as IBInvokableAction).Invoke();
                    }
                    catch (Exception e)
                    {
                        Debug.LogError(e.ToString());
                    }
                }
            }
        }

        public static void ExecuteEvent<T1>(string eventName, T1 arg1)
        {
            List<IBInvokableActionBase> actionList = GetActionList(eventName);
            if (actionList != null)
            {
                for (int num = actionList.Count - 1; num >= 0; num--)
                {
                    try
                    {
                        (actionList[num] as IBInvokableAction<T1>).Invoke(arg1);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError(e.ToString());
                    }
                }
            }
        }

        public static void ExecuteEvent<T1>(object obj, string eventName, T1 arg1)
        {
            List<IBInvokableActionBase> actionList = GetActionList(obj, eventName);
            if (actionList != null)
            {
                for (int num = actionList.Count - 1; num >= 0; num--)
                {
                    try
                    {
                        (actionList[num] as IBInvokableAction<T1>).Invoke(arg1);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError(e.ToString());
                    }
                }
            }
        }

        public static void ExecuteEvent<T1, T2>(string eventName, T1 arg1, T2 arg2)
        {
            List<IBInvokableActionBase> actionList = GetActionList(eventName);
            if (actionList != null)
            {
                for (int num = actionList.Count - 1; num >= 0; num--)
                {
                    try
                    {
                        (actionList[num] as IBInvokableAction<T1, T2>).Invoke(arg1, arg2);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError(e.ToString());
                    }
                }
            }
        }

        public static void ExecuteEvent<T1, T2>(object obj, string eventName, T1 arg1, T2 arg2)
        {
            List<IBInvokableActionBase> actionList = GetActionList(obj, eventName);
            if (actionList != null)
            {
                for (int num = actionList.Count - 1; num >= 0; num--)
                {
                    try
                    {
                        (actionList[num] as IBInvokableAction<T1, T2>).Invoke(arg1, arg2);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError(e.ToString());
                    }
                }
            }
        }

        public static void ExecuteEvent<T1, T2, T3>(string eventName, T1 arg1, T2 arg2, T3 arg3)
        {
            List<IBInvokableActionBase> actionList = GetActionList(eventName);
            if (actionList != null)
            {
                for (int num = actionList.Count - 1; num >= 0; num--)
                {
                    try
                    {
                        (actionList[num] as IBInvokableAction<T1, T2, T3>).Invoke(arg1, arg2, arg3);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError(e.ToString());
                    }
                }
            }
        }

        public static void ExecuteEvent<T1, T2, T3>(object obj, string eventName, T1 arg1, T2 arg2, T3 arg3)
        {
            List<IBInvokableActionBase> actionList = GetActionList(obj, eventName);
            if (actionList != null)
            {
                for (int num = actionList.Count - 1; num >= 0; num--)
                {
                    try
                    {
                        (actionList[num] as IBInvokableAction<T1, T2, T3>).Invoke(arg1, arg2, arg3);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError(e.ToString());
                    }
                }
            }
        }

        public static void UnregisterEvent(string eventName, Action action)
        {
            List<IBInvokableActionBase> actionList = GetActionList(eventName);
            if (actionList == null)
            {
                return;
            }
            for (int i = 0; i < actionList.Count; i++)
            {
                IBInvokableAction invokableAction = actionList[i] as IBInvokableAction;
                if (invokableAction.IsAction(action))
                {
                    IBGenericObjectPool.Return<IBInvokableAction>(invokableAction);
                    actionList.RemoveAt(i);
                    break;
                }
            }
            CheckForEventRemoval(eventName, actionList);
        }

        public static void UnregisterEvent(object obj, string eventName, Action action)
        {
            List<IBInvokableActionBase> actionList = GetActionList(obj, eventName);
            if (actionList == null)
            {
                return;
            }
            for (int i = 0; i < actionList.Count; i++)
            {
                IBInvokableAction invokableAction = actionList[i] as IBInvokableAction;
                if (invokableAction.IsAction(action))
                {
                    IBGenericObjectPool.Return<IBInvokableAction>(invokableAction);
                    actionList.RemoveAt(i);
                    break;
                }
            }
            CheckForEventRemoval(obj, eventName, actionList);
        }

        public static void UnregisterEvent<T1>(string eventName, Action<T1> action)
        {
            List<IBInvokableActionBase> actionList = GetActionList(eventName);
            if (actionList == null)
            {
                return;
            }
            for (int i = 0; i < actionList.Count; i++)
            {
                IBInvokableAction<T1> invokableAction = actionList[i] as IBInvokableAction<T1>;
                if (invokableAction.IsAction(action))
                {
                    IBGenericObjectPool.Return<IBInvokableAction<T1>>(invokableAction);
                    actionList.RemoveAt(i);
                    break;
                }
            }
            CheckForEventRemoval(eventName, actionList);
        }

        public static void UnregisterEvent<T1>(object obj, string eventName, Action<T1> action)
        {
            List<IBInvokableActionBase> actionList = GetActionList(obj, eventName);
            if (actionList == null)
            {
                return;
            }
            for (int i = 0; i < actionList.Count; i++)
            {
                IBInvokableAction<T1> invokableAction = actionList[i] as IBInvokableAction<T1>;
                if (invokableAction.IsAction(action))
                {
                    IBGenericObjectPool.Return<IBInvokableAction<T1>>(invokableAction);
                    actionList.RemoveAt(i);
                    break;
                }
            }
            CheckForEventRemoval(obj, eventName, actionList);
        }

        public static void UnregisterEvent<T1, T2>(string eventName, Action<T1, T2> action)
        {
            List<IBInvokableActionBase> actionList = GetActionList(eventName);
            if (actionList == null)
            {
                return;
            }
            for (int i = 0; i < actionList.Count; i++)
            {
                IBInvokableAction<T1, T2> invokableAction = actionList[i] as IBInvokableAction<T1, T2>;
                if (invokableAction.IsAction(action))
                {
                    IBGenericObjectPool.Return<IBInvokableAction<T1, T2>>(invokableAction);
                    actionList.RemoveAt(i);
                    break;
                }
            }
            CheckForEventRemoval(eventName, actionList);
        }

        public static void UnregisterEvent<T1, T2>(object obj, string eventName, Action<T1, T2> action)
        {
            List<IBInvokableActionBase> actionList = GetActionList(obj, eventName);
            if (actionList == null)
            {
                return;
            }
            for (int i = 0; i < actionList.Count; i++)
            {
                IBInvokableAction<T1, T2> invokableAction = actionList[i] as IBInvokableAction<T1, T2>;
                if (invokableAction.IsAction(action))
                {
                    IBGenericObjectPool.Return<IBInvokableAction<T1, T2>>(invokableAction);
                    actionList.RemoveAt(i);
                    break;
                }
            }
            CheckForEventRemoval(obj, eventName, actionList);
        }

        public static void UnregisterEvent<T1, T2, T3>(string eventName, Action<T1, T2, T3> action)
        {
            List<IBInvokableActionBase> actionList = GetActionList(eventName);
            if (actionList == null)
            {
                return;
            }
            for (int i = 0; i < actionList.Count; i++)
            {
                IBInvokableAction<T1, T2, T3> invokableAction = actionList[i] as IBInvokableAction<T1, T2, T3>;
                if (invokableAction.IsAction(action))
                {
                    IBGenericObjectPool.Return<IBInvokableAction<T1, T2, T3>>(invokableAction);
                    actionList.RemoveAt(i);
                    break;
                }
            }
            CheckForEventRemoval(eventName, actionList);
        }

        public static void UnregisterEvent<T1, T2, T3>(object obj, string eventName, Action<T1, T2, T3> action)
        {
            List<IBInvokableActionBase> actionList = GetActionList(obj, eventName);
            if (actionList == null)
            {
                return;
            }
            for (int i = 0; i < actionList.Count; i++)
            {
                IBInvokableAction<T1, T2, T3> invokableAction = actionList[i] as IBInvokableAction<T1, T2, T3>;
                if (invokableAction.IsAction(action))
                {
                    IBGenericObjectPool.Return<IBInvokableAction<T1, T2, T3>>(invokableAction);
                    actionList.RemoveAt(i);
                    break;
                }
            }
            CheckForEventRemoval(obj, eventName, actionList);
        }

        private void OnDisable()
        {
            if (!((UnityEngine.Object)(object)((Component)this).gameObject != (UnityEngine.Object)null) || ((Component)this).gameObject.activeSelf)
            {
                ClearTable();
            }
        }

        private void OnDestroy()
        {
            ClearTable();
        }

        private void ClearTable()
        {
            s_EventTable.Clear();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void DomainReset()
        {
            if (s_EventTable != null)
            {
                s_EventTable.Clear();
            }
            if (s_GlobalEventTable != null)
            {
                s_GlobalEventTable.Clear();
            }
        }
    }
}