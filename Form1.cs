using System;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Windows.Forms;


namespace lb28_oop_Ivashchenko
{
    public partial class Form1 : Form
    {
        private string currentPath = "";
        private string currentTextFile = "";
        public Form1()
        {
            InitializeComponent();
        }
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
                return;

            string selectedName = listView1.SelectedItems[0].Text;
            string fullPath = Path.Combine(currentPath, selectedName);

            if (File.Exists(fullPath))
            {
                FileInfo file = new FileInfo(fullPath);

                txtFileName.Text = file.Name;
                txtFileType.Text = file.Extension;
                txtFileSize.Text = file.Length.ToString() + " байт";
                txtFullPath.Text = file.FullName;
                txtCreatedDate.Text = file.CreationTime.ToString();
                txtModifiedDate.Text = file.LastWriteTime.ToString();
                txtAttributes.Text = file.Attributes.ToString();

                hideMenu.Checked =
    file.Attributes.HasFlag(FileAttributes.Hidden);

                readOnlyMenu.Checked =
                    file.Attributes.HasFlag(FileAttributes.ReadOnly);

                if (file.Attributes.HasFlag(FileAttributes.ReadOnly))
                    richTextBox1.ReadOnly = true;
                else
                    richTextBox1.ReadOnly = false;


                string ext = file.Extension.ToLower();

                if (ext == ".jpg" ||
                    ext == ".jpeg" ||
                    ext == ".png" ||
                    ext == ".bmp" ||
                    ext == ".gif")
                {
                    pictureBox1.Image = Image.FromFile(fullPath);
                }
                else
                {
                    pictureBox1.Image = null;
                }
                if (ext == ".txt")
                {
                    richTextBox1.Text = File.ReadAllText(fullPath);
                    currentTextFile = fullPath;
                }
                else
                {
                    richTextBox1.Clear();
                    currentTextFile = "";
                }
            }
            else if (Directory.Exists(fullPath))
            {
                DirectoryInfo dir = new DirectoryInfo(fullPath);

                txtFileName.Text = dir.Name;
                txtFileType.Text = "Каталог";
                txtFileSize.Text = "-";
                txtFullPath.Text = dir.FullName;
                txtCreatedDate.Text = dir.CreationTime.ToString();
                txtModifiedDate.Text = dir.LastWriteTime.ToString();
                txtAttributes.Text = dir.Attributes.ToString();

                hideMenu.Checked =
    dir.Attributes.HasFlag(FileAttributes.Hidden);

                readOnlyMenu.Checked =
                    dir.Attributes.HasFlag(FileAttributes.ReadOnly);

                pictureBox1.Image = null;
                richTextBox1.Clear();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            treeView1.Nodes.Clear();

            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                TreeNode node = new TreeNode(drive.Name);

                node.Tag = drive.Name;

                treeView1.Nodes.Add(node);
            }
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            listView1.Items.Clear();

            string path = e.Node.Tag.ToString();
            currentPath = path;
            try
            {
                DriveInfo drive = new DriveInfo(path);

                txtFileName.Text = drive.Name;
                txtFileType.Text = "Локальний диск";

                if (drive.IsReady)
                {
                    txtFileSize.Text =
                        (drive.TotalSize / 1024 / 1024 / 1024).ToString() + " ГБ";

                    txtFullPath.Text = drive.RootDirectory.FullName;

                    txtCreatedDate.Text = "-";

                    txtModifiedDate.Text =
                        (drive.AvailableFreeSpace / 1024 / 1024 / 1024).ToString() + " ГБ вільно";
                }

                pictureBox1.Image = null;
                richTextBox1.Clear();
            }
            catch
            {
            }
            try
            {
                DirectoryInfo dir = new DirectoryInfo(path);

                foreach (DirectoryInfo folder in dir.GetDirectories())
                {
                    ListViewItem item = new ListViewItem(folder.Name);

                    item.SubItems.Add("Папка");
                    item.SubItems.Add("");

                    item.Tag = folder.FullName;

                    listView1.Items.Add(item);
                }

                foreach (FileInfo file in dir.GetFiles())
                {
                    ListViewItem item = new ListViewItem(file.Name);

                    item.SubItems.Add(file.Extension);
                    item.SubItems.Add(file.Length.ToString());

                    item.Tag = file.FullName;

                    listView1.Items.Add(item);
                }
            }

            catch
            {
                MessageBox.Show("Немає доступу до каталогу");
            }
        }


        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
                return;

            string selectedName = listView1.SelectedItems[0].Text;
            string newPath = Path.Combine(currentPath, selectedName);

            if (Directory.Exists(newPath))
            {
                currentPath = newPath;

                listView1.Items.Clear();

                try
                {
                    DirectoryInfo dir = new DirectoryInfo(currentPath);

                    foreach (DirectoryInfo folder in dir.GetDirectories())
                    {
                        ListViewItem item = new ListViewItem(folder.Name);

                        item.SubItems.Add("Папка");
                        item.SubItems.Add("");

                        listView1.Items.Add(item);
                    }

                    foreach (FileInfo file in dir.GetFiles())
                    {
                        ListViewItem item = new ListViewItem(file.Name);

                        item.SubItems.Add(file.Extension);
                        item.SubItems.Add(file.Length.ToString());

                        listView1.Items.Add(item);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            try
            {
                DirectoryInfo parent = Directory.GetParent(currentPath);

                if (parent == null)
                    return;

                currentPath = parent.FullName;

                DirectoryInfo dirInfo = new DirectoryInfo(currentPath);

                txtFileName.Text = dirInfo.Name;
                txtFileType.Text = "Каталог";
                txtFileSize.Text = "-";
                txtFullPath.Text = dirInfo.FullName;
                txtCreatedDate.Text = dirInfo.CreationTime.ToString();
                txtModifiedDate.Text = dirInfo.LastWriteTime.ToString();

                pictureBox1.Image = null;
                richTextBox1.Clear();

                listView1.Items.Clear();

                DirectoryInfo dir = new DirectoryInfo(currentPath);

                foreach (DirectoryInfo folder in dir.GetDirectories())
                {
                    ListViewItem item = new ListViewItem(folder.Name);

                    item.SubItems.Add("Папка");
                    item.SubItems.Add("");

                    listView1.Items.Add(item);
                }

                foreach (FileInfo file in dir.GetFiles())
                {
                    ListViewItem item = new ListViewItem(file.Name);

                    item.SubItems.Add(file.Extension);
                    item.SubItems.Add(file.Length.ToString());

                    listView1.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void groupBoxInfo_Enter(object sender, EventArgs e)
        {

        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();

            string fileFilter = txtFileFilter.Text.ToLower();
            string folderFilter = txtFolderFilter.Text.ToLower();

            try
            {
                DirectoryInfo dir = new DirectoryInfo(currentPath);

                foreach (DirectoryInfo folder in dir.GetDirectories())
                {
                    if (folder.Name.ToLower().Contains(folderFilter))
                    {
                        ListViewItem item = new ListViewItem(folder.Name);

                        item.SubItems.Add("Папка");
                        item.SubItems.Add("");

                        item.Tag = folder.FullName;

                        listView1.Items.Add(item);
                    }
                }

                foreach (FileInfo file in dir.GetFiles())
                {
                    if (file.Name.ToLower().Contains(fileFilter))
                    {
                        ListViewItem item = new ListViewItem(file.Name);

                        item.SubItems.Add(file.Extension);
                        item.SubItems.Add(file.Length.ToString());

                        item.Tag = file.FullName;

                        listView1.Items.Add(item);
                    }
                }
            }
            catch
            {
                MessageBox.Show("Помилка фільтрації");
            }
        }

        private void приховатиToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void createFolderMenu_Click(object sender, EventArgs e)
        {
            InputForm form = new InputForm();

            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string newFolderPath =
                        Path.Combine(currentPath, form.InputText);

                    Directory.CreateDirectory(newFolderPath);

                    MessageBox.Show("Папку створено");

                    treeView1_AfterSelect(
                        treeView1,
                        new TreeViewEventArgs(treeView1.SelectedNode));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void deleteFolderMenu_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Оберіть папку");
                return;
            }

            string folderPath =
                Path.Combine(currentPath,
                listView1.SelectedItems[0].Text);

            if (!Directory.Exists(folderPath))
            {
                MessageBox.Show("Обраний об'єкт не є папкою");
                return;
            }

            try
            {
                Directory.Delete(folderPath, true);

                MessageBox.Show("Папку видалено");

                treeView1_AfterSelect(
                    treeView1,
                    new TreeViewEventArgs(treeView1.SelectedNode));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void сreateFileMenu_Click(object sender, EventArgs e)
        {
            InputForm form = new InputForm();

            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string filePath = Path.Combine(currentPath, form.InputText);

                    File.Create(filePath).Close();

                    MessageBox.Show("Файл створено");

                    treeView1_AfterSelect(
    treeView1,
    new TreeViewEventArgs(treeView1.SelectedNode));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void deleteFileMenu_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Оберіть файл");
                return;
            }

            string filePath =
                Path.Combine(currentPath,
                listView1.SelectedItems[0].Text);

            if (!File.Exists(filePath))
            {
                MessageBox.Show("Обраний об'єкт не є файлом");
                return;
            }

            try
            {
                File.Delete(filePath);

                MessageBox.Show("Файл видалено");

                treeView1_AfterSelect(
                    treeView1,
                    new TreeViewEventArgs(treeView1.SelectedNode));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void copyFileMenu_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Оберіть файл");
                return;
            }

            string sourcePath =
                Path.Combine(currentPath,
                listView1.SelectedItems[0].Text);

            if (!File.Exists(sourcePath))
            {
                MessageBox.Show("Обраний об'єкт не є файлом");
                return;
            }

            InputForm form = new InputForm();

            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string destinationPath =
                        Path.Combine(form.InputText,
                        Path.GetFileName(sourcePath));

                    File.Copy(sourcePath, destinationPath, true);

                    MessageBox.Show("Файл скопійовано");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void moveFileMenu_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Оберіть файл");
                return;
            }

            string sourcePath =
                Path.Combine(currentPath,
                listView1.SelectedItems[0].Text);

            if (!File.Exists(sourcePath))
            {
                MessageBox.Show("Обраний об'єкт не є файлом");
                return;
            }

            InputForm form = new InputForm();

            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string destinationPath =
                        Path.Combine(form.InputText,
                        Path.GetFileName(sourcePath));

                    File.Move(sourcePath, destinationPath);

                    MessageBox.Show("Файл переміщено");

                    treeView1_AfterSelect(
                        treeView1,
                        new TreeViewEventArgs(treeView1.SelectedNode));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        private void CopyDirectory(string sourceDir, string destinationDir)
        {
            Directory.CreateDirectory(destinationDir);

            foreach (string file in Directory.GetFiles(sourceDir))
            {
                string fileName = Path.GetFileName(file);

                File.Copy(
                    file,
                    Path.Combine(destinationDir, fileName),
                    true);
            }

            foreach (string folder in Directory.GetDirectories(sourceDir))
            {
                string folderName = Path.GetFileName(folder);

                CopyDirectory(
                    folder,
                    Path.Combine(destinationDir, folderName));
            }
        }

        private void copyFolderMenu_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Оберіть папку");
                return;
            }

            string sourcePath =
                Path.Combine(currentPath,
                listView1.SelectedItems[0].Text);

            if (!Directory.Exists(sourcePath))
            {
                MessageBox.Show("Обраний об'єкт не є папкою");
                return;
            }

            InputForm form = new InputForm();

            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string destinationPath =
                        Path.Combine(form.InputText,
                        Path.GetFileName(sourcePath));

                    CopyDirectory(sourcePath, destinationPath);

                    MessageBox.Show("Папку скопійовано");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void moveFolderMenu_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Оберіть папку");
                return;
            }

            string sourcePath =
                Path.Combine(currentPath,
                listView1.SelectedItems[0].Text);

            if (!Directory.Exists(sourcePath))
            {
                MessageBox.Show("Обраний об'єкт не є папкою");
                return;
            }

            InputForm form = new InputForm();

            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string destinationPath =
                        Path.Combine(form.InputText,
                        Path.GetFileName(sourcePath));

                    Directory.Move(sourcePath, destinationPath);

                    MessageBox.Show("Папку переміщено");

                    treeView1_AfterSelect(
                        treeView1,
                        new TreeViewEventArgs(treeView1.SelectedNode));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnSaveText_Click(object sender, EventArgs e)
        {
            try
            {
                if (listView1.SelectedItems.Count > 0)
                {
                    string path = Path.Combine(
                        currentPath,
                        listView1.SelectedItems[0].Text);

                    FileAttributes attrs = File.GetAttributes(path);

                    if (hideMenu.Checked)
                        attrs |= FileAttributes.Hidden;
                    else
                        attrs &= ~FileAttributes.Hidden;

                    if (readOnlyMenu.Checked)
                        attrs |= FileAttributes.ReadOnly;
                    else
                        attrs &= ~FileAttributes.ReadOnly;

                    File.SetAttributes(path, attrs);
                    txtAttributes.Text = attrs.ToString();
                }

                if (currentTextFile != "")
                {
                    FileAttributes attrs = File.GetAttributes(currentTextFile);

                    if (!attrs.HasFlag(FileAttributes.ReadOnly))
                    {
                        File.WriteAllText(
                            currentTextFile,
                            richTextBox1.Text);
                    }
                    MessageBox.Show("Зміни збережено");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void createZipMenu_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Оберіть файл або папку");
                return;
            }

            string sourcePath = Path.Combine(
                currentPath,
                listView1.SelectedItems[0].Text);

            InputForm form = new InputForm();

            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string zipPath = form.InputText;

                    if (!zipPath.EndsWith(".zip"))
                        zipPath += ".zip";

                    if (File.Exists(sourcePath))
                    {
                        using (ZipArchive archive =
                            ZipFile.Open(zipPath, ZipArchiveMode.Create))
                        {
                            archive.CreateEntryFromFile(
                                sourcePath,
                                Path.GetFileName(sourcePath));
                        }
                    }
                    else if (Directory.Exists(sourcePath))
                    {
                        ZipFile.CreateFromDirectory(
                            sourcePath,
                            zipPath);
                    }

                    MessageBox.Show("Архів створено");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void extractZipMenu_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Оберіть ZIP-архів");
                return;
            }

            string zipPath = Path.Combine(
                currentPath,
                listView1.SelectedItems[0].Text);

            if (!File.Exists(zipPath) ||
                Path.GetExtension(zipPath).ToLower() != ".zip")
            {
                MessageBox.Show("Оберіть ZIP-архів");
                return;
            }

            InputForm form = new InputForm();

            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string extractPath = form.InputText;

                    ZipFile.ExtractToDirectory(
                        zipPath,
                        extractPath);

                    MessageBox.Show("Архів розпаковано");

                    treeView1_AfterSelect(
                        treeView1,
                        new TreeViewEventArgs(treeView1.SelectedNode));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}