namespace ERP.Domain.Common;

public abstract class ValueObject<T> where T : ValueObject<T>
{
    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (obj.GetType() != GetType()) return false;

        return EqualsCore((T)obj);
    }

    public override int GetHashCode()
    {
        return GetEqualityComponents()
            .Select(x => x?.GetHashCode() ?? 0)
            .Aggregate((x, y) => x ^ y);
    }

    protected abstract IEnumerable<object?> GetEqualityComponents();

    protected virtual bool EqualsCore(T? other)
    {
        if (other is null) return false;

        using var thisComponents = GetEqualityComponents().GetEnumerator();
        using var otherComponents = other.GetEqualityComponents().GetEnumerator();

        while (thisComponents.MoveNext())
        {
            if (!otherComponents.MoveNext()) return false;
            if (!Equals(thisComponents.Current, otherComponents.Current)) return false;
        }

        return !otherComponents.MoveNext();
    }

    public static bool operator ==(ValueObject<T>? left, ValueObject<T>? right)
    {
        if (left is null && right is null) return true;
        if (left is null || right is null) return false;

        return left.Equals(right);
    }

    public static bool operator !=(ValueObject<T>? left, ValueObject<T>? right)
    {
        return !(left == right);
    }
}