using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.IO;
namespace FileMonitoringService
{
    public class FolderMonitoring
    {
        static string SourceFolder = ConfigurationManager.AppSettings["SourceFolder"];
        static string DestinationFolder = ConfigurationManager.AppSettings["DestinationFolder"];
        static string LogFolder = ConfigurationManager.AppSettings["LogFolder"];
        private static string GetGUID()
        {
             string  guid =  Guid.NewGuid().ToString();
            return guid;


        }


        private static string ReNameFileName(string SourcePath)
        {
            string extension  = Path.GetExtension(SourcePath);
            return GetGUID() + extension;
        }

         public static void MoveFile(string SourceFolder,string Destinationfail)
          {
            foreach (var file in Directory.GetFiles(SourceFolder))
            {
                try
                {
                    string Fullpath = Path.GetFullPath(file);

                    Log($"File detected: " + Fullpath);

                    string ReNameFile = ReNameFileName(file);
                    string  Destinationfails = Path.Combine(Destinationfail, ReNameFile);



                    if (File.Exists(Destinationfails))
                    {
                        Log($"[Warning] File already exists in destination: {Destinationfails}");
                        continue;
                    }
                    File.Move(file, Destinationfails);
                    Log($"File moved:  + {Fullpath} -> {Destinationfails} ");

                    File.Delete(file);

                }
                catch (Exception ex)
                {
                    Log($"[Error] Failed to move file {file}. Reason: {ex.Message}");
                }

            }
        }

        static void DirectoryExists( string pathFolder)
        {
            if (!Directory.Exists(pathFolder))
            {
                Directory.CreateDirectory(pathFolder);
            }
        }
        public static void FileSystemWatcher()
        {
            DirectoryExists(SourceFolder);
            DirectoryExists(DestinationFolder);
           

            foreach(var directory in Directory.GetDirectories(SourceFolder))
            {
                string dirName = Path.GetFileName(directory); // اسم المجلد فقط
                string destPath = Path.Combine(DestinationFolder, dirName);

                DirectoryExists(destPath);
                MoveFile(Path.GetFullPath(directory), destPath);

                Directory.Delete(directory);
            }

            MoveFile(SourceFolder, DestinationFolder);
        }
        public static void Log(string message)
        {
            string logFile = Path.Combine(LogFolder ,"Logefile.txt") ;
            string Messagecontens = $"[{DateTime.Now:yyy-mm-dd hh:mm:ss} {message}]";
            File.AppendAllText(logFile, Messagecontens + Environment.NewLine);
        }

    }
}
