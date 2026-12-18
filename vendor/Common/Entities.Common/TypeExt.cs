namespace Entities.Common;

public static class TypeExt
{
    public static bool IsAssignableTo<T>(this Type t)
    {
        ArgumentNullException.ThrowIfNull(t);
        return typeof(T).IsAssignableFrom(t);
    }
}
