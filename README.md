# File Monitoring Service

Welcome again to my journey in learning programming ✨  
This project is a **Windows Service for file monitoring** that runs in the background for long periods without interruption and without direct user intervention.

---

## 📌 Project Workflow
The service works through several stages:

1. **Monitoring the Source Folder**  
   - Uses the built-in `FileSystemWatcher` class to continuously watch the source directory.  
   - When a new file is created, it is detected automatically.

2. **Renaming with GUID**  
   - Each new file is renamed with a unique GUID to avoid duplication.

3. **Moving the File**  
   - The renamed file is then moved from the source folder to the destination folder.

4. **Logging Events**  
   - All events are logged into a log file, including:
     - Service started
     - Service stopped
     - New file detected
     - File moved successfully or error occurred

5.**Deployment Requirements**
 
  Include an Installer Class (ProjectInstaller.cs) to prepare the service for deployment.
  Set the service name to FileMonitoringService.
  Set the service startup type to Automatic.
  Provide installation and uninstallation steps using InstallUtil.
---

## 🛠️ Testing Before Deployment
Before publishing the service as a **Windows Service**, I first built a **Console Application** version to test the logic.  
This allowed me to see the results directly in the console, handle errors, and ensure the service worked correctly before deployment.

---

## ✅ Summary
This project demonstrates:
- How to use `FileSystemWatcher` for file monitoring.
- How to rename and move files automatically.
- How to implement logging for service events.
- How to test using a Console Application before deploying as a Windows Service.
