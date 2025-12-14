using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace GPCommon
{
    public static class FilePathUtils
    {
        /// <summary>
        /// return path that can be processed with 'Resources.Load'
        /// </summary>
        public static string ToUnityResPath(this string path)
        {
            var keyword = "Resources";
            var relativePathStartIndex = path.IndexOf(keyword, StringComparison.Ordinal);

            // Note that it doesn't include 'Resources' keyword
            var relativePath = path.Substring(relativePathStartIndex + keyword.Length + 1);

            var i = relativePath.IndexOf('.');
            var withoutExtension = i != -1 ? relativePath.Substring(0, i) : relativePath;

            var result = withoutExtension.Replace('\\', '/');
            return result;
        }

        /// <summary>
        /// return path that can be processed with 'AssetDatabase.LoadAssetAtPath
        /// </summary>
        public static string ToUnityAssetsPath(this string path)
        {
            if (string.IsNullOrEmpty(path)) return null;

            var relativePathStartIndex = path.IndexOf("Assets", StringComparison.Ordinal);
            if (relativePathStartIndex == -1) return null;

            var relativePath = path.Substring(relativePathStartIndex);

            var result = relativePath.Replace('\\', '/');

            return result;
        }


        /// <summary>
        /// return path that relative to unity project folder
        /// </summary>
        public static string ToUnityProjRelativePath(this string filePath)
        {
            return filePath.GetRelativePath(Environment.CurrentDirectory, "/");
        }

        /// <summary>
        /// return absolute path that can be processed with System.IO API
        /// </summary>
        public static string ToAbsolutePath(this string path)
        {
            if (string.IsNullOrEmpty(path)) return null;

            var currentDirectory = Environment.CurrentDirectory.Replace('\\', '/');
            var fullPath = currentDirectory + "/" + path;
            return fullPath;
        }

        /// <summary>
        /// return parent folder name
        /// </summary>
        public static string GetParentFolderName(this string path)
        {
            var pathFragment = path.Split('/', '\\');
            var r = pathFragment.Length >= 2 ? pathFragment[pathFragment.Length - 2] : null;
            return r;
        }

        /// <summary>
        /// return parent folder path
        /// </summary>
        public static string GetParentFolderPath(this string path, string separator = "/")
        {
            var pathFragment = path.Split('/', '\\');
            return pathFragment.Length < 2
                ? null
                : string.Join(separator, pathFragment.ToList().Take(pathFragment.Length - 1));
        }

        /// <summary>
        /// return parent folder path
        /// </summary>
        public static List<string> GetAllParentFolderPath(this string path, string separator = "/")
        {
            var result = new List<string>();
            var t = path;

            while (!string.IsNullOrEmpty(t = t.GetParentFolderPath(separator)))
                result.Add(t);

            return result;
        }

        /// <summary>
        /// Support '|' to split multiple search pattern
        /// </summary>
        public static string[] SearchFiles(this string path, string searchPattern,
            SearchOption searchOption = SearchOption.AllDirectories)
        {
            var searchPatterns = searchPattern.Split('|');
            var files = new List<string>();
            foreach (var sp in searchPatterns)
                files.AddRange(Directory.GetFiles(path, sp, searchOption));

            files.Sort();
            return files.ToArray();
        }

        /// <summary>
        /// return relative path of filePath in a folder
        /// </summary>
        public static string GetRelativePath(this string filePath, string folder, string separator = "/")
        {
            if (!filePath.Contains(folder))
                throw new Exception($"{filePath} not contain {folder}");

            var t = folder;

            if (!folder.EndsWith(separator))
                t += separator;

            var relativePath = filePath.Substring(t.Length);
            return relativePath;
        }
    }
}