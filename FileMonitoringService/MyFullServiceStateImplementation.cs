using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace FileMonitoringService
{
    public partial class MyFullServiceStateImplementation : ServiceBase
    {
        private FileSystemWatcher filemWatcher;
        private string sourceFolder;
        private string destinationFolder;
        private string logFolder;
        public MyFullServiceStateImplementation()
        {
            InitializeComponent();

             sourceFolder = ConfigurationManager.AppSettings["SourceFolder"];
             destinationFolder = ConfigurationManager.AppSettings["DestinationFolder"];
             logFolder = ConfigurationManager.AppSettings["LogFolder"];
        
            if(string.IsNullOrWhiteSpace(sourceFolder) )
            {
                sourceFolder = @"D:\FileMonitoring\Source";
                Log("SourceFolder is missing in App.config. using defalut: " +sourceFolder);
            }

            if (string.IsNullOrWhiteSpace(destinationFolder))
            {
                destinationFolder = @"D:\FileMonitoring\Destination";
                Log("DestinationFolder is missing in App.config. using defalut: " + destinationFolder);
            }

            if (string.IsNullOrWhiteSpace(logFolder))
            {
                logFolder = @"D:\FileMonitoring\LogFolder";
                Log("logFolder is missing in App.config. using defalut: " + logFolder);
            }
           

            Directory.CreateDirectory(sourceFolder);
            Directory.CreateDirectory(destinationFolder);
            Directory.CreateDirectory(logFolder);
        }
        private void Log(string message)
        {
            string logFile = Path.Combine(logFolder, "Logefile.txt");
            string Messagecontens = $"[{DateTime.Now:yyy-MM-dd hh:mm:ss} {message}]";
          
            File.AppendAllText(logFile, Messagecontens + Environment.NewLine);
       
            if(Environment.UserInteractive)
            {
                Console.WriteLine(Messagecontens);
            }
        
        }
        protected override void OnStart(string[] args)
        {
            filemWatcher = new FileSystemWatcher
            {
                Path = sourceFolder,
                Filter = "*.*",
                EnableRaisingEvents = true,
                IncludeSubdirectories = false
            };

            filemWatcher.Created += OnFileCreated;
            Log("File montoring started on folder: " +  sourceFolder); 
        }

        private void OnFileCreated(object sender, FileSystemEventArgs e)
        {
            try
            {
                Log($"File detected: {e.FullPath}");

                string newFileName = $"{Guid.NewGuid()}{Path.GetExtension(e.Name)}";
                string destinationFile = Path.Combine(destinationFolder, newFileName);

                File.Move(e.FullPath, destinationFile);

                Log($"File moved: {e.FullPath} -> {destinationFile}");
            }
            catch (Exception ex)
            {
                Log($"Error Processing file: {e.FullPath}. Exception: {ex.Message}");
            }
        }

        public void StartInconsole()
        {
            OnStart(null);
            Console.WriteLine("Press Enter to stop the service....");
            Console.ReadLine();

            OnStop();
        }

        protected override void OnStop()
        {
            filemWatcher.EnableRaisingEvents = false;
            filemWatcher.Dispose();
            Log("Service Stopped.");
        }
    }
}
