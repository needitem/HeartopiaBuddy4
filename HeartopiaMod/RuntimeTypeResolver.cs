using System;
using System.Collections.Generic;
using System.Reflection;

namespace HeartopiaMod;

internal static class RuntimeTypeResolver
{
	private static readonly Dictionary<string, Type> typeCache = new Dictionary<string, Type>(StringComparer.Ordinal);

	private static readonly HashSet<string> missingTypeCache = new HashSet<string>(StringComparer.Ordinal);

	private static int cachedAssemblyCount = -1;

	public static Type Find(string fullName)
	{
		if (string.IsNullOrWhiteSpace(fullName))
		{
			return null;
		}
		if (typeCache.TryGetValue(fullName, out Type value) && value != null)
		{
			return value;
		}
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		if (assemblies.Length != cachedAssemblyCount)
		{
			missingTypeCache.Clear();
			cachedAssemblyCount = assemblies.Length;
		}
		if (missingTypeCache.Contains(fullName))
		{
			return null;
		}
		for (int i = 0; i < assemblies.Length; i++)
		{
			try
			{
				Type type = assemblies[i].GetType(fullName, throwOnError: false, ignoreCase: false);
				if (type != null)
				{
					typeCache[fullName] = type;
					return type;
				}
			}
			catch
			{
			}
		}
		missingTypeCache.Add(fullName);
		return null;
	}

	public static Type[] TryGetTypes(Assembly assembly)
	{
		if (assembly == null)
		{
			return Array.Empty<Type>();
		}
		try
		{
			return assembly.GetTypes();
		}
		catch (ReflectionTypeLoadException ex)
		{
			if (ex.Types == null)
			{
				return Array.Empty<Type>();
			}
			int num = 0;
			Type[] types = ex.Types;
			for (int i = 0; i < types.Length; i++)
			{
				if (types[i] != null)
				{
					num++;
				}
			}
			if (num == 0)
			{
				return Array.Empty<Type>();
			}
			Type[] array = new Type[num];
			int num2 = 0;
			for (int j = 0; j < types.Length; j++)
			{
				if (types[j] != null)
				{
					array[num2++] = types[j];
				}
			}
			return array;
		}
		catch
		{
			return Array.Empty<Type>();
		}
	}
}
