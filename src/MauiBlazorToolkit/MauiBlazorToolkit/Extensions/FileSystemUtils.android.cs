#nullable disable
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using AndroidUri = Android.Net.Uri;

namespace MauiBlazorToolkit.Extensions
{
    public static class FileSystemUtils
    {
        static readonly Type _fileSystemUtilsType = typeof(FileSystem).Assembly.GetType("Microsoft.Maui.Storage.FileSystemUtils")
            ?? throw new Exception("FileSystemUtils type not found.");

        [DynamicDependency("EnsurePhysicalPath", "Microsoft.Maui.Storage.FileSystemUtils", "Microsoft.Maui.Essentials")]
        static readonly MethodInfo _ensurePhysicalPathMethod = _fileSystemUtilsType.GetMethod("EnsurePhysicalPath", BindingFlags.NonPublic | BindingFlags.Static)
            ?? throw new Exception("EnsurePhysicalPath method not found.");

        public static string EnsurePhysicalPath(AndroidUri uri, bool requireExtendedAccess = true)
        {
            return _ensurePhysicalPathMethod.Invoke(null, new object[] { uri, requireExtendedAccess }) as string;
        }
    }
}
