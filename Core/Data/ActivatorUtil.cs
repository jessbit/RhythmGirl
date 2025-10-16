using System;

public static class ActivatorUtil
{
        public static T CreateInstance<T>(Type type)
        {
                T instance = (T)Activator.CreateInstance(type ?? throw new InvalidCastException());
                return instance;
        }

        public static T CreateInstance<T>(Type type, params object[] args)
        {
                T instance = (T)Activator.CreateInstance(type ?? throw new InvalidCastException(),args);
                return instance;
        }

        public static Type GetType(string typeName)
        {
                return Type.GetType(typeName);
        }
}
