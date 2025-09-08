using System;
using System.Collections;
using System.Collections.Generic;
using com.indibid.quizup.Shared.Utilities;
using UnityEngine;

namespace com.indibid.quizup.Shared.Events
{
    public class GSEventHandler : MonoBehaviour
    {
        private static Dictionary<object, Dictionary<string, List<GSInvokableActionBase>>> s_EventTable = new Dictionary<object, Dictionary<string, List<GSInvokableActionBase>>>();

        private static Dictionary<string, List<GSInvokableActionBase>> s_GlobalEventTable = new Dictionary<string, List<GSInvokableActionBase>>();

        private static void RegisterEvent(string eventName, GSInvokableActionBase invokableAction)
        {
            if (s_GlobalEventTable.TryGetValue(eventName, out var value))
            {
                value.Add(invokableAction);
                return;
            }
            value = new List<GSInvokableActionBase>();
            value.Add(invokableAction);
            s_GlobalEventTable.Add(eventName, value);
        }

        private static void RegisterEvent(object obj, string eventName, GSInvokableActionBase invokableAction)
        {
            if (!s_EventTable.TryGetValue(obj, out var value))
            {
                value = new Dictionary<string, List<GSInvokableActionBase>>();
                s_EventTable.Add(obj, value);
            }
            if (value.TryGetValue(eventName, out var value2))
            {
                value2.Add(invokableAction);
                return;
            }
            value2 = new List<GSInvokableActionBase>();
            value2.Add(invokableAction);
            value.Add(eventName, value2);
        }

        private static List<GSInvokableActionBase> GetActionList(string eventName)
        {
            if (s_GlobalEventTable.TryGetValue(eventName, out var value))
            {
                return value;
            }
            return null;
        }

        private static void CheckForEventRemoval(string eventName, List<GSInvokableActionBase> actionList)
        {
            if (actionList.Count == 0)
            {
                s_GlobalEventTable.Remove(eventName);
            }
        }

        private static List<GSInvokableActionBase> GetActionList(object obj, string eventName)
        {
            if (s_EventTable.TryGetValue(obj, out var value) && value.TryGetValue(eventName, out var value2))
            {
                return value2;
            }
            return null;
        }

        private static void CheckForEventRemoval(object obj, string eventName, List<GSInvokableActionBase> actionList)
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
            GSInvokableAction invokableAction = GSGenericObjectPool.Get<GSInvokableAction>();
            invokableAction.Initialize(action);
            RegisterEvent(eventName, invokableAction);
        }

        public static void RegisterEvent(object obj, string eventName, Action action)
        {
            GSInvokableAction invokableAction = GSGenericObjectPool.Get<GSInvokableAction>();
            invokableAction.Initialize(action);
            RegisterEvent(obj, eventName, invokableAction);
        }

        public static void RegisterEvent<T1>(string eventName, Action<T1> action)
        {
            GSInvokableAction<T1> invokableAction = GSGenericObjectPool.Get<GSInvokableAction<T1>>();
            invokableAction.Initialize(action);
            RegisterEvent(eventName, invokableAction);
        }

        public static void RegisterEvent<T1>(object obj, string eventName, Action<T1> action)
        {
            GSInvokableAction<T1> invokableAction = GSGenericObjectPool.Get<GSInvokableAction<T1>>();
            invokableAction.Initialize(action);
            RegisterEvent(obj, eventName, invokableAction);
        }

        public static void RegisterEvent<T1, T2>(string eventName, Action<T1, T2> action)
        {
            GSInvokableAction<T1, T2> invokableAction = GSGenericObjectPool.Get<GSInvokableAction<T1, T2>>();
            invokableAction.Initialize(action);
            RegisterEvent(eventName, invokableAction);
        }

        public static void RegisterEvent<T1, T2>(object obj, string eventName, Action<T1, T2> action)
        {
            GSInvokableAction<T1, T2> invokableAction = GSGenericObjectPool.Get<GSInvokableAction<T1, T2>>();
            invokableAction.Initialize(action);
            RegisterEvent(obj, eventName, invokableAction);
        }

        public static void RegisterEvent<T1, T2, T3>(string eventName, Action<T1, T2, T3> action)
        {
            GSInvokableAction<T1, T2, T3> invokableAction = GSGenericObjectPool.Get<GSInvokableAction<T1, T2, T3>>();
            invokableAction.Initialize(action);
            RegisterEvent(eventName, invokableAction);
        }

        public static void RegisterEvent<T1, T2, T3>(object obj, string eventName, Action<T1, T2, T3> action)
        {
            GSInvokableAction<T1, T2, T3> invokableAction = GSGenericObjectPool.Get<GSInvokableAction<T1, T2, T3>>();
            invokableAction.Initialize(action);
            RegisterEvent(obj, eventName, invokableAction);
        }

        public static void ExecuteEvent(string eventName)
        {
            List<GSInvokableActionBase> actionList = GetActionList(eventName);
            if (actionList != null)
            {
                for (int num = actionList.Count - 1; num >= 0; num--)
                {
                    try
                    {
                        (actionList[num] as GSInvokableAction).Invoke();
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
            List<GSInvokableActionBase> actionList = GetActionList(obj, eventName);
            if (actionList != null)
            {
                for (int num = actionList.Count - 1; num >= 0; num--)
                {
                    try
                    {
                        (actionList[num] as GSInvokableAction).Invoke();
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
            List<GSInvokableActionBase> actionList = GetActionList(eventName);
            if (actionList != null)
            {
                for (int num = actionList.Count - 1; num >= 0; num--)
                {
                    try
                    {
                        (actionList[num] as GSInvokableAction<T1>).Invoke(arg1);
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
            List<GSInvokableActionBase> actionList = GetActionList(obj, eventName);
            if (actionList != null)
            {
                for (int num = actionList.Count - 1; num >= 0; num--)
                {
                    try
                    {
                        (actionList[num] as GSInvokableAction<T1>).Invoke(arg1);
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
            List<GSInvokableActionBase> actionList = GetActionList(eventName);
            if (actionList != null)
            {
                for (int num = actionList.Count - 1; num >= 0; num--)
                {
                    try
                    {
                        (actionList[num] as GSInvokableAction<T1, T2>).Invoke(arg1, arg2);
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
            List<GSInvokableActionBase> actionList = GetActionList(obj, eventName);
            if (actionList != null)
            {
                for (int num = actionList.Count - 1; num >= 0; num--)
                {
                    try
                    {
                        (actionList[num] as GSInvokableAction<T1, T2>).Invoke(arg1, arg2);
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
            List<GSInvokableActionBase> actionList = GetActionList(eventName);
            if (actionList != null)
            {
                for (int num = actionList.Count - 1; num >= 0; num--)
                {
                    try
                    {
                        (actionList[num] as GSInvokableAction<T1, T2, T3>).Invoke(arg1, arg2, arg3);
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
            List<GSInvokableActionBase> actionList = GetActionList(obj, eventName);
            if (actionList != null)
            {
                for (int num = actionList.Count - 1; num >= 0; num--)
                {
                    try
                    {
                        (actionList[num] as GSInvokableAction<T1, T2, T3>).Invoke(arg1, arg2, arg3);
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
            List<GSInvokableActionBase> actionList = GetActionList(eventName);
            if (actionList == null)
            {
                return;
            }
            for (int i = 0; i < actionList.Count; i++)
            {
                GSInvokableAction invokableAction = actionList[i] as GSInvokableAction;
                if (invokableAction.IsAction(action))
                {
                    GSGenericObjectPool.Return<GSInvokableAction>(invokableAction);
                    actionList.RemoveAt(i);
                    break;
                }
            }
            CheckForEventRemoval(eventName, actionList);
        }

        public static void UnregisterEvent(object obj, string eventName, Action action)
        {
            List<GSInvokableActionBase> actionList = GetActionList(obj, eventName);
            if (actionList == null)
            {
                return;
            }
            for (int i = 0; i < actionList.Count; i++)
            {
                GSInvokableAction invokableAction = actionList[i] as GSInvokableAction;
                if (invokableAction.IsAction(action))
                {
                    GSGenericObjectPool.Return<GSInvokableAction>(invokableAction);
                    actionList.RemoveAt(i);
                    break;
                }
            }
            CheckForEventRemoval(obj, eventName, actionList);
        }

        public static void UnregisterEvent<T1>(string eventName, Action<T1> action)
        {
            List<GSInvokableActionBase> actionList = GetActionList(eventName);
            if (actionList == null)
            {
                return;
            }
            for (int i = 0; i < actionList.Count; i++)
            {
                GSInvokableAction<T1> invokableAction = actionList[i] as GSInvokableAction<T1>;
                if (invokableAction.IsAction(action))
                {
                    GSGenericObjectPool.Return<GSInvokableAction<T1>>(invokableAction);
                    actionList.RemoveAt(i);
                    break;
                }
            }
            CheckForEventRemoval(eventName, actionList);
        }

        public static void UnregisterEvent<T1>(object obj, string eventName, Action<T1> action)
        {
            List<GSInvokableActionBase> actionList = GetActionList(obj, eventName);
            if (actionList == null)
            {
                return;
            }
            for (int i = 0; i < actionList.Count; i++)
            {
                GSInvokableAction<T1> invokableAction = actionList[i] as GSInvokableAction<T1>;
                if (invokableAction.IsAction(action))
                {
                    GSGenericObjectPool.Return<GSInvokableAction<T1>>(invokableAction);
                    actionList.RemoveAt(i);
                    break;
                }
            }
            CheckForEventRemoval(obj, eventName, actionList);
        }

        public static void UnregisterEvent<T1, T2>(string eventName, Action<T1, T2> action)
        {
            List<GSInvokableActionBase> actionList = GetActionList(eventName);
            if (actionList == null)
            {
                return;
            }
            for (int i = 0; i < actionList.Count; i++)
            {
                GSInvokableAction<T1, T2> invokableAction = actionList[i] as GSInvokableAction<T1, T2>;
                if (invokableAction.IsAction(action))
                {
                    GSGenericObjectPool.Return<GSInvokableAction<T1, T2>>(invokableAction);
                    actionList.RemoveAt(i);
                    break;
                }
            }
            CheckForEventRemoval(eventName, actionList);
        }

        public static void UnregisterEvent<T1, T2>(object obj, string eventName, Action<T1, T2> action)
        {
            List<GSInvokableActionBase> actionList = GetActionList(obj, eventName);
            if (actionList == null)
            {
                return;
            }
            for (int i = 0; i < actionList.Count; i++)
            {
                GSInvokableAction<T1, T2> invokableAction = actionList[i] as GSInvokableAction<T1, T2>;
                if (invokableAction.IsAction(action))
                {
                    GSGenericObjectPool.Return<GSInvokableAction<T1, T2>>(invokableAction);
                    actionList.RemoveAt(i);
                    break;
                }
            }
            CheckForEventRemoval(obj, eventName, actionList);
        }

        public static void UnregisterEvent<T1, T2, T3>(string eventName, Action<T1, T2, T3> action)
        {
            List<GSInvokableActionBase> actionList = GetActionList(eventName);
            if (actionList == null)
            {
                return;
            }
            for (int i = 0; i < actionList.Count; i++)
            {
                GSInvokableAction<T1, T2, T3> invokableAction = actionList[i] as GSInvokableAction<T1, T2, T3>;
                if (invokableAction.IsAction(action))
                {
                    GSGenericObjectPool.Return<GSInvokableAction<T1, T2, T3>>(invokableAction);
                    actionList.RemoveAt(i);
                    break;
                }
            }
            CheckForEventRemoval(eventName, actionList);
        }

        public static void UnregisterEvent<T1, T2, T3>(object obj, string eventName, Action<T1, T2, T3> action)
        {
            List<GSInvokableActionBase> actionList = GetActionList(obj, eventName);
            if (actionList == null)
            {
                return;
            }
            for (int i = 0; i < actionList.Count; i++)
            {
                GSInvokableAction<T1, T2, T3> invokableAction = actionList[i] as GSInvokableAction<T1, T2, T3>;
                if (invokableAction.IsAction(action))
                {
                    GSGenericObjectPool.Return<GSInvokableAction<T1, T2, T3>>(invokableAction);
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
