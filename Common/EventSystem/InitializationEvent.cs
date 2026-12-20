using System;
using System.Collections.Generic;
using UnityEngine;

public class InitializationEvent
{
    private readonly List<Action> _pendingCallbacks = new();
    private bool _isInitialized;

    public void SetReady()
    {
        Debug.Assert(!_isInitialized, "Already initialized!");

        for (var index = 0; index < _pendingCallbacks.Count; index++)
        {
            var callback = _pendingCallbacks[index];
            callback.Invoke();
        }

        _pendingCallbacks.Clear();
        _isInitialized = true;
    }

    public void CallWhenReady(Action callback)
    {
        if (_isInitialized) callback.Invoke();
        else _pendingCallbacks.Add(callback);
    }

    public void Clear()
    {
        _pendingCallbacks.Clear();
        _isInitialized = false;
    }

    public static implicit operator bool (InitializationEvent v) => v._isInitialized;
}

public class InitializationEvent<T>
{
    private T _source;

    private readonly List<Action<T>> _pendingCallbacks = new();
    private bool _isInitialized;

    public void SetReady(T sourceRef)
    {
        Debug.Assert(!_isInitialized, "Already initialized!");

        _source = sourceRef;

        for (var index = 0; index < _pendingCallbacks.Count; index++)
        {
            var callback = _pendingCallbacks[index];
            callback.Invoke(_source);
        }

        _pendingCallbacks.Clear();
        _isInitialized = true;
    }

    public void CallWhenReady(Action<T> callback)
    {
        if (_isInitialized) callback.Invoke(_source);
        else _pendingCallbacks.Add(callback);
    }

    public void Clear()
    {
        _pendingCallbacks.Clear();
        _isInitialized = false;
    }

    public static implicit operator bool (InitializationEvent<T> v) => v._isInitialized;
}