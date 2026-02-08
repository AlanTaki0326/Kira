using System;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
// 移除对 System.Windows.Shapes 的引用，因为与 System.IO.Path 冲突
// using System.Windows.Shapes;

namespace Kira;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private string currentFilePath = string.Empty;
    private string rootDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "KiraNotes");

    public MainWindow()
    {
        InitializeComponent();
        InitializeFileSystem();
        SetupEventHandlers();
    }

    private void InitializeFileSystem()
    {
        if (!Directory.Exists(rootDirectory))
        {
            Directory.CreateDirectory(rootDirectory);
        }
        LoadFileTree();
    }

    private void SetupEventHandlers()
    {
        // 左侧按钮
        ImportButton.Click += ImportFile_Click;
        NewFileButton.Click += NewFile_Click;
        NewFolderButton.Click += NewFolder_Click;

        // 右侧按钮
        SaveButton.Click += Save_Click;
        DeleteButton.Click += Delete_Click;
        PreviewButton.Click += Preview_Click;

        // 文件树双击事件
        FileTreeView.MouseDoubleClick += FileTreeView_MouseDoubleClick;
    }

    private void LoadFileTree()
    {
        FileTreeView.Items.Clear();
        TreeViewItem rootItem = new TreeViewItem { Header = "KiraNotes" };
        LoadDirectory(rootItem, rootDirectory);
        FileTreeView.Items.Add(rootItem);
        rootItem.IsExpanded = true;
    }

    private void LoadDirectory(TreeViewItem parentItem, string directoryPath)
    {
        try
        {
            // 添加子目录
            foreach (string dirPath in Directory.GetDirectories(directoryPath))
            {
                string dirName = Path.GetFileName(dirPath);
                TreeViewItem dirItem = new TreeViewItem { Header = dirName };
                parentItem.Items.Add(dirItem);
                LoadDirectory(dirItem, dirPath);
            }

            // 添加文件
            foreach (string filePath in Directory.GetFiles(directoryPath, "*.md"))
            {
                string fileName = Path.GetFileName(filePath);
                TreeViewItem fileItem = new TreeViewItem { Header = fileName, Tag = filePath };
                parentItem.Items.Add(fileItem);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("加载文件树失败: " + ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ImportFile_Click(object sender, RoutedEventArgs e)
    {
        Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
        {
            Filter = "Markdown 文件 (*.md)|*.md|所有文件 (*.*)|*.*",
            Multiselect = true
        };

        if (openFileDialog.ShowDialog() == true)
        {
            foreach (string filePath in openFileDialog.FileNames)
            {
                string fileName = Path.GetFileName(filePath);
                string destPath = Path.Combine(rootDirectory, fileName);
                File.Copy(filePath, destPath, true);
            }
            LoadFileTree();
            MessageBox.Show("文件导入成功！", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void NewFile_Click(object sender, RoutedEventArgs e)
    {
        string fileName = "新笔记.md";
        int counter = 1;
        string filePath = Path.Combine(rootDirectory, fileName);

        while (File.Exists(filePath))
        {
            fileName = $"新笔记{counter}.md";
            filePath = Path.Combine(rootDirectory, fileName);
            counter++;
        }

        File.WriteAllText(filePath, "# 新笔记\n\n在此输入内容...");
        currentFilePath = filePath;
        NoteEditor.Text = "# 新笔记\n\n在此输入内容...";
        LoadFileTree();
        MessageBox.Show("新文件创建成功！", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void NewFolder_Click(object sender, RoutedEventArgs e)
    {
        string folderName = "新文件夹";
        int counter = 1;
        string folderPath = Path.Combine(rootDirectory, folderName);

        while (Directory.Exists(folderPath))
        {
            folderName = $"新文件夹{counter}";
            folderPath = Path.Combine(rootDirectory, folderName);
            counter++;
        }

        Directory.CreateDirectory(folderPath);
        LoadFileTree();
        MessageBox.Show("新文件夹创建成功！", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(currentFilePath))
        {
            Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "Markdown 文件 (*.md)|*.md",
                InitialDirectory = rootDirectory,
                FileName = "未命名.md"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                currentFilePath = saveFileDialog.FileName;
            }
            else
            {
                return;
            }
        }

        try
        {
            File.WriteAllText(currentFilePath, NoteEditor.Text);
            LoadFileTree();
            MessageBox.Show("文件保存成功！", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("保存失败: " + ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(currentFilePath))
        {
            MessageBox.Show("请先选择一个文件！", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (MessageBox.Show("确定要删除这个文件吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
        {
            try
            {
                File.Delete(currentFilePath);
                currentFilePath = string.Empty;
                NoteEditor.Text = "";
                LoadFileTree();
                MessageBox.Show("文件删除成功！", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("删除失败: " + ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void Preview_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("预览功能开发中...", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void FileTreeView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        TreeViewItem selectedItem = FileTreeView.SelectedItem as TreeViewItem;
        if (selectedItem != null && selectedItem.Tag != null)
        {
            string filePath = selectedItem.Tag.ToString();
            if (File.Exists(filePath))
            {
                currentFilePath = filePath;
                try
                {
                    NoteEditor.Text = File.ReadAllText(filePath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("读取文件失败: " + ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}