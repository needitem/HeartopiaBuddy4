using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
class Program {
  static void Main(string[] args) {
    var path=args[0];
    var dir=Path.GetDirectoryName(path)!;
    var alc=new AssemblyLoadContext("scan", true);
    alc.Resolving += (ctx,name) => {
      var candidate=Path.Combine(dir, name.Name + ".dll");
      return File.Exists(candidate) ? ctx.LoadFromAssemblyPath(candidate) : null;
    };
    var asm=alc.LoadFromAssemblyPath(path);
    var hits=asm.GetTypes().Where(t => t.FullName != null && t.FullName.IndexOf("fish", StringComparison.OrdinalIgnoreCase) >= 0 || t.Name.IndexOf("fishing", StringComparison.OrdinalIgnoreCase) >= 0).ToList();
    foreach (var t in hits.OrderBy(t => t.FullName).Take(200)) {
      Console.WriteLine("TYPE " + t.FullName);
      foreach (var m in t.GetMethods(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static|BindingFlags.DeclaredOnly).Where(m => m.Name.IndexOf("fish", StringComparison.OrdinalIgnoreCase) >=0 || m.Name.IndexOf("fishing", StringComparison.OrdinalIgnoreCase) >=0).Take(20))
        Console.WriteLine("  M " + m.Name);
      foreach (var f in t.GetFields(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static|BindingFlags.DeclaredOnly).Where(f => f.Name.IndexOf("fish", StringComparison.OrdinalIgnoreCase) >=0 || f.Name.IndexOf("fishing", StringComparison.OrdinalIgnoreCase) >=0).Take(20))
        Console.WriteLine("  F " + f.Name + " : " + f.FieldType.Name);
      foreach (var p in t.GetProperties(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static|BindingFlags.DeclaredOnly).Where(p => p.Name.IndexOf("fish", StringComparison.OrdinalIgnoreCase) >=0 || p.Name.IndexOf("fishing", StringComparison.OrdinalIgnoreCase) >=0).Take(20))
        Console.WriteLine("  P " + p.Name + " : " + p.PropertyType.Name);
    }
  }
}
