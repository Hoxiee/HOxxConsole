using System;
using System.Collections.Generic;
using UnityEngine;

namespace HOxxConsole.Events
{
    /// <summary>
    /// Default implementation of the IEventBus.
    /// </summary>
    [Serializable]
    public sealed class EventBus : IEventBus
    {
        private readonly Dictionary<Type, List<Delegate>> _subscribers = new();
        
        /// <inheritdoc/>
        public void Subscribe<T>(Action<T> handler) where T : IEventObject
        {
            var eventType = typeof(T);
            if (!_subscribers.ContainsKey(eventType))
            {
                _subscribers[eventType] = new List<Delegate>();
            }

            _subscribers[eventType].Add(handler);
        }
        
        /// <inheritdoc/>
        public void Subscribe<T>(Action handler) where T : IEventObject
        {
            var eventType = typeof(T);
            if (!_subscribers.ContainsKey(eventType))
            {
                _subscribers[eventType] = new List<Delegate>();
            }

            _subscribers[eventType].Add(handler);
        }
        
        /// <inheritdoc/>
        public void Unsubscribe<T>(Action<T> handler) where T : IEventObject
        {
            if (!_subscribers.TryGetValue(typeof(T), out var sub)) return;

            sub.Remove(handler);
        }
        
        /// <inheritdoc/>
        public void Unsubscribe<T>(Action handler) where T : IEventObject
        {
            if (!_subscribers.TryGetValue(typeof(T), out var sub)) return;
            
            sub.Remove(handler);
        }
        
        /// <inheritdoc/>
        public void Fire<T>() where T : IEventObject
        {
            Fire(typeof(T));
        }
        
        /// <inheritdoc/>
        public void Fire<T>(T eventToFire) where T : IEventObject
        {
            if (!_subscribers.TryGetValue(eventToFire.GetType(), out var handlers)) return;

            foreach (var handler in handlers.ToArray())
            {
                if (handler is Action<T> action)
                {
                    action.Invoke(eventToFire);
                }
                else if (handler is Action act)
                {
                    act.Invoke();
                }
                else
                {
                    throw new ArgumentException($"This event must take {typeof(T)}");
                }
            }
        }
        
        /// <inheritdoc/>
        public void Fire(Type type)
        {
            if (!_subscribers.TryGetValue(type, out var handlers)) return;

            foreach (var handler in handlers.ToArray())
            {
                if (handler is Action action)
                {
                    action.Invoke();
                }
                else
                {
                    throw new ArgumentException($"This event should have no arguments");
                }
            }
        }
    }
}