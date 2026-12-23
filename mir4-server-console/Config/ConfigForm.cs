using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;

namespace Server_Console.Config
{
    public partial class ConfigForm : Form
    {
        private Dictionary<TabPage, Size> originalTabSizes = new Dictionary<TabPage, Size>();

        public ConfigForm()
        {
            InitializeComponent();
            SetTabSize();
            LoadConfigs();
        }

        #region Page Resize
        private void SetTabSize()
        {
            originalTabSizes = new Dictionary<TabPage, Size>();

            // Set the size for each page.
            SetTabPageSize(ChattingPage, 555, 566);
            SetTabPageSize(FrontPage, 625, 776);
            SetTabPageSize(GamePage, 555, 475);
            SetTabPageSize(GatewayPage, 555, 540);
            SetTabPageSize(WorldPage, 555, 715);
        }

        private void SetTabPageSize(TabPage tabPage, int width, int height)
        {
            tabPage.Size = new Size(width, height);
            originalTabSizes.Add(tabPage, tabPage.Size);
        }

        private void ConfigTabs_SelectedIndexChanged(object sender, EventArgs e)
        {
            TabPage? selectedTabPage = ConfigTabs.SelectedTab;
            if (selectedTabPage == null || originalTabSizes == null ||
                !originalTabSizes.TryGetValue(selectedTabPage, out Size selectedSize))
            {
                return;
            }

            this.Size = new Size(
                selectedSize.Width + this.Padding.Horizontal,
                selectedSize.Height + this.Padding.Vertical);
        }
        #endregion

        #region Configs
        private void LoadConfigs()
        {
            LoadChattingConfig();
            // LoadFrontConfig(); TODO
            LoadGameConfig();
            LoadGatewayConfig();
            LoadWorldConfig();
        }

        // Shared validation for the server configuration files.
        private static JObject GetRequiredSection(JObject jsonObject, string sectionName)
        {
            JObject? section = jsonObject[sectionName] as JObject;
            if (section == null)
            {
                throw new InvalidDataException("Missing or invalid configuration section: " + sectionName);
            }
            return section;
        }

        private static string GetRequiredValue(JObject section, string key)
        {
            JToken? value = section[key];
            if (value == null || value.Type == JTokenType.Null)
            {
                throw new InvalidDataException("Missing required configuration: " + key);
            }
            return value.ToString();
        }

        #region Chatting
        private void LoadChattingConfig()
        {
            try
            {
                string jsonFilePath = Path.Combine(Application.StartupPath, "Servers", "Chatting", "config.json");
                // Configuracao opcional: mantenha os campos vazios quando o arquivo nao existir.
                if (!File.Exists(jsonFilePath)) return;
                JObject jsonObject = JObject.Parse(File.ReadAllText(jsonFilePath));

                JObject serverInfo = GetRequiredSection(jsonObject, "chatting_server_info");

                PublicIPBox.Text = GetRequiredValue(serverInfo, "public_ip");
                PublicPortBox.Text = GetRequiredValue(serverInfo, "public_port");
                WorldIPBox.Text = GetRequiredValue(serverInfo, "world_server_connect_ip");
                WorldPortBox.Text = GetRequiredValue(serverInfo, "world_server_connect_port");
                WorldSocketBox.Text = GetRequiredValue(serverInfo, "max_worldserver_connection_socket_count");
                ClientSocketBox.Text = GetRequiredValue(serverInfo, "max_client_socket_count");
                WorkerCountBox.Text = GetRequiredValue(serverInfo, "max_worker_count");
                IOCPThreadBox.Text = GetRequiredValue(serverInfo, "iocp_thread_count");
                RecBufferBox.Text = GetRequiredValue(serverInfo, "recv_buffer_size");
                SendBufferBox.Text = GetRequiredValue(serverInfo, "send_buffer_size");
                LogFileLevelBox.Text = GetRequiredValue(serverInfo, "log_file_level");
                LogConsoleLevelBox.Text = GetRequiredValue(serverInfo, "log_console_level");
                MakeDumpBox.Text = GetRequiredValue(serverInfo, "make_dump");
                DumpSPathBox.Text = GetRequiredValue(serverInfo, "dump_server_path");
                DumpPathBox.Text = GetRequiredValue(serverInfo, "dump_path");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading config values: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Front
        private void LoadFrontConfig()
        {
            try
            {
                string jsonFilePath = Path.Combine(Application.StartupPath, "Servers", "Front", "config.json");
                // Configuracao opcional: mantenha os campos vazios quando o arquivo nao existir.
                if (!File.Exists(jsonFilePath)) return;
                string jsonText = File.ReadAllText(jsonFilePath);
                JObject jsonObject = JObject.Parse(jsonText);
                // TODO: map Front configuration values to controls.
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading config values: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Game
        private void LoadGameConfig()
        {
            try
            {
                string jsonFilePath = Path.Combine(Application.StartupPath, "Servers", "Game", "config.json");
                // Configuracao opcional: mantenha os campos vazios quando o arquivo nao existir.
                if (!File.Exists(jsonFilePath)) return;
                JObject jsonObject = JObject.Parse(File.ReadAllText(jsonFilePath));

                JObject serverInfo = GetRequiredSection(jsonObject, "game_server_info");

                GAMEWorldIPBox.Text = GetRequiredValue(serverInfo, "world_server_connect_ip");
                GAMEWorldPortBox.Text = GetRequiredValue(serverInfo, "world_server_connect_port");
                GAMEGatewaySocketBox.Text = GetRequiredValue(serverInfo, "max_gateway_socket_count");
                GAMEWorkerBox.Text = GetRequiredValue(serverInfo, "max_worker_count");
                GAMEIOCPBox.Text = GetRequiredValue(serverInfo, "iocp_thread_count");
                GAMERecBox.Text = GetRequiredValue(serverInfo, "recv_buffer_size");
                GAMESendBox.Text = GetRequiredValue(serverInfo, "send_buffer_size");
                GAMELogFileBox.Text = GetRequiredValue(serverInfo, "log_file_level");
                GAMELogConsoleBox.Text = GetRequiredValue(serverInfo, "log_console_level");
                GAMEMakeDumpBox.Text = GetRequiredValue(serverInfo, "make_dump");
                GAMEDumpServerPathBox.Text = GetRequiredValue(serverInfo, "dump_server_path");
                GAMEDumpPathBox.Text = GetRequiredValue(serverInfo, "dump_path");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading config values: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Gateway
        private void LoadGatewayConfig()
        {
            try
            {
                string jsonFilePath = Path.Combine(Application.StartupPath, "Servers", "Gateway", "config.json");
                // Configuracao opcional: mantenha os campos vazios quando o arquivo nao existir.
                if (!File.Exists(jsonFilePath)) return;
                JObject jsonObject = JObject.Parse(File.ReadAllText(jsonFilePath));

                JObject serverInfo = GetRequiredSection(jsonObject, "gateway_server_info");

                GatewayIP.Text = GetRequiredValue(serverInfo, "public_ip");
                GatewayPort.Text = GetRequiredValue(serverInfo, "public_port");
                GatewayConnectIP.Text = GetRequiredValue(serverInfo, "world_server_connect_ip");
                GatewayConnectPort.Text = GetRequiredValue(serverInfo, "world_server_connect_port");
                GatewaySocket.Text = GetRequiredValue(serverInfo, "max_client_socket_count");
                GatewayWorker.Text = GetRequiredValue(serverInfo, "max_worker_count");
                GatewayIOCP.Text = GetRequiredValue(serverInfo, "iocp_thread_count");
                GatewayRec.Text = GetRequiredValue(serverInfo, "recv_buffer_size");
                GatewaySend.Text = GetRequiredValue(serverInfo, "send_buffer_size");
                GatewayFileLevel.Text = GetRequiredValue(serverInfo, "log_file_level");
                GatewayConsoleLevel.Text = GetRequiredValue(serverInfo, "log_console_level");
                GatewayMakeDump.Text = GetRequiredValue(serverInfo, "make_dump");
                GatewayServerPath.Text = GetRequiredValue(serverInfo, "dump_server_path");
                GatewayPath.Text = GetRequiredValue(serverInfo, "dump_path");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading config values: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region World
        private void LoadWorldConfig()
        {
            try
            {
                string jsonFilePath = Path.Combine(Application.StartupPath, "Servers", "World", "config.json");
                // Configuracao opcional: mantenha os campos vazios quando o arquivo nao existir.
                if (!File.Exists(jsonFilePath)) return;
                JObject jsonObject = JObject.Parse(File.ReadAllText(jsonFilePath));

                JObject serverInfo = GetRequiredSection(jsonObject, "world_server_info");
                JObject frontDbInfo = GetRequiredSection(jsonObject, "front_db_info");

                WorldID.Text = GetRequiredValue(serverInfo, "server_id");
                WorldPort.Text = GetRequiredValue(serverInfo, "game_server_connect_port");
                WorldMaxCount.Text = GetRequiredValue(serverInfo, "max_game_server_socket_count");
                WorldConnectPort.Text = GetRequiredValue(serverInfo, "gateway_server_connect_port");
                WorldSocket.Text = GetRequiredValue(serverInfo, "max_gateway_server_socket_count");
                WorldConnectPort1.Text = GetRequiredValue(serverInfo, "chatting_server_connect_port");
                WorldWorker.Text = GetRequiredValue(serverInfo, "max_worker_count");
                WorldIOCP.Text = GetRequiredValue(serverInfo, "iocp_thread_count");
                WorldRec.Text = GetRequiredValue(serverInfo, "recv_buffer_size");
                WorldSend.Text = GetRequiredValue(serverInfo, "send_buffer_size");
                WorldFileLevel.Text = GetRequiredValue(serverInfo, "log_file_level");
                WorldConsoleLevel.Text = GetRequiredValue(serverInfo, "log_console_level");
                WorldDump.Text = GetRequiredValue(serverInfo, "make_dump");
                WorldServerPath.Text = GetRequiredValue(serverInfo, "dump_server_path");
                WorldDumpPath.Text = GetRequiredValue(serverInfo, "dump_path");
                WorldIP.Text = GetRequiredValue(frontDbInfo, "ip");
                WorldPort1.Text = GetRequiredValue(frontDbInfo, "port");
                WorldUser.Text = GetRequiredValue(frontDbInfo, "user");
                WorldPW.Text = GetRequiredValue(frontDbInfo, "pw");
                WorldName.Text = GetRequiredValue(frontDbInfo, "db");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading config values: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
        #endregion
    }
}
