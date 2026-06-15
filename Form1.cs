using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace ProcessManager_LB31
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            CreateControls();
            LoadProcesses();
        }

        private void CreateControls()
        {
            this.Text = "Менеджер процесів - Лабораторна №31";
            this.Size = new System.Drawing.Size(950, 650);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Панель з кнопками
            Panel topPanel = new Panel { Location = new System.Drawing.Point(12, 12), Size = new System.Drawing.Size(920, 45) };

            btnRefresh = new Button { Text = "🔄 Оновити список", Location = new System.Drawing.Point(10, 8), Size = new System.Drawing.Size(140, 30) };
            btnRefresh.Click += BtnRefresh_Click;

            btnExport = new Button { Text = "💾 Експорт у файл", Location = new System.Drawing.Point(160, 8), Size = new System.Drawing.Size(140, 30) };
            btnExport.Click += BtnExport_Click;

            topPanel.Controls.AddRange(new Control[] { btnRefresh, btnExport });

            // Список процесів (ListView)
            lstProcesses = new ListView { Location = new System.Drawing.Point(12, 65), Size = new System.Drawing.Size(920, 480) };
            lstProcesses.View = View.Details;
            lstProcesses.FullRowSelect = true;
            lstProcesses.MultiSelect = false;
            lstProcesses.Columns.Add("ID", 60);
            lstProcesses.Columns.Add("Назва процесу", 200);
            lstProcesses.Columns.Add("Пам'ять (МБ)", 120);
            lstProcesses.Columns.Add("Віртуальна пам'ять (МБ)", 160);
            lstProcesses.Columns.Add("Час запуску", 150);
            lstProcesses.Columns.Add("Головне вікно", 200);
            lstProcesses.ContextMenuStrip = CreateContextMenu();

            // Статус
            lblStatus = new Label { Text = "Стан: Завантаження...", Location = new System.Drawing.Point(12, 555), AutoSize = true };

            this.Controls.Add(topPanel);
            this.Controls.Add(lstProcesses);
            this.Controls.Add(lblStatus);
        }

        private ContextMenuStrip CreateContextMenu()
        {
            ContextMenuStrip menu = new ContextMenuStrip();

            ToolStripMenuItem infoItem = new ToolStripMenuItem("📋 Інформація про процес");
            infoItem.Click += InfoItem_Click;

            ToolStripMenuItem threadsItem = new ToolStripMenuItem("🧵 Потоки процесу");
            threadsItem.Click += ThreadsItem_Click;

            ToolStripMenuItem modulesItem = new ToolStripMenuItem("📦 Модулі процесу");
            modulesItem.Click += ModulesItem_Click;

            ToolStripMenuItem killItem = new ToolStripMenuItem("❌ Зупинити процес");
            killItem.Click += KillItem_Click;

            menu.Items.Add(infoItem);
            menu.Items.Add(threadsItem);
            menu.Items.Add(modulesItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(killItem);

            return menu;
        }

        private void LoadProcesses()
        {
            try
            {
                lstProcesses.Items.Clear();
                Process[] processes = Process.GetProcesses();

                foreach (Process proc in processes)
                {
                    try
                    {
                        ListViewItem item = new ListViewItem(proc.Id.ToString());
                        item.SubItems.Add(proc.ProcessName);
                        item.SubItems.Add($"{proc.WorkingSet64 / 1024 / 1024:F2}");
                        item.SubItems.Add($"{proc.VirtualMemorySize64 / 1024 / 1024:F2}");

                        try
                        {
                            item.SubItems.Add(proc.StartTime.ToString("HH:mm:ss dd.MM.yyyy"));
                        }
                        catch
                        {
                            item.SubItems.Add("-");
                        }

                        item.SubItems.Add(proc.MainWindowTitle.Length > 0 ? proc.MainWindowTitle : "-");
                        item.Tag = proc.Id;
                        lstProcesses.Items.Add(item);
                    }
                    catch { }
                }

                lblStatus.Text = $"Стан: Завантажено {lstProcesses.Items.Count} процесів";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження: " + ex.Message);
                lblStatus.Text = "Стан: Помилка завантаження";
            }
        }

        private Process GetSelectedProcess()
        {
            if (lstProcesses.SelectedItems.Count == 0)
            {
                MessageBox.Show("Виберіть процес!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            int pid = (int)lstProcesses.SelectedItems[0].Tag;
            try
            {
                return Process.GetProcessById(pid);
            }
            catch
            {
                MessageBox.Show("Процес більше не існує!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
        }

        private void InfoItem_Click(object sender, EventArgs e)
        {
            Process proc = GetSelectedProcess();
            if (proc == null) return;

            try
            {
                string info = $"=== ІНФОРМАЦІЯ ПРО ПРОЦЕС ===\r\n\r\n";
                info += $"ID: {proc.Id}\r\n";
                info += $"Назва: {proc.ProcessName}\r\n";
                info += $"Фізична пам'ять: {proc.WorkingSet64 / 1024 / 1024:F2} МБ\r\n";
                info += $"Віртуальна пам'ять: {proc.VirtualMemorySize64 / 1024 / 1024:F2} МБ\r\n";

                try
                {
                    info += $"Час запуску: {proc.StartTime}\r\n";
                }
                catch { info += $"Час запуску: Немає доступу\r\n"; }

                info += $"Головне вікно: {(proc.MainWindowTitle.Length > 0 ? proc.MainWindowTitle : "Немає")}\r\n";
                info += $"Базова пріоритет: {proc.BasePriority}\r\n";

                try
                {
                    info += $"Відповідає: {(proc.Responding ? "Так" : "Ні")}\r\n";
                }
                catch { info += $"Відповідає: Немає даних\r\n"; }

                info += $"Ім'я комп'ютера: {proc.MachineName}\r\n";

                if (proc.MainModule != null)
                {
                    info += $"\r\n=== ГОЛОВНИЙ МОДУЛЬ ===\r\n";
                    info += $"Ім'я: {proc.MainModule.ModuleName}\r\n";
                    info += $"Шлях: {proc.MainModule.FileName}\r\n";
                }

                MessageBox.Show(info, $"Інформація: {proc.ProcessName}", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка отримання інформації: " + ex.Message);
            }
        }

        private void ThreadsItem_Click(object sender, EventArgs e)
        {
            Process proc = GetSelectedProcess();
            if (proc == null) return;

            try
            {
                ProcessThreadCollection threads = proc.Threads;
                string info = $"=== ПОТОКИ ПРОЦЕСУ: {proc.ProcessName} ===\r\n";
                info += $"Всього потоків: {threads.Count}\r\n\r\n";

                int count = 0;
                foreach (ProcessThread thread in threads)
                {
                    try
                    {
                        count++;
                        info += $"├── [{count}] ID потоку: {thread.Id}\r\n";
                        info += $"│   Пріоритет: {thread.CurrentPriority}\r\n";
                        try
                        {
                            info += $"│   Час запуску: {thread.StartTime.ToShortTimeString()}\r\n";
                        }
                        catch { info += $"│   Час запуску: Немає даних\r\n"; }
                        info += $"│   Стан: {thread.ThreadState}\r\n";
                        info += $"│   Час процесора (користувача): {thread.UserProcessorTime.TotalMilliseconds:F0} мс\r\n";
                        info += $"└── Загальний час: {thread.TotalProcessorTime.TotalMilliseconds:F0} мс\r\n\r\n";
                    }
                    catch { }
                }

                ShowInfoForm("Потоки процесу", info);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void ModulesItem_Click(object sender, EventArgs e)
        {
            Process proc = GetSelectedProcess();
            if (proc == null) return;

            try
            {
                ProcessModuleCollection modules = proc.Modules;
                string info = $"=== МОДУЛІ ПРОЦЕСУ: {proc.ProcessName} ===\r\n";
                info += $"Всього модулів: {modules.Count}\r\n\r\n";

                int count = 0;
                foreach (ProcessModule module in modules)
                {
                    count++;
                    info += $"├── [{count}] Ім'я: {module.ModuleName}\r\n";
                    info += $"│   Шлях: {module.FileName}\r\n";
                    info += $"│   Розмір: {module.ModuleMemorySize / 1024} КБ\r\n";
                    info += $"└── Адреса: {module.BaseAddress}\r\n\r\n";
                }

                ShowInfoForm("Модулі процесу", info);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void KillItem_Click(object sender, EventArgs e)
        {
            Process proc = GetSelectedProcess();
            if (proc == null) return;

            DialogResult result = MessageBox.Show($"Ви дійсно хочете зупинити процес '{proc.ProcessName}' (ID: {proc.Id})?",
                "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    proc.Kill();
                    MessageBox.Show("Процес зупинено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProcesses();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка зупинки: " + ex.Message);
                }
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadProcesses();
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Текстовий файл|*.txt|CSV файл|*.csv";
            sfd.Title = "Експорт списку процесів";
            sfd.FileName = $"processes_{DateTime.Now:yyyyMMdd_HHmmss}";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter writer = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                    {
                        writer.WriteLine("ID;Назва процесу;Пам'ять (МБ);Віртуальна пам'ять (МБ);Час запуску;Головне вікно");

                        foreach (ListViewItem item in lstProcesses.Items)
                        {
                            writer.WriteLine($"{item.Text};{item.SubItems[1].Text};{item.SubItems[2].Text};{item.SubItems[3].Text};{item.SubItems[4].Text};{item.SubItems[5].Text}");
                        }
                    }
                    MessageBox.Show($"Список процесів збережено!\n{sfd.FileName}", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка збереження: " + ex.Message);
                }
            }
        }

        private void ShowInfoForm(string title, string content)
        {
            Form infoForm = new Form();
            infoForm.Text = title;
            infoForm.Size = new System.Drawing.Size(800, 550);
            infoForm.StartPosition = FormStartPosition.CenterParent;

            TextBox txtInfo = new TextBox
            {
                Location = new System.Drawing.Point(12, 12),
                Size = new System.Drawing.Size(760, 490),
                Multiline = true,
                ScrollBars = ScrollBars.Both,
                Font = new System.Drawing.Font("Consolas", 9),
                ReadOnly = true
            };
            txtInfo.Text = content;

            infoForm.Controls.Add(txtInfo);
            infoForm.ShowDialog();
        }

        // Оголошення елементів
        private ListView lstProcesses;
        private Button btnRefresh, btnExport;
        private Label lblStatus;
    }
}