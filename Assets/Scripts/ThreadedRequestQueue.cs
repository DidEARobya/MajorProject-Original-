using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

// Solves requests on a worker thread using a snapshot, then applies the results on the main thread
public class ThreadedRequestQueue<TRequest, TSnapshot, TResult> where TResult : class
{
    private readonly Func<TSnapshot> _CaptureSnapshot;
    private readonly Func<TRequest, TSnapshot, TResult> _Solve;
    private readonly Action<TRequest, TResult> _ApplyResult;

    private readonly ConcurrentQueue<KeyValuePair<TRequest, TResult>> _Results = new ConcurrentQueue<KeyValuePair<TRequest, TResult>>();

    private List<TRequest> _Pending = new List<TRequest>();
    private volatile bool _IsSolving = false;

    public ThreadedRequestQueue(Func<TSnapshot> captureSnapshot, Func<TRequest, TSnapshot, TResult> solve, Action<TRequest, TResult> applyResult)
    {
        _CaptureSnapshot = captureSnapshot;
        _Solve = solve;
        _ApplyResult = applyResult;
    }
    public void Enqueue(TRequest request)
    {
        _Pending.Add(request);
    }
    public void Update()
    {
        while (_Results.TryDequeue(out KeyValuePair<TRequest, TResult> result) == true)
        {
            _ApplyResult(result.Key, result.Value);
        }

        if (_IsSolving == true || _Pending.Count == 0)
        {
            return;
        }

        TSnapshot snapshot = _CaptureSnapshot();
        List<TRequest> batch = _Pending;

        _Pending = new List<TRequest>();
        _IsSolving = true;

        ThreadPool.QueueUserWorkItem((state) => { SolveBatch(batch, snapshot); });
    }
    private void SolveBatch(List<TRequest> batch, TSnapshot snapshot)
    {
        try
        {
            foreach (TRequest request in batch)
            {
                _Results.Enqueue(new KeyValuePair<TRequest, TResult>(request, TrySolve(request, snapshot)));
            }
        }
        finally
        {
            _IsSolving = false;
        }
    }
    // A null result means the request failed
    private TResult TrySolve(TRequest request, TSnapshot snapshot)
    {
        try
        {
            return _Solve(request, snapshot);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            return null;
        }
    }
}
