using System;
using System.Configuration;
using System.IO;
using System.Web;

namespace CG_Dashboard
{
    internal static class UploadStorageHelper
    {
        private const string DefaultUploadsRoot = @"C:\Uploads";

        public static string GetUploadsRootPath()
        {
            string configured = ConfigurationManager.AppSettings["UploadsRootPath"];
            string root = string.IsNullOrWhiteSpace(configured) ? DefaultUploadsRoot : configured.Trim();
            return Path.GetFullPath(root);
        }

        /// <summary>
        /// Maps a relative upload path (e.g. "~/Uploads/CoastGuardGenerals/2026/12/")
        /// to the configured external uploads directory (default: C:\Uploads).
        /// </summary>
        public static string MapUploadPath(string relativePath)
        {
            string root = GetUploadsRootPath();
            string trimmed = (relativePath ?? string.Empty).Trim().Replace('/', Path.DirectorySeparatorChar);
            if (trimmed.StartsWith("~" + Path.DirectorySeparatorChar, StringComparison.Ordinal))
                trimmed = trimmed.Substring(2);
            else if (trimmed.StartsWith("~", StringComparison.Ordinal))
                trimmed = trimmed.Substring(1).TrimStart(Path.DirectorySeparatorChar);

            if (trimmed.Equals("Uploads", StringComparison.OrdinalIgnoreCase))
                trimmed = string.Empty;
            else if (trimmed.StartsWith("Uploads" + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                trimmed = trimmed.Substring("Uploads".Length + 1);

            string combined = string.IsNullOrEmpty(trimmed) ? root : Path.Combine(root, trimmed);
            string fullPath = Path.GetFullPath(combined);

            if (!IsInsideDirectory(fullPath, root))
                throw new InvalidOperationException("Upload path escapes the configured uploads root.");

            return fullPath;
        }

        /// <summary>
        /// Resolves an existing file from a stored relative path, checking the external uploads root first
        /// and falling back to the legacy app-root ~/Uploads folder for pre-migration files.
        /// </summary>
        public static string ResolveExistingFilePath(HttpServerUtility server, string storedRelativePath, string allowedSubfolderPrefix)
        {
            if (string.IsNullOrWhiteSpace(storedRelativePath))
                return null;

            string externalFile = MapUploadPath(storedRelativePath);
            string externalAllowedRoot = string.IsNullOrEmpty(allowedSubfolderPrefix)
                ? GetUploadsRootPath()
                : MapUploadPath("~/Uploads/" + allowedSubfolderPrefix.Trim('/') + "/");

            if (IsInsideDirectory(externalFile, externalAllowedRoot) && File.Exists(externalFile))
                return externalFile;

            if (server != null)
            {
                string legacyAllowedRoot = string.IsNullOrEmpty(allowedSubfolderPrefix)
                    ? Path.GetFullPath(server.MapPath("~/Uploads/"))
                    : Path.GetFullPath(server.MapPath("~/Uploads/" + allowedSubfolderPrefix.Trim('/') + "/"));
                string legacyFile = Path.GetFullPath(server.MapPath(storedRelativePath));
                if (IsInsideDirectory(legacyFile, legacyAllowedRoot) && File.Exists(legacyFile))
                    return legacyFile;
            }

            return null;
        }

        public static bool IsInsideDirectory(string path, string rootDirectory)
        {
            string fullPath = Path.GetFullPath(path);
            string normalizedRoot = Path.GetFullPath(rootDirectory).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            return fullPath.StartsWith(normalizedRoot, StringComparison.OrdinalIgnoreCase)
                || string.Equals(fullPath.TrimEnd(Path.DirectorySeparatorChar), normalizedRoot.TrimEnd(Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase);
        }
    }
}
