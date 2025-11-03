using Microsoft.Win32;
using System.Diagnostics;
using System.ServiceProcess;
using System.Windows.Forms;

namespace Windows
{
    public partial class Form1 : Form
    {
        private DataGridView dataGridView1;
        private List<WingetApp> apps;
        public Form1()
        {
            InitializeComponent();
            SetupApps();
            SetupDataGridView();
        }

        private void ApplyButton_click(object sender, EventArgs e)
        {
            if (oneDriveCheckBox.Checked)
            {
                DisableOneDrive();
            }
            if(ExplorerSearchCheckBox.Checked)
            {
                DisableWebSearch();
            }
            foreach (var item in servicesCheckedListBox1.CheckedItems)
            {
                switch (item.ToString())
                {
                    case "telemetry":
                        ChangeServiceStartup("DiagTrack", ServiceStartMode.Disabled);
                        break;
                    case "updates":
                        ChangeServiceStartup("wuauserv", ServiceStartMode.Disabled);
                        break;
                    case "smthelse":
                        break;
                }
            }
            foreach (var item in apps)
            {
                if(item.Selected)
                {
                    InstallApplications(item.Id);
                }
            }
        }
        private void ChangeServiceStartup(string serviceName, ServiceStartMode mode)
        {
            try
            {
                string command = $"sc config {serviceName} start={(mode == ServiceStartMode.Disabled ? "disabled" : "auto")}";
                Process.Start(new ProcessStartInfo("cmd.exe", $"/c {command}") { Verb = "runas", CreateNoWindow = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"error modifying sevice {serviceName}: {ex.Message}");
            }
        }
        private void DisableOneDrive()
        {
            try
            {
                Process.Start(new ProcessStartInfo("cmd.exe",
                "/c taskkill /f /im OneDrive.exe & %SystemRoot%\\System32\\OneDriveSetup.exe /uninstall")
                { Verb = "runas", CreateNoWindow = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"error disabling OneDrive: {ex.Message}");
            }
        }
        private void DisableWebSearch()
        {
            try
            {
                //var key = Registry.CurrentUser.CreateSubKey(
                //    @"SOFTWARE\\Policies\\Microsoft\\Windows\\Explorer",
                //    true);

                //key.SetValue("DisableSearchBoxSuggestions", 1, RegistryValueKind.DWord);
                //key.Close();



                Process.Start(new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = "-Command \"if (-not (Test-Path HKLM:\\SOFTWARE\\Policies\\Microsoft\\Windows\\Explorer)) {New-Item HKLM:\\SOFTWARE\\Policies\\Microsoft\\Windows\\Explorer} ; Set-ItemProperty -Path HKLM:\\SOFTWARE\\Policies\\Microsoft\\Windows\\Explorer -Name DisableSearchBoxSuggestions -Value 1 -Type DWORD\"",
                    Verb = "runas"
                });

                MessageBox.Show("search in explorer Disabled. Reboot your computer.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"error while editing register: {ex.Message}");
            }
        }
        private void InstallApplications(string appName)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "winget",
                Arguments = $"install --id={appName} -e --silent",
                Verb = "runas",
                UseShellExecute = true
            });
        }

        private void SetupApps()
        {
            apps = new List<WingetApp>
            {
                new WingetApp { Name = "Google Chrome", Id = "Google.Chrome", Selected = false },
                new WingetApp { Name = "Visual Studio Code", Id = "Microsoft.VisualStudioCode", Selected = false },
                //new WingetApp { Name = "7-Zip", Id = "7zip.7zip", Selected = false },
                new WingetApp { Name = "Notepad++", Id = "Notepad++.Notepad++", Selected = false },
                new WingetApp { Name = "Git", Id = "Git.Git", Selected = false },
                new WingetApp { Name = "WinRAR", Id = "RARLab.WinRAR", Selected = false },
            };
        }

        private void SetupDataGridView()
        {
            dataGridView1 = new DataGridView
            {
                //DataSource = apps,
                //Dock = DockStyle.Top,
                //Height = 150,
                //AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

                 DataSource = apps,
                Dock = DockStyle.Top,
                Width = 350,
                //AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                //AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None,
                //RowHeadersVisible = false,
                //AllowUserToAddRows = false
            };
            dataGridView1.DataBindingComplete += (s, e) =>
            {
                dataGridView1.Columns["Selected"].HeaderText = "";
                dataGridView1.Columns["Name"].ReadOnly = true;
                dataGridView1.Columns["Id"].Visible = false;
            };

            this.Controls.Add(dataGridView1);

        }
    }
}
