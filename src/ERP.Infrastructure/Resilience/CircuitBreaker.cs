using Microsoft.Extensions.Logging;

namespace ERP.Infrastructure.Resilience;

public class CircuitBreakerState
{
    public CircuitState State { get; set; } = CircuitState.Closed;
    public int FailureCount { get; set; }
    public int SuccessCount { get; set; }
    public DateTime? LastFailureTime { get; set; }
    public DateTime? LastSuccessTime { get; set; }
}

public enum CircuitState
{
    Closed,     // Normal operation - requests pass through
    Open,       // Failing - requests fail immediately
    HalfOpen    // Testing - allowing limited requests through
}

public enum CircuitFailureReason
{
    Timeout,
    ServerError,
    ConnectionFailed,
    RateLimited
}

public class CircuitBreakerPolicy
{
    private readonly string _name;
    private readonly int _failureThreshold;
    private readonly int _successThreshold;
    private readonly TimeSpan _timeout;
    private readonly ILogger? _logger;

    private CircuitBreakerState _state = new();
    private readonly object _lock = new();

    public CircuitBreakerPolicy(
        string name,
        int failureThreshold = 5,
        int successThreshold = 3,
        TimeSpan? timeout = null,
        ILogger? logger = null)
    {
        _name = name;
        _failureThreshold = failureThreshold;
        _successThreshold = successThreshold;
        _timeout = timeout ?? TimeSpan.FromSeconds(30);
        _logger = logger;
    }

    public CircuitState CurrentState
    {
        get
        {
            lock (_lock)
            {
                if (_state.State == CircuitState.Open && ShouldTransitionToHalfOpen())
                {
                    _state.State = CircuitState.HalfOpen;
                    _logger?.LogInformation("Circuit breaker {Name} transitioned to HalfOpen", _name);
                }
                return _state.State;
            }
        }
    }

    public async Task<T> ExecuteAsync<T>(Func<CancellationToken, Task<T>> action, CancellationToken cancellationToken = default)
    {
        var state = CurrentState;

        if (state == CircuitState.Open)
        {
            throw new CircuitBreakerOpenException(
                $"Circuit breaker '{_name}' is open. Failures: {_state.FailureCount}, Threshold: {_failureThreshold}");
        }

        try
        {
            var result = await action(cancellationToken);
            OnSuccess();
            return result;
        }
        catch (Exception ex)
        {
            OnFailure(GetFailureReason(ex));
            throw;
        }
    }

    public async Task ExecuteAsync(Func<CancellationToken, Task> action, CancellationToken cancellationToken = default)
    {
        await ExecuteAsync(async ct =>
        {
            await action(ct);
            return true;
        }, cancellationToken);
    }

    private void OnSuccess()
    {
        lock (_lock)
        {
            _state.SuccessCount++;
            _state.LastSuccessTime = DateTime.UtcNow;

            if (_state.State == CircuitState.HalfOpen && _state.SuccessCount >= _successThreshold)
            {
                _state.State = CircuitState.Closed;
                _state.FailureCount = 0;
                _state.SuccessCount = 0;
                _logger?.LogInformation("Circuit breaker {Name} transitioned to Closed", _name);
            }
        }
    }

    private void OnFailure(CircuitFailureReason reason)
    {
        lock (_lock)
        {
            _state.FailureCount++;
            _state.LastFailureTime = DateTime.UtcNow;

            if (_state.State == CircuitState.HalfOpen)
            {
                _state.State = CircuitState.Open;
                _state.SuccessCount = 0;
                _logger?.LogWarning("Circuit breaker {Name} reopened after half-open failure", _name);
            }
            else if (_state.FailureCount >= _failureThreshold)
            {
                _state.State = CircuitState.Open;
                _logger?.LogWarning(
                    "Circuit breaker {Name} opened after {FailureCount} failures",
                    _name, _state.FailureCount);
            }
        }
    }

    private bool ShouldTransitionToHalfOpen()
    {
        return _state.LastFailureTime.HasValue &&
               DateTime.UtcNow - _state.LastFailureTime.Value >= _timeout;
    }

    private static CircuitFailureReason GetFailureReason(Exception ex)
    {
        return ex switch
        {
            TimeoutException => CircuitFailureReason.Timeout,
            HttpRequestException => CircuitFailureReason.ConnectionFailed,
            _ => CircuitFailureReason.ServerError
        };
    }
}

public class CircuitBreakerOpenException : Exception
{
    public CircuitBreakerOpenException(string message) : base(message) { }
}

public static class CircuitBreakerFactory
{
    private static readonly Dictionary<string, CircuitBreakerPolicy> _breakers = new();
    private static readonly object _lock = new();

    public static CircuitBreakerPolicy GetOrCreate(
        string name,
        int failureThreshold = 5,
        int successThreshold = 3,
        TimeSpan? timeout = null,
        ILogger? logger = null)
    {
        lock (_lock)
        {
            if (!_breakers.TryGetValue(name, out var breaker))
            {
                breaker = new CircuitBreakerPolicy(name, failureThreshold, successThreshold, timeout, logger);
                _breakers[name] = breaker;
            }
            return breaker;
        }
    }

    public static void Reset(string name)
    {
        lock (_lock)
        {
            if (_breakers.TryGetValue(name, out var breaker))
            {
                breaker.GetType().GetField("_state", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?
                    .SetValue(breaker, new CircuitBreakerState());
            }
        }
    }
}