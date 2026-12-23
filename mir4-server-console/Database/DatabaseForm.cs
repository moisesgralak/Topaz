using MySql.Data.MySqlClient;
using Server_Console.Properties;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Server_Console.Database
{
    public partial class DatabaseForm : Form
    {
        private Dictionary<TabPage, Size> originalTabSizes = new Dictionary<TabPage, Size>();
#nullable enable
        private List<string?> schemaNames = new List<string?>();
        public DatabaseForm()
        {
            InitializeComponent();
            SetTabSize();
        }

        #region Database Load
        private void DatabaseForm_Load(object sender, EventArgs e)
        {
            //Clear tsm_KeyWarning
            tsm_KeyWarning.Text = string.Empty;
            tsm_TableDescription.Text = string.Empty;

            //Check if the database is configured
            if (!Settings.Default.Configured)
            {
                //Show message box with ok/cancel buttons and a warning icon, if the result is ok, open the database configuration form
                DialogResult result = MessageBox.Show("Database is not configured. Please configure the database settings.", "Database Configuration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (result == DialogResult.OK)
                {
                    DatabaseConfiguration dbConfig = new DatabaseConfiguration();
                    dbConfig.ShowDialog();
                }
                else
                {
                    //Close the form
                    this.Close();
                }
            }
            else
            {
                LoadDeviceData();
                LoadFrontData();
                LoadGameData();
                LoadUserData();
            }
        }
        #endregion

        #region Page Resize
        private void SetTabSize()
        {
            originalTabSizes = new Dictionary<TabPage, Size>();

            //Set the size for each Page
            SetTabPageSize(tabDevice, 1116, 618);
            SetTabPageSize(tabFront, 1116, 618);
            SetTabPageSize(tabGame, 1116, 618);
            SetTabPageSize(tabUser, 1116, 618);
            SetTabPageSize(tabPlayerSearch, 1834, 1063);
        }
        private void SetTabPageSize(TabPage tabPage, int width, int height)
        {
            // Set size for each page
            tabPage.Size = new Size(width, height);

            // Add the tab page and its size to the dictionary
            originalTabSizes.Add(tabPage, tabPage.Size);
        }
        #endregion

        #region Main Load
        private void LoadDatabaseData(string databaseName, TreeView treeView, string tabName)
        {
            if (DatabaseTabs.SelectedTab == null || DatabaseTabs.SelectedTab.Text != tabName)
                return;
            treeView.Nodes.Clear();
            try
            {
                using (var connection = new MySqlConnection(DatabaseConfiguration.GetConnectionString(databaseName)))
                {
                    connection.Open();
                    var schema = connection.GetSchema("Tables");
                    foreach (DataRow row in schema.Rows)
                    {
                        string? tableName = row["TABLE_NAME"]?.ToString();
                        if (!string.IsNullOrWhiteSpace(tableName) &&
                            !Settings.Default.IgnoreList.Contains(tableName))
                            treeView.Nodes.Add(tableName);
                    }
                }
            }
            catch (Exception ex)
            {
                tsm_KeyWarning.ForeColor = System.Drawing.Color.Red;
                tsm_KeyWarning.Text = $"Unable to load {databaseName}: {ex.Message}";
            }
        }
        public static DataTable ExecuteQuery(string query, string databaseName)
        {
            DataTable resultTable = new DataTable();
            if (databaseName is null)
                return resultTable;

            try
            {
                string connectionString = DatabaseConfiguration.GetConnectionString(databaseName);
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    using (var command = new MySqlCommand(query, connection))
                    using (var adapter = new MySqlDataAdapter(command))
                    {
                        adapter.Fill(resultTable);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return resultTable;
        }

        private void TreeView_NodeMouseClick(DataGridView dataGridView, string databaseName, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node == null) return;
            dataGridView.ReadOnly = true;
            tsm_KeyWarning.ForeColor = System.Drawing.Color.DarkOrange;
            tsm_KeyWarning.Text = "Read-only mode: editing is disabled until primary-key-safe updates are implemented.";
            string tableName = e.Node.Text;
            if (!System.Text.RegularExpressions.Regex.IsMatch(tableName, @"^[A-Za-z0-9_]+$"))
            {
                MessageBox.Show("Invalid table name.", "Database", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (var connection = new MySqlConnection(DatabaseConfiguration.GetConnectionString(databaseName)))
                using (var command = new MySqlCommand($"SELECT * FROM `{tableName}` LIMIT 1000", connection))
                using (var adapter = new MySqlDataAdapter(command))
                {
                    var table = new DataTable();
                    connection.Open();
                    adapter.Fill(table);
                    dataGridView.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                dataGridView.DataSource = null;
                MessageBox.Show($"Unable to load table: {ex.Message}", "Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            #region Table Descriptions
            if (Settings.Default.TableDescription.Count == Settings.Default.TableDescriptionCount)
            {
                if (e.Node != null && e.Node.Text == "_spschema_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[1].ToString();
                }
                else if (e.Node != null && e.Node.Text == "_tableschema_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[2].ToString();
                }
                else if (e.Node != null && e.Node.Text == "errortype_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[3].ToString();
                }
                else if (e.Node != null && e.Node.Text == "gamedata_achievement_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[4].ToString();
                }
                else if (e.Node != null && e.Node.Text == "gamedata_costume_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[5].ToString();
                }
                else if (e.Node != null && e.Node.Text == "gamedata_item_option_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[6].ToString();
                }
                else if (e.Node != null && e.Node.Text == "gamedata_item_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[7].ToString();
                }
                else if (e.Node != null && e.Node.Text == "gamedata_quest_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[8].ToString();
                }
                else if (e.Node != null && e.Node.Text == "gamedata_skill_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[9].ToString();
                }
                else if (e.Node != null && e.Node.Text == "gamedata_stage_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[10].ToString();
                }
                else if (e.Node != null && e.Node.Text == "spschema_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[11].ToString();
                }
                else if (e.Node != null && e.Node.Text == "tableschema_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[12].ToString();
                }
                else if (e.Node != null && e.Node.Text == "department_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[13].ToString();
                }
                else if (e.Node != null && e.Node.Text == "device_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[14].ToString();
                }
                else if (e.Node != null && e.Node.Text == "os_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[15].ToString();
                }
                else if (e.Node != null && e.Node.Text == "account_block_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[16].ToString();
                }
                else if (e.Node != null && e.Node.Text == "account_grade_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[17].ToString();
                }
                else if (e.Node != null && e.Node.Text == "account_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[18].ToString();
                }
                else if (e.Node != null && e.Node.Text == "db_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[19].ToString();
                }
                else if (e.Node != null && e.Node.Text == "db_type_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[20].ToString();
                }
                else if (e.Node != null && e.Node.Text == "db_user_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[21].ToString();
                }
                else if (e.Node != null && e.Node.Text == "nation_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[22].ToString();
                }
                else if (e.Node != null && e.Node.Text == "patch_url_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[23].ToString();
                }
                else if (e.Node != null && e.Node.Text == "revision_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[24].ToString();
                }
                else if (e.Node != null && e.Node.Text == "sdk_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[25].ToString();
                }
                else if (e.Node != null && e.Node.Text == "server_db_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[26].ToString();
                }
                else if (e.Node != null && e.Node.Text == "server_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[27].ToString();
                }
                else if (e.Node != null && e.Node.Text == "server_type_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[28].ToString();
                }
                else if (e.Node != null && e.Node.Text == "world_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[29].ToString();
                }
                else if (e.Node != null && e.Node.Text == "_blackiron_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[30].ToString();
                }
                else if (e.Node != null && e.Node.Text == "_reward_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[31].ToString();
                }
                else if (e.Node != null && e.Node.Text == "account_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[32].ToString();
                }
                else if (e.Node != null && e.Node.Text == "achievement_clear_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[33].ToString();
                }
                else if (e.Node != null && e.Node.Text == "achievement_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[34].ToString();
                }
                else if (e.Node != null && e.Node.Text == "character_delete_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[35].ToString();
                }
                else if (e.Node != null && e.Node.Text == "character_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[36].ToString();
                }
                else if (e.Node != null && e.Node.Text == "costume_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[37].ToString();
                }
                else if (e.Node != null && e.Node.Text == "equip_item_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[38].ToString();
                }
                else if (e.Node != null && e.Node.Text == "equip_jewel_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[39].ToString();
                }
                else if (e.Node != null && e.Node.Text == "equip_mastery_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[40].ToString();
                }
                else if (e.Node != null && e.Node.Text == "item_character_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[41].ToString();
                }
                else if (e.Node != null && e.Node.Text == "item_delete_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[42].ToString();
                }
                else if (e.Node != null && e.Node.Text == "item_option_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[43].ToString();
                }
                else if (e.Node != null && e.Node.Text == "item_reinforce_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[44].ToString();
                }
                else if (e.Node != null && e.Node.Text == "item_smelting_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[45].ToString();
                }
                else if (e.Node != null && e.Node.Text == "item_stack_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[46].ToString();
                }
                else if (e.Node != null && e.Node.Text == "item_tagbuff_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[47].ToString();
                }
                else if (e.Node != null && e.Node.Text == "item_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[48].ToString();
                }
                else if (e.Node != null && e.Node.Text == "item_transcendence_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[49].ToString();
                }
                else if (e.Node != null && e.Node.Text == "mail_itemidx_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[50].ToString();
                }
                else if (e.Node != null && e.Node.Text == "mail_itemuid_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[51].ToString();
                }
                else if (e.Node != null && e.Node.Text == "mail_money_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[52].ToString();
                }
                else if (e.Node != null && e.Node.Text == "mail_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[53].ToString();
                }
                else if (e.Node != null && e.Node.Text == "pulse_blood_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[54].ToString();
                }
                else if (e.Node != null && e.Node.Text == "pulse_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[55].ToString();
                }
                else if (e.Node != null && e.Node.Text == "quest_daily_list_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[56].ToString();
                }
                else if (e.Node != null && e.Node.Text == "quest_daily_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[57].ToString();
                }
                else if (e.Node != null && e.Node.Text == "quest_main_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[58].ToString();
                }
                else if (e.Node != null && e.Node.Text == "quest_sub_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[59].ToString();
                }
                else if (e.Node != null && e.Node.Text == "quest_weekly_list_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[60].ToString();
                }
                else if (e.Node != null && e.Node.Text == "quest_weekly_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[61].ToString();
                }
                else if (e.Node != null && e.Node.Text == "skill_active_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[62].ToString();
                }
                else if (e.Node != null && e.Node.Text == "skill_passive_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[63].ToString();
                }
                else if (e.Node != null && e.Node.Text == "treasure_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[64].ToString();
                }
                else if (e.Node != null && e.Node.Text == "tutorial_clear_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[65].ToString();
                }
                else if (e.Node != null && e.Node.Text == "uid_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[66].ToString();
                }
                else if (e.Node != null && e.Node.Text == "vehicle_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[67].ToString();
                }
                else if (e.Node != null && e.Node.Text == "waypoint_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[68].ToString();
                }
                else if (e.Node != null && e.Node.Text == "user_tb")
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[69].ToString();
                }
                else
                {
                    tsm_TableDescription.Text = Settings.Default.TableDescription[0].ToString();
                }
            }
            else
            {
                MessageBox.Show("No Table Description can be found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion // Table Descriptions
        #endregion // Main Load

        #region Device
        private void LoadDeviceData()
        {
            LoadDatabaseData("mm_device_db", DeviceTree, "Device");
        }
        private void DeviceTree_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeView_NodeMouseClick(DeviceData, "mm_device_db", e);
        }
        private void DeviceTree_AfterSelect(object sender, TreeViewEventArgs e)
        {
            LoadDatabaseData("mm_device_db", DeviceTree, "Device");
        }

        #endregion

        #region Front
        private void LoadFrontData()
        {
            LoadDatabaseData("mm_front_db", FrontTree, "Front");
        }
        private void FrontTree_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeView_NodeMouseClick(FrontData, "mm_front_db", e);
        }
        #endregion

        #region Game
        private void LoadGameData()
        {
            LoadDatabaseData("mm_game_db_release", GameTree, "Game");
        }
        private void GameTree_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeView_NodeMouseClick(GameData, "mm_game_db_release", e);
        }
        #endregion

        #region User
        private void LoadUserData()
        {
            LoadDatabaseData("mm_user_db", UserTree, "User");
        }
        private void UserTree_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeView_NodeMouseClick(UserData, "mm_user_db", e);
        }
        #endregion

        #region DB Tabs Changed Index
        private void DatabaseTabs_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDeviceData();
            LoadFrontData();
            LoadGameData();
            LoadUserData();


            // Get the selected tab page
            TabPage? selectedTabPage = DatabaseTabs.SelectedTab;
            if (selectedTabPage == null || !originalTabSizes.ContainsKey(selectedTabPage)) return;

            // Resize the form based on the size of the selected tab page
            this.Size = new Size(originalTabSizes[selectedTabPage].Width + this.Padding.Horizontal,
                                 originalTabSizes[selectedTabPage].Height + this.Padding.Vertical);

        }
        #endregion

        #region Update Data

        private void DeviceData_CellEndEdit(object sender, DataGridViewCellEventArgs e) => BlockUnsafeEdit();
        private void FrontData_CellEndEdit(object sender, DataGridViewCellEventArgs e) => BlockUnsafeEdit();
        private void GameData_CellEndEdit(object sender, DataGridViewCellEventArgs e) => BlockUnsafeEdit();
        private void UserData_CellEndEdit(object sender, DataGridViewCellEventArgs e) => BlockUnsafeEdit();
        private void BlockUnsafeEdit()
        {
            tsm_KeyWarning.ForeColor = System.Drawing.Color.DarkOrange;
            tsm_KeyWarning.Text = "Read-only mode: database writes are disabled.";
        }
        private void AdminData_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            tsm_KeyWarning.Text = "Read-only mode: database writes are disabled.";
            tsm_KeyWarning.ForeColor = System.Drawing.Color.DarkOrange;
        }

        private void DeviceData_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            tsm_KeyWarning.Text = "Read-only mode: database writes are disabled.";
            tsm_KeyWarning.ForeColor = System.Drawing.Color.DarkOrange;
        }

        private void FrontData_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            tsm_KeyWarning.Text = "Read-only mode: database writes are disabled.";
            tsm_KeyWarning.ForeColor = System.Drawing.Color.DarkOrange;
        }

        private void GameData_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            tsm_KeyWarning.Text = "Read-only mode: database writes are disabled.";
            tsm_KeyWarning.ForeColor = System.Drawing.Color.DarkOrange;
        }

        private void UserData_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            tsm_KeyWarning.Text = "Read-only mode: database writes are disabled.";
            tsm_KeyWarning.ForeColor = System.Drawing.Color.DarkOrange;
        }
        #endregion

        #region ToolStripMenu
        private void tsmDB_Settings_Click(object sender, EventArgs e)
        {
            //load the database configuration form
            DatabaseConfiguration dbConfig = new DatabaseConfiguration();
            dbConfig.ShowDialog();
        }
        #endregion

        #region Table Search //Only admin tree for now. May need to branch the search function to use selected index changed.
        private void TableSearchButton_Click(object sender, EventArgs e)
        {
            //    string searchText = TableSearchBox.Text.Trim();

            //    if (!string.IsNullOrEmpty(searchText))
            //    {
            //        SearchInAdminTree(searchText);
            //    }
            //    else
            //    {
            //        MessageBox.Show("Please add a search term.", "Empty Search," , MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    }
        }
        //private void SearchInAdminTree(string searchText)
        //{
        //    TreeNode node = FindNodeByText(AdminTree.Nodes, searchText);

        //    if (node != null)
        //    {
        //        AdminTree.SelectedNode = node;
        //        AdminTree.Focus();
        //        MessageBox.Show($"Found '{searchText}' in AdminTree.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //    }
        //    else
        //    {
        //        MessageBox.Show($"'{searchText}' not found in AdminTree.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //    }
        //}

        //private TreeNode FindNodeByText(TreeNodeCollection nodes, string searchText)
        //{
        //    foreach (TreeNode node in nodes)
        //    {
        //        if (node.Text.Equals(searchText, StringComparison.OrdinalIgnoreCase))
        //        {
        //            return node;
        //        }

        //        TreeNode foundNode = FindNodeByText(node.Nodes, searchText);
        //        if (foundNode != null)
        //        {
        //            return foundNode;
        //        }
        //    }
        //        return null;
        //    }
        //}
        #endregion

        #region Filter/Player Search
        private void btnFilter_Click(object sender, EventArgs e)
        {
            string accountID = AccountIDSearch.Text.Trim();
            string charName = CharNameSearch.Text.Trim();
            string accountName = AccountNameSearch.Text.Trim();
            string charID = CharIDSearch.Text.Trim();
            string email = EmailSearch.Text.Trim();
            string passwordHash = PasswordHashSearch.Text.Trim();

            // Check if all search boxes are empty
            if (string.IsNullOrEmpty(accountID) &&
                string.IsNullOrEmpty(charName) &&
                string.IsNullOrEmpty(accountName) &&
                string.IsNullOrEmpty(charID) &&
                string.IsNullOrEmpty(email) &&
                string.IsNullOrEmpty(passwordHash))
            {
                // Clear all DataGridViews
                FrontAccountTable.DataSource = null;
                CharacterTable.DataSource = null;
                UserTable.DataSource = null;
                CharacterDeleteTable.DataSource = null;
                Skills.DataSource = null; // Clear Skills table
                return;
            }

            // Search by AccountID
            if (!string.IsNullOrEmpty(accountID))
            {
                string accountQuery = "SELECT * FROM mm_front_db.account_tb WHERE AccountUID = @AccountUID";
                DataTable accountResult = ExecuteQueryWithParameters(accountQuery, "mm_front_db", ("@AccountUID", accountID));
                FrontAccountTable.DataSource = accountResult;

                if (accountResult.Rows.Count > 0)
                {
                    string charQuery = "SELECT * FROM mm_game_db_release.character_tb WHERE AccountUID = @AccountUID";
                    DataTable charResult = ExecuteQueryWithParameters(charQuery, "mm_game_db_release", ("@AccountUID", accountID));
                    CharacterTable.DataSource = charResult;

                    string userQuery = "SELECT * FROM mm_user_db.user_tb WHERE AccountUID = @AccountUID";
                    DataTable userResult = ExecuteQueryWithParameters(userQuery, "mm_user_db", ("@AccountUID", accountID));
                    UserTable.DataSource = userResult;
                }
            }

            // Search by CharName
            if (!string.IsNullOrEmpty(charName))
            {
                string charQuery = "SELECT * FROM mm_game_db_release.character_tb WHERE CharacterName = @CharacterName";
                DataTable charResult = ExecuteQueryWithParameters(charQuery, "mm_game_db_release", ("@CharacterName", charName));
                CharacterTable.DataSource = charResult;

                if (charResult.Rows.Count > 0)
                {
                    string accountUID = charResult.Rows[0]["AccountUID"].ToString();
                    string characterUID = charResult.Rows[0]["CharacterUID"].ToString();

                    // Display account details in FrontAccountTable
                    string accountQuery = "SELECT * FROM mm_front_db.account_tb WHERE AccountUID = @AccountUID";
                    DataTable accountResult = ExecuteQueryWithParameters(accountQuery, "mm_front_db", ("@AccountUID", accountUID));
                    FrontAccountTable.DataSource = accountResult;

                    // Display user details in UserTable
                    string userQuery = "SELECT * FROM mm_user_db.user_tb WHERE AccountUID = @AccountUID";
                    DataTable userResult = ExecuteQueryWithParameters(userQuery, "mm_user_db", ("@AccountUID", accountUID));
                    UserTable.DataSource = userResult;

                    // Display skills in Skills table
                    string skillsQuery = "SELECT * FROM mm_game_db_release.skill_active_tb WHERE CharacterUID = @CharacterUID";
                    DataTable skillsResult = ExecuteQueryWithParameters(skillsQuery, "mm_game_db_release", ("@CharacterUID", characterUID));
                    Skills.DataSource = skillsResult;
                }
            }

            // Search by CharID
            if (!string.IsNullOrEmpty(charID))
            {
                string charQuery = "SELECT * FROM mm_game_db_release.character_tb WHERE CharacterUID = @CharacterUID";
                DataTable charResult = ExecuteQueryWithParameters(charQuery, "mm_game_db_release", ("@CharacterUID", charID));
                CharacterTable.DataSource = charResult;

                if (charResult.Rows.Count > 0)
                {
                    string accountUID = charResult.Rows[0]["AccountUID"].ToString();

                    // Display account details in FrontAccountTable
                    string accountQuery = "SELECT * FROM mm_front_db.account_tb WHERE AccountUID = @AccountUID";
                    DataTable accountResult = ExecuteQueryWithParameters(accountQuery, "mm_front_db", ("@AccountUID", accountUID));
                    FrontAccountTable.DataSource = accountResult;

                    // Display user details in UserTable
                    string userQuery = "SELECT * FROM mm_user_db.user_tb WHERE AccountUID = @AccountUID";
                    DataTable userResult = ExecuteQueryWithParameters(userQuery, "mm_user_db", ("@AccountUID", accountUID));
                    UserTable.DataSource = userResult;

                    // Display skills in Skills table
                    string skillsQuery = "SELECT * FROM mm_game_db_release.skill_active_tb WHERE CharacterUID = @CharacterUID";
                    DataTable skillsResult = ExecuteQueryWithParameters(skillsQuery, "mm_game_db_release", ("@CharacterUID", charID));
                    Skills.DataSource = skillsResult;
                }

                // Check if CharacterUID exists in character_delete_tb
                string deleteQuery = "SELECT * FROM mm_game_db_release.character_delete_tb WHERE CharacterUID = @CharacterUID";
                DataTable deleteResult = ExecuteQueryWithParameters(deleteQuery, "mm_game_db_release", ("@CharacterUID", charID));
                CharacterDeleteTable.DataSource = deleteResult;
            }

            // Other searches remain unchanged...

            // Search by Email
            if (!string.IsNullOrEmpty(email))
            {
                string userQuery = "SELECT * FROM mm_user_db.user_tb WHERE Email = @Email";
                DataTable userResult = ExecuteQueryWithParameters(userQuery, "mm_user_db", ("@Email", email));
                UserTable.DataSource = userResult;

                // Additional queries for Email search remain unchanged...
            }

            // Search by PasswordHash
            if (!string.IsNullOrEmpty(passwordHash))
            {
                string userQuery = "SELECT * FROM mm_user_db.user_tb WHERE PasswordHash = @PasswordHash";
                DataTable userResult = ExecuteQueryWithParameters(userQuery, "mm_user_db", ("@PasswordHash", passwordHash));
                UserTable.DataSource = userResult;

                // Additional queries for PasswordHash search remain unchanged...
            }
        }
        private DataTable ExecuteQueryWithParameters(string query, string databaseName, params (string, object)[] parameters)
        {
            DataTable resultTable = new DataTable();

            try
            {
                string connectionString = DatabaseConfiguration.GetConnectionString(databaseName);
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    using (var command = new MySqlCommand(query, connection))
                    {
                        foreach (var param in parameters)
                        {
                            command.Parameters.AddWithValue(param.Item1, param.Item2);
                        }
                        using (var adapter = new MySqlDataAdapter(command))
                        {
                            adapter.Fill(resultTable);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return resultTable;
        }
        #endregion
    }
}