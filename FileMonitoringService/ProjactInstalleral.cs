using System.ComponentModel;
using System.Configuration.Install;
using System.Linq;
using System.ServiceProcess;


namespace FileMonitoringService
{
    [RunInstaller(true)]
    public partial class ProjactInstalleral : Installer
    {
        ServiceProcessInstaller serviceProcessInstaller = new ServiceProcessInstaller();
        ServiceInstaller ServiceInstaller = new ServiceInstaller();

        public ProjactInstalleral()
        {
            InitializeComponent();

            serviceProcessInstaller = new ServiceProcessInstaller
            {
                Account = ServiceAccount.LocalSystem
            };

            ServiceInstaller = new ServiceInstaller
            {

                ServiceName = "FileMonitoringService",
                DisplayName = "File Monitoring Service",
                StartType = ServiceStartMode.Automatic,
                Description = "File Monitoring Service and Move it to ather path",
                ServicesDependedOn = new string[] { "RpcSs" ,"EventLog" , "LanmanWorkstastion"}
            };
            Installers .Add(ServiceInstaller);
            Installers.Add(serviceProcessInstaller);
        }
       
       
    }
}
