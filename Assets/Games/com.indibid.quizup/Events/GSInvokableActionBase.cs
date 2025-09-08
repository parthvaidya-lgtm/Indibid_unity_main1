using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

namespace com.indibid.quizup.Shared.Events
{
    public delegate void GSEventHandlerAction<T1, T2, T3, T4, T5>(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5);
    public delegate void GSEventHandlerAction<T1, T2, T3, T4, T5, T6>(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6);

    [Preserve]
    internal abstract class GSInvokableActionBase
    {

    }

    internal class GSInvokableAction : GSInvokableActionBase
    {
        private event Action m_Action;

        public void Initialize(Action action)
        {
            this.m_Action = action;
        }

        public void Invoke()
        {
            this.m_Action();
        }

        public bool IsAction(Action action)
        {
            return this.m_Action == action;
        }
    }

    [Preserve]
    internal class GSInvokableAction<T1> : GSInvokableActionBase
    {
        private event Action<T1> m_Action;

        public void Initialize(Action<T1> action)
        {
            this.m_Action = action;
        }

        public void Invoke(T1 arg1)
        {
            this.m_Action(arg1);
        }

        public bool IsAction(Action<T1> action)
        {
            return this.m_Action == action;
        }
    }

    [Preserve]
    internal class GSInvokableAction<T1, T2> : GSInvokableActionBase
    {
        private event Action<T1, T2> m_Action;

        public void Initialize(Action<T1, T2> action)
        {
            this.m_Action = action;
        }

        public void Invoke(T1 arg1, T2 arg2)
        {
            this.m_Action(arg1, arg2);
        }

        public bool IsAction(Action<T1, T2> action)
        {
            return this.m_Action == action;
        }
    }

    [Preserve]
    internal class GSInvokableAction<T1, T2, T3> : GSInvokableActionBase
    {
        private event Action<T1, T2, T3> m_Action;

        public void Initialize(Action<T1, T2, T3> action)
        {
            this.m_Action = action;
        }

        public void Invoke(T1 arg1, T2 arg2, T3 arg3)
        {
            this.m_Action(arg1, arg2, arg3);
        }

        public bool IsAction(Action<T1, T2, T3> action)
        {
            return this.m_Action == action;
        }
    }
}
