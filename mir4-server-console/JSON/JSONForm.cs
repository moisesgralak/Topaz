using Newtonsoft.Json;
using Server_Console.JSON;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Server_Console
{
    public partial class JSONForm : Form
    {
        public JSONForm()
        {
            InitializeComponent();
            PopulateTreeView();
        }

        #region JSON Load
        // Resolve a data directory without moving or modifying original JSON files.
        private static string? ResolveDataDirectory()
        {
            DirectoryInfo? dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (dir != null)
            {
                string data = Path.Combine(dir.FullName, "mir4-server-jsons");
                if (Directory.Exists(data)) return data;
                string legacy = Path.Combine(dir.FullName, "Servers", "Data");
                if (Directory.Exists(legacy)) return legacy;
                dir = dir.Parent;
            }
            return null;
        }

        private void PopulateTreeView()
        {
            FileList.Nodes.Clear();
            string? dataDirectory = ResolveDataDirectory();
            if (dataDirectory == null) return; // Optional until data is configured.
            try
            {
                foreach (string file in Directory.GetFiles(dataDirectory, "*.json", SearchOption.TopDirectoryOnly))
                {
                    TreeNode node = new TreeNode(Path.GetFileName(file));
                    node.Tag = file;
                    FileList.Nodes.Add(node);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error listing JSON files: " + ex.Message, "JSON",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FileList_AfterSelect(object sender, TreeViewEventArgs e)
        {
            JsonDataGrid.Rows.Clear();
            JsonDataGrid.Columns.Clear();
            if (e.Node?.Tag is string path) LoadJsonData(path);
        }

        private void LoadJsonData(string filePath)
        {
            try
            {
                Newtonsoft.Json.Linq.JToken root = Newtonsoft.Json.Linq.JToken.Parse(File.ReadAllText(filePath));
                var rows = root as Newtonsoft.Json.Linq.JArray;
                if (rows == null)
                {
                    JsonDataGrid.Columns.Add("Value", "JSON value");
                    JsonDataGrid.Rows.Add(root.ToString(Newtonsoft.Json.Formatting.Indented));
                    return;
                }
                var objects = rows.OfType<Newtonsoft.Json.Linq.JObject>().ToList();
                if (objects.Count != rows.Count)
                {
                    JsonDataGrid.Columns.Add("Value", "JSON value");
                    foreach (var entry in rows)
                        JsonDataGrid.Rows.Add(entry.ToString(Newtonsoft.Json.Formatting.None));
                    return;
                }
                var keys = objects.SelectMany(o => o.Properties().Select(p => p.Name)).Distinct().ToList();
                foreach (string key in keys) JsonDataGrid.Columns.Add(key, key);
                foreach (var obj in objects)
                {
                    JsonDataGrid.Rows.Add(keys.Select(k => obj[k]?.ToString(Newtonsoft.Json.Formatting.None) ?? "").ToArray());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading JSON file: " + filePath + Environment.NewLine + ex.Message,
                    "JSON", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region FileList Menu (Right Click)
        private void FileList_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                // Select the node that was clicked
                FileList.SelectedNode = FileList.GetNodeAt(e.X, e.Y);

                // If the clicked node is not null, show the context menu
                if (FileList.SelectedNode != null)
                {
                    // Create a context menu
                    ContextMenuStrip contextMenuStrip = new ContextMenuStrip();

                    // Add clickable options
                    ToolStripMenuItem Export = new ToolStripMenuItem("Export");
                    // Delete disabled to protect source data.

                    // Attach event handlers for options
                    Export.Click += Export_Click;


                    // Add options to the context menu
                    contextMenuStrip.Items.Add(Export);


                    // Show the context menu at the clicked location
                    contextMenuStrip.Show(FileList, e.Location);
                }
            }
        }
        private void Export_Click(object sender, EventArgs e)
        {
            // Check if a node is selected
            if (FileList.SelectedNode != null)
            {
                // Get the file name from the selected node
                string fileName = FileList.SelectedNode.Text;

                // Get the full path of the file
                string filePath = FileList.SelectedNode.Tag as string ?? string.Empty;

                // Check if the file exists
                if (File.Exists(filePath))
                {
                    // Prompt the user to choose the export location
                    SaveFileDialog saveFileDialog = new SaveFileDialog();
                    saveFileDialog.Filter = "JSON files (*.json)|*.json";
                    saveFileDialog.FileName = fileName;
                    saveFileDialog.Title = "Export JSON File";
                    saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

                    // Show the SaveFileDialog
                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        // Get the selected file path
                        string exportFilePath = saveFileDialog.FileName;

                        try
                        {
                            // Copy the file to the export location
                            File.Copy(filePath, exportFilePath, false);

                            MessageBox.Show($"File exported successfully to: {exportFilePath}", "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error exporting file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show($"File not found: {filePath}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void Delete_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Deletion of source JSON files is disabled.", "JSON",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        #endregion

        #region Export All Button
        private void ExportJSONsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Define the source folder path
            string? sourceFolderPath = ResolveDataDirectory();
            if (sourceFolderPath == null)
            {
                MessageBox.Show("JSON data directory not found.", "JSON", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Create and configure a FolderBrowserDialog
            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                folderBrowserDialog.Description = "Select the destination folder to save the copy of Data";
                folderBrowserDialog.ShowNewFolderButton = true;

                // Show the dialog and check if the user selected a folder
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    string destinationFolderPath = folderBrowserDialog.SelectedPath;

                    try
                    {
                        // Copy the Data folder to the selected destination
                        CopyDirectory(sourceFolderPath, destinationFolderPath);

                        // Notify the user that the copy was successful
                        MessageBox.Show("Folder copied successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        // Handle any errors that occur during the copy process
                        MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Method to copy all files and subdirectories from one directory to another
        private void CopyDirectory(string sourceDir, string destDir)
        {
            // Create the destination directory if it doesn't exist
            if (!Directory.Exists(destDir))
            {
                Directory.CreateDirectory(destDir);
            }

            // Get the files in the source directory and copy them to the new location
            foreach (string file in Directory.GetFiles(sourceDir))
            {
                string destFile = Path.Combine(destDir, Path.GetFileName(file));
                File.Copy(file, destFile, true);
            }

            // Copy subdirectories and their contents to new location
            foreach (string subDir in Directory.GetDirectories(sourceDir))
            {
                string destSubDir = Path.Combine(destDir, Path.GetFileName(subDir));
                CopyDirectory(subDir, destSubDir);
            }
        }
        #endregion

        private void respawnsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RespawnForm respawnForm = new RespawnForm();
            respawnForm.Show();
            this.Close();
        }
    }
}
