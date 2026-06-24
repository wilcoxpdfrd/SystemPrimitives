using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace AllVerge.SystemPrimitives.Net
{
    public class FileSystemUtils
    {
        /// <summary>
        /// Recursively scans <paramref name="directoryPath"/> and populates <paramref name="foundFiles"/> 
        /// with the files found given <paramref name="searchPattern"/>.
        /// </summary>
        /// <param name="directoryPath">The relative or absolute path to the directory to search. 
        /// This string is not case-sensitive
        /// </param>
        /// <param name="searchPattern">The search string to match against the names of files in path. 
        /// This parameter can contain a combination of valid literal path and wildcard (* and ?) characters,
        /// but it doesn't support regular expressions.
        /// </param>
        /// <param name="foundFiles"></param>
        public static void Scan(string directoryPath, string searchPattern, List<String> foundFiles)
        {
            foreach (string file in Directory.GetFiles(directoryPath, searchPattern))
            {
                foundFiles.Add(Path.Combine(directoryPath, file));
            }
            foreach (string directoryChildPath in Directory.GetDirectories(directoryPath))
            {
                Scan(directoryChildPath, searchPattern, foundFiles);
            }
        }

        /// <summary>
        /// Copies the files in the <paramref name="directoryPath"/> structure, to the <paramref name="targetDirectory"/>.
        /// </summary>
        /// <param name="directoryPath"></param>
        /// <param name="targetDirectory"></param>
        /// <param name="recursive"></param>
        /// <param name="overwrite"></param>
        /// <exception cref="DirectoryNotFoundException"></exception>
        public static void Copy(string directoryPath, string targetDirectory, bool recursive = true, bool overwrite = true)
        {
            DirectoryInfo directory = new DirectoryInfo(directoryPath);
            DirectoryInfo[] subDirectories = directory.GetDirectories();

            // If the source directory does not exist, throw an exception.
            if (!directory.Exists)
            {
                throw new DirectoryNotFoundException(
                    "Source directory does not exist or could not be found: "
                    + directoryPath);
            }

            // If the destination directory does not exist, create it.
            if (!Directory.Exists(targetDirectory))
            {
                Directory.CreateDirectory(targetDirectory);
            }

            // Get the file contents of the directory to copy.
            FileInfo[] files = directory.GetFiles();

            foreach (FileInfo file in files)
            {
                // Create the path to the new copy of the file.
                string targetFile = Path.Combine(targetDirectory, file.Name);

                // Copy the file.
                file.CopyTo(targetFile, overwrite);
            }

            // If copySubDirs is true, copy the subdirectories.
            if (recursive)
            {
                foreach (DirectoryInfo subDirectory in subDirectories)
                {
                    // Create the subdirectory.
                    string subTargetPath = Path.Combine(targetDirectory, subDirectory.Name);

                    // Copy the subdirectories.
                    Copy(subDirectory.FullName, subTargetPath, recursive);
                }
            }
        }

        /// <summary>
        /// Gets the full path for <paramref name="relativePath"/>, relative to the current working directory.
        /// </summary>
        /// <param name="relativePath"></param>
        /// <returns></returns>
        public static string GetFullPath(string relativePath)
        {
            return Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), relativePath));
        }
    }
}
