#nullable disable
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace MauiBlazorToolkit.Extensions
{
    public static class FileSystemUtils
    {
        // 声明一个与目标方法签名匹配的 extern 方法。
        // 第一个参数用 [UnsafeAccessorType] 指定了真正的目标类型（包含程序集名）。
        // 对于静态方法，调用时第一个参数传入 null 即可。
        [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "EnsurePhysicalPath")]
        private static extern string EnsurePhysicalPathInternal(
            [UnsafeAccessorType("Microsoft.Maui.Storage.FileSystemUtils, Microsoft.Maui.Essentials")] object? target,
            Android.Net.Uri uri,
            bool requireExtendedAccess = true);

        /// <summary>
        /// 获取 Android URI 对应的物理文件路径。
        /// </summary>
        [DynamicDependency("EnsurePhysicalPath", "Microsoft.Maui.Storage.FileSystemUtils", "Microsoft.Maui.Essentials")]
        public static string EnsurePhysicalPath(Android.Net.Uri uri, bool requireExtendedAccess = true)
        {
            // 调用时，第一个参数（代表目标类型的参数）必须传 null
            return EnsurePhysicalPathInternal(null, uri, requireExtendedAccess);
        }
    }
}
