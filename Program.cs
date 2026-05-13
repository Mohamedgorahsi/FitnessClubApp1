using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace FitnessClubApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    // ═══════════════════════════════════════
    // DATABASE HELPER
    // ═══════════════════════════════════════
    static class DB
    {
        public static string Server = "";
        public static string Database = "FitnessClubDB";

        public static string ConnStr
        {
            get { return "Server=" + Server + ";Database=" + Database + ";Trusted_Connection=True;"; }
        }

        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection c = new SqlConnection(ConnStr))
                {
                    c.Open();
                    return true;
                }
            }
            catch { return false; }
        }

        public static DataTable Query(string sql, SqlParameter[] prms = null)
        {
            using (SqlConnection c = new SqlConnection(ConnStr))
            {
                c.Open();
                SqlCommand cmd = new SqlCommand(sql, c);
                if (prms != null) cmd.Parameters.AddRange(prms);
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public static int Execute(string sql, SqlParameter[] prms = null)
        {
            using (SqlConnection c = new SqlConnection(ConnStr))
            {
                c.Open();
                SqlCommand cmd = new SqlCommand(sql, c);
                if (prms != null) cmd.Parameters.AddRange(prms);
                return cmd.ExecuteNonQuery();
            }
        }
    }

    // ═══════════════════════════════════════
    // MAIN FORM
    // ═══════════════════════════════════════
    class MainForm : Form
    {
        TabControl tabs;
        TextBox txtServer;
        Button btnConnect;
        Label lblStatus;

        public MainForm()
        {
            this.Text            = "Fitness Club & Personal Training Hub";
            this.Size            = new Size(950, 620);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.BackColor       = Color.FromArgb(240, 245, 255);
            this.MinimumSize     = new Size(900, 550);

            BuildConnectionBar();
            BuildTabs();
        }

        void BuildConnectionBar()
        {
            Panel bar = new Panel();
            bar.Dock      = DockStyle.Top;
            bar.Height    = 50;
            bar.BackColor = Color.FromArgb(30, 58, 138);
            bar.Padding   = new Padding(10, 8, 10, 8);

            Label title = new Label();
            title.Text      = "FITNESS CLUB  |";
            title.ForeColor = Color.White;
            title.Font      = new Font("Segoe UI", 11, FontStyle.Bold);
            title.AutoSize  = true;
            title.Location  = new Point(10, 14);
            bar.Controls.Add(title);

            Label lblSrv = new Label();
            lblSrv.Text      = "Server:";
            lblSrv.ForeColor = Color.White;
            lblSrv.Font      = new Font("Segoe UI", 9);
            lblSrv.AutoSize  = true;
            lblSrv.Location  = new Point(200, 17);
            bar.Controls.Add(lblSrv);

            txtServer          = new TextBox();
            txtServer.Text = "DESKTOP-4208UP9\\SQLEXPRESS";
            txtServer.Location = new Point(255, 13);
            txtServer.Width    = 180;
            txtServer.Font     = new Font("Segoe UI", 9);
            bar.Controls.Add(txtServer);

            btnConnect          = new Button();
            btnConnect.Text     = "Connect";
            btnConnect.Location = new Point(445, 11);
            btnConnect.Width    = 90;
            btnConnect.Height   = 28;
            btnConnect.BackColor = Color.FromArgb(59, 130, 246);
            btnConnect.ForeColor = Color.White;
            btnConnect.FlatStyle = FlatStyle.Flat;
            btnConnect.Font      = new Font("Segoe UI", 9, FontStyle.Bold);
            btnConnect.FlatAppearance.BorderSize = 0;
            btnConnect.Click    += BtnConnect_Click;
            bar.Controls.Add(btnConnect);

            lblStatus          = new Label();
            lblStatus.Text     = "Not connected";
            lblStatus.ForeColor = Color.FromArgb(255, 200, 200);
            lblStatus.Font     = new Font("Segoe UI", 9);
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(545, 17);
            bar.Controls.Add(lblStatus);

            this.Controls.Add(bar);
        }

        void BtnConnect_Click(object sender, EventArgs e)
        {
            DB.Server = txtServer.Text.Trim();
            if (DB.TestConnection())
            {
                lblStatus.ForeColor = Color.FromArgb(150, 255, 150);
                lblStatus.Text      = "Connected to " + DB.Server;
                LoadAllTabs();
            }
            else
            {
                lblStatus.ForeColor = Color.FromArgb(255, 150, 150);
                lblStatus.Text      = "Connection failed. Check server name.";
            }
        }

        void BuildTabs()
        {
            tabs           = new TabControl();
            tabs.Dock      = DockStyle.Fill;
            tabs.Font      = new Font("Segoe UI", 10, FontStyle.Bold);
            tabs.BackColor = Color.White;

            string[] names = { "Members", "Trainers", "Sessions", "Reservations", "Subscriptions", "Check-ins" };
            foreach (string name in names)
            {
                TabPage tp = new TabPage(name);
                tp.BackColor = Color.FromArgb(240, 245, 255);
                tabs.TabPages.Add(tp);
            }

            this.Controls.Add(tabs);
        }

        void LoadAllTabs()
        {
            tabs.TabPages[0].Controls.Clear(); tabs.TabPages[0].Controls.Add(new MembersPanel());
            tabs.TabPages[1].Controls.Clear(); tabs.TabPages[1].Controls.Add(new TrainersPanel());
            tabs.TabPages[2].Controls.Clear(); tabs.TabPages[2].Controls.Add(new SessionsPanel());
            tabs.TabPages[3].Controls.Clear(); tabs.TabPages[3].Controls.Add(new ReservationsPanel());
            tabs.TabPages[4].Controls.Clear(); tabs.TabPages[4].Controls.Add(new SubscriptionsPanel());
            tabs.TabPages[5].Controls.Clear(); tabs.TabPages[5].Controls.Add(new CheckinsPanel());
        }
    }

    // ═══════════════════════════════════════
    // BASE PANEL
    // ═══════════════════════════════════════
    class BasePanel : Panel
    {
        protected DataGridView grid;
        protected Panel formPanel;
        protected Label lblMsg;

        public BasePanel()
        {
            this.Dock      = DockStyle.Fill;
            this.BackColor = Color.FromArgb(240, 245, 255);

            grid = new DataGridView();
            grid.Dock                  = DockStyle.Fill;
            grid.ReadOnly              = true;
            grid.AllowUserToAddRows    = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor       = Color.White;
            grid.BorderStyle           = BorderStyle.None;
            grid.RowHeadersVisible     = false;
            grid.Font                  = new Font("Segoe UI", 9);
            grid.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 58, 138);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 10, FontStyle.Bold);
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 245, 255);

            formPanel           = new Panel();
            formPanel.Dock      = DockStyle.Bottom;
            formPanel.Height    = 160;
            formPanel.BackColor = Color.White;
            formPanel.Padding   = new Padding(10);

            lblMsg           = new Label();
            lblMsg.AutoSize  = true;
            lblMsg.Font      = new Font("Segoe UI", 9);
            lblMsg.Location  = new Point(10, 130);
            formPanel.Controls.Add(lblMsg);

            this.Controls.Add(grid);
            this.Controls.Add(formPanel);
        }

        protected void Msg(string text, bool ok)
        {
            lblMsg.ForeColor = ok ? Color.FromArgb(22, 163, 74) : Color.FromArgb(220, 38, 38);
            lblMsg.Text      = (ok ? "✓ " : "✗ ") + text;
        }

        protected Button MakeBtn(string text, Color color, int x, int y, int w = 140)
        {
            Button b = new Button();
            b.Text      = text;
            b.Location  = new Point(x, y);
            b.Size      = new Size(w, 34);
            b.BackColor = color;
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            b.Font      = new Font("Segoe UI", 9, FontStyle.Bold);
            b.FlatAppearance.BorderSize = 0;
            b.Cursor    = Cursors.Hand;
            return b;
        }

        protected TextBox MakeTxt(int x, int y, int w = 150)
        {
            TextBox t = new TextBox();
            t.Location     = new Point(x, y);
            t.Width        = w;
            t.Font         = new Font("Segoe UI", 9);
            t.BorderStyle  = BorderStyle.FixedSingle;
            return t;
        }

        protected Label MakeLbl(string text, int x, int y)
        {
            Label l = new Label();
            l.Text     = text;
            l.Location = new Point(x, y);
            l.AutoSize = true;
            l.Font     = new Font("Segoe UI", 9, FontStyle.Bold);
            l.ForeColor = Color.FromArgb(30, 41, 59);
            return l;
        }

        protected DataGridViewRow SelRow
        {
            get { return grid.SelectedRows.Count > 0 ? grid.SelectedRows[0] : null; }
        }
    }

    // ═══════════════════════════════════════
    // MEMBERS PANEL
    // ═══════════════════════════════════════
    class MembersPanel : BasePanel
    {
        TextBox txtID, txtName, txtPhone;

        public MembersPanel()
        {
            // Labels & Inputs
            formPanel.Controls.Add(MakeLbl("Member ID:", 10, 10));
            txtID    = MakeTxt(10, 28, 80);
            formPanel.Controls.Add(txtID);

            formPanel.Controls.Add(MakeLbl("Member Name:", 105, 10));
            txtName  = MakeTxt(105, 28, 180);
            formPanel.Controls.Add(txtName);

            formPanel.Controls.Add(MakeLbl("Phone:", 300, 10));
            txtPhone = MakeTxt(300, 28, 140);
            formPanel.Controls.Add(txtPhone);

            // Buttons
            Button btnInsert = MakeBtn("Insert Member", Color.FromArgb(34, 197, 94), 10, 75);
            Button btnDelete = MakeBtn("Delete Member", Color.FromArgb(239, 68, 68), 160, 75);
            Button btnUpdate = MakeBtn("Update Phone", Color.FromArgb(234, 179, 8), 310, 75);
            Button btnLoad = MakeBtn("Refresh", Color.FromArgb(59, 130, 246), 460, 75, 100);

            btnUpdate.ForeColor = Color.Black;

            btnInsert.Click += (s, e) => Insert();
            btnDelete.Click += (s, e) => Delete();
            btnUpdate.Click += (s, e) => UpdatePhone();
            btnLoad.Click   += (s, e) => Load();

            formPanel.Controls.AddRange(new Control[] { btnInsert, btnDelete, btnUpdate, btnLoad });

            // Note
            Label note = new Label();
            note.Text      = "Tip: Click any row to auto-fill the fields.";
            note.Font      = new Font("Segoe UI", 8);
            note.ForeColor = Color.Gray;
            note.AutoSize  = true;
            note.Location  = new Point(10, 112);
            formPanel.Controls.Add(note);

            grid.SelectionChanged += (s, e) =>
            {
                if (SelRow == null) return;
                txtID.Text    = SelRow.Cells["MEMBERID"].Value    != null ? SelRow.Cells["MEMBERID"].Value.ToString() : "";
                txtName.Text  = SelRow.Cells["MEMBERNAME"].Value  != null ? SelRow.Cells["MEMBERNAME"].Value.ToString() : "";
                txtPhone.Text = SelRow.Cells["PHONE"].Value       != null ? SelRow.Cells["PHONE"].Value.ToString() : "";
            };

            Load();
        }

        void Load()
        {
            try { grid.DataSource = DB.Query("SELECT MEMBERID, MEMBERNAME, PHONE FROM MEMBER ORDER BY MEMBERID"); }
            catch (Exception ex) { Msg(ex.Message, false); }
        }

        void Insert()
        {
            int id;
            if (!int.TryParse(txtID.Text.Trim(), out id)) { Msg("Invalid Member ID.", false); return; }
            if (string.IsNullOrEmpty(txtName.Text.Trim())) { Msg("Name is required.", false); return; }
            if (string.IsNullOrEmpty(txtPhone.Text.Trim())) { Msg("Phone is required.", false); return; }
            try
            {
                DB.Execute("INSERT INTO MEMBER (MEMBERID, MEMBERNAME, PHONE) VALUES (@ID, @N, @P)",
                    new SqlParameter[] {
                        new SqlParameter("@ID", id),
                        new SqlParameter("@N",  txtName.Text.Trim()),
                        new SqlParameter("@P",  txtPhone.Text.Trim())
                    });
                Msg("Member '" + txtName.Text + "' inserted successfully.", true);
                Load();
            }
            catch (Exception ex) { Msg(ex.Message, false); }
        }

        void Delete()
        {
            int id;
            if (!int.TryParse(txtID.Text.Trim(), out id)) { Msg("Select a member first.", false); return; }
            if (MessageBox.Show("Delete Member ID " + id + "?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                int rows = DB.Execute("DELETE FROM MEMBER WHERE MEMBERID = @ID",
                    new SqlParameter[] { new SqlParameter("@ID", id) });
                Msg(rows > 0 ? "Member " + id + " deleted." : "Member not found.", rows > 0);
                Load();
            }
            catch (Exception ex) { Msg(ex.Message, false); }
        }

        void UpdatePhone()
        {
            int id;
            if (!int.TryParse(txtID.Text.Trim(), out id)) { Msg("Select a member first.", false); return; }
            if (string.IsNullOrEmpty(txtPhone.Text.Trim())) { Msg("Enter a new phone.", false); return; }
            try
            {
                int rows = DB.Execute("UPDATE MEMBER SET PHONE = @P WHERE MEMBERID = @ID",
                    new SqlParameter[] {
                        new SqlParameter("@P",  txtPhone.Text.Trim()),
                        new SqlParameter("@ID", id)
                    });
                Msg(rows > 0 ? "Phone updated for Member " + id + "." : "Member not found.", rows > 0);
                Load();
            }
            catch (Exception ex) { Msg(ex.Message, false); }
        }
    }

    // ═══════════════════════════════════════
    // TRAINERS PANEL
    // ═══════════════════════════════════════
    class TrainersPanel : BasePanel
    {
        TextBox txtID, txtName, txtSpec;

        public TrainersPanel()
        {
            formPanel.Controls.Add(MakeLbl("Trainer ID:", 10, 10));
            txtID   = MakeTxt(10, 28, 80);
            formPanel.Controls.Add(txtID);

            formPanel.Controls.Add(MakeLbl("Trainer Name:", 105, 10));
            txtName = MakeTxt(105, 28, 180);
            formPanel.Controls.Add(txtName);

            formPanel.Controls.Add(MakeLbl("Specialty:", 300, 10));
            txtSpec = MakeTxt(300, 28, 180);
            formPanel.Controls.Add(txtSpec);

            Button btnInsert = MakeBtn("Insert Trainer", Color.FromArgb(34, 197, 94), 10, 75);
            Button btnLoad = MakeBtn("Refresh", Color.FromArgb(59, 130, 246), 160, 75, 100);

            btnInsert.Click += (s, e) => Insert();
            btnLoad.Click   += (s, e) => Load();

            formPanel.Controls.AddRange(new Control[] { btnInsert, btnLoad });

            grid.SelectionChanged += (s, e) =>
            {
                if (SelRow == null) return;
                txtID.Text   = SelRow.Cells["TRAINERID"].Value   != null ? SelRow.Cells["TRAINERID"].Value.ToString() : "";
                txtName.Text = SelRow.Cells["TRAINERNAME"].Value != null ? SelRow.Cells["TRAINERNAME"].Value.ToString() : "";
                txtSpec.Text = SelRow.Cells["SPECIALTY"].Value   != null ? SelRow.Cells["SPECIALTY"].Value.ToString() : "";
            };

            Load();
        }

        void Load()
        {
            try { grid.DataSource = DB.Query("SELECT TRAINERID, TRAINERNAME, SPECIALTY FROM TRAINER ORDER BY TRAINERID"); }
            catch (Exception ex) { Msg(ex.Message, false); }
        }

        void Insert()
        {
            int id;
            if (!int.TryParse(txtID.Text.Trim(), out id)) { Msg("Invalid Trainer ID.", false); return; }
            if (string.IsNullOrEmpty(txtName.Text.Trim())) { Msg("Name is required.", false); return; }
            if (string.IsNullOrEmpty(txtSpec.Text.Trim())) { Msg("Specialty is required.", false); return; }
            try
            {
                DB.Execute("INSERT INTO TRAINER (TRAINERID, TRAINERNAME, SPECIALTY) VALUES (@ID, @N, @S)",
                    new SqlParameter[] {
                        new SqlParameter("@ID", id),
                        new SqlParameter("@N",  txtName.Text.Trim()),
                        new SqlParameter("@S",  txtSpec.Text.Trim())
                    });
                Msg("Trainer '" + txtName.Text + "' inserted successfully.", true);
                Load();
            }
            catch (Exception ex) { Msg(ex.Message, false); }
        }
    }

    // ═══════════════════════════════════════
    // SESSIONS PANEL
    // ═══════════════════════════════════════
    class SessionsPanel : BasePanel
    {
        TextBox txtID, txtCap;

        public SessionsPanel()
        {
            formPanel.Controls.Add(MakeLbl("Session ID:", 10, 10));
            txtID  = MakeTxt(10, 28, 80);
            formPanel.Controls.Add(txtID);

            formPanel.Controls.Add(MakeLbl("New Capacity:", 105, 10));
            txtCap = MakeTxt(105, 28, 100);
            formPanel.Controls.Add(txtCap);

            Button btnUpdate = MakeBtn("Update Capacity", Color.FromArgb(234, 179, 8), 10, 75, 160);
            Button btnLoad = MakeBtn("Refresh", Color.FromArgb(59, 130, 246), 180, 75, 100);

            btnUpdate.ForeColor = Color.Black;
            btnUpdate.Click    += (s, e) => UpdateCap();
            btnLoad.Click      += (s, e) => Load();

            formPanel.Controls.AddRange(new Control[] { btnUpdate, btnLoad });

            Label note = new Label();
            note.Text      = "Note: Capacity must be greater than 0.";
            note.Font      = new Font("Segoe UI", 8);
            note.ForeColor = Color.Gray;
            note.AutoSize  = true;
            note.Location  = new Point(10, 112);
            formPanel.Controls.Add(note);

            grid.SelectionChanged += (s, e) =>
            {
                if (SelRow == null) return;
                txtID.Text  = SelRow.Cells["SESSIONID"].Value != null ? SelRow.Cells["SESSIONID"].Value.ToString() : "";
                txtCap.Text = SelRow.Cells["CAPACITY"].Value  != null ? SelRow.Cells["CAPACITY"].Value.ToString() : "";
            };

            Load();
        }

        void Load()
        {
            try
            {
                grid.DataSource = DB.Query(
                    "SELECT s.SESSIONID, z.ZONENAME, s.DISCIPLINE, s.CAPACITY, s.SESSIONDATE " +
                    "FROM [SESSION] s INNER JOIN ZONE z ON s.ZONEID = z.ZONEID ORDER BY s.SESSIONID");
            }
            catch (Exception ex) { Msg(ex.Message, false); }
        }

        void UpdateCap()
        {
            int id, cap;
            if (!int.TryParse(txtID.Text.Trim(), out id)) { Msg("Select a session first.", false); return; }
            if (!int.TryParse(txtCap.Text.Trim(), out cap) || cap <= 0) { Msg("Capacity must be > 0.", false); return; }
            try
            {
                int rows = DB.Execute("UPDATE [SESSION] SET CAPACITY = @C WHERE SESSIONID = @ID",
                    new SqlParameter[] {
                        new SqlParameter("@C",  cap),
                        new SqlParameter("@ID", id)
                    });
                Msg(rows > 0 ? "Capacity updated to " + cap + " for Session " + id + "." : "Session not found.", rows > 0);
                Load();
            }
            catch (Exception ex) { Msg(ex.Message, false); }
        }
    }

    // ═══════════════════════════════════════
    // RESERVATIONS PANEL
    // ═══════════════════════════════════════
    class ReservationsPanel : BasePanel
    {
        TextBox txtID;

        public ReservationsPanel()
        {
            formPanel.Controls.Add(MakeLbl("Reservation ID:", 10, 10));
            txtID = MakeTxt(10, 28, 100);
            formPanel.Controls.Add(txtID);

            Button btnDelete = MakeBtn("Delete (Pending only)", Color.FromArgb(239, 68, 68), 10, 75, 180);
            Button btnLoad = MakeBtn("Refresh", Color.FromArgb(59, 130, 246), 200, 75, 100);

            btnDelete.Click += (s, e) => Delete();
            btnLoad.Click   += (s, e) => Load();

            formPanel.Controls.AddRange(new Control[] { btnDelete, btnLoad });

            Label note = new Label();
            note.Text      = "Note: Only 'Pending' reservations can be deleted.";
            note.Font      = new Font("Segoe UI", 8);
            note.ForeColor = Color.Gray;
            note.AutoSize  = true;
            note.Location  = new Point(10, 112);
            formPanel.Controls.Add(note);

            grid.SelectionChanged += (s, e) =>
            {
                if (SelRow == null) return;
                txtID.Text = SelRow.Cells["RESID"].Value != null ? SelRow.Cells["RESID"].Value.ToString() : "";
            };

            grid.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                string status = grid.Rows[e.RowIndex].Cells["STATUS"].Value != null
                    ? grid.Rows[e.RowIndex].Cells["STATUS"].Value.ToString() : "";
                if (status == "Confirmed") grid.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(22, 163, 74);
                else if (status == "Pending") grid.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(202, 138, 4);
                else if (status == "Cancelled") grid.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(220, 38, 38);
            };

            Load();
        }

        void Load()
        {
            try
            {
                grid.DataSource = DB.Query(
                    "SELECT r.RESID, m.MEMBERNAME, s.DISCIPLINE, r.RESERVATIONDATE, r.STATUS " +
                    "FROM RESERVATION r " +
                    "INNER JOIN MEMBER m ON r.MEMBERID = m.MEMBERID " +
                    "INNER JOIN [SESSION] s ON r.SESSIONID = s.SESSIONID " +
                    "ORDER BY r.RESID");
            }
            catch (Exception ex) { Msg(ex.Message, false); }
        }

        void Delete()
        {
            int id;
            if (!int.TryParse(txtID.Text.Trim(), out id)) { Msg("Select a reservation first.", false); return; }
            try
            {
                int rows = DB.Execute("DELETE FROM RESERVATION WHERE RESID = @ID AND STATUS = 'Pending'",
                    new SqlParameter[] { new SqlParameter("@ID", id) });
                Msg(rows > 0
                    ? "Reservation " + id + " deleted successfully."
                    : "Cannot delete. Reservation " + id + " is not Pending.", rows > 0);
                Load();
            }
            catch (Exception ex) { Msg(ex.Message, false); }
        }
    }

    // ═══════════════════════════════════════
    // SUBSCRIPTIONS PANEL
    // ═══════════════════════════════════════
    class SubscriptionsPanel : BasePanel
    {
        public SubscriptionsPanel()
        {
            formPanel.Height = 55;
            Button btnLoad = MakeBtn("Refresh", Color.FromArgb(59, 130, 246), 10, 10, 100);
            btnLoad.Click += (s, e) => Load();
            formPanel.Controls.Add(btnLoad);
            Load();
        }

        void Load()
        {
            try
            {
                grid.DataSource = DB.Query(
                    "SELECT su.SUBID, m.MEMBERNAME, su.TYPE, su.COST, su.DURATION, su.STARTDATE " +
                    "FROM SUBSCRIPTION su " +
                    "INNER JOIN MEMBER m ON su.MEMBERID = m.MEMBERID " +
                    "ORDER BY su.SUBID");
            }
            catch (Exception ex) { Msg(ex.Message, false); }
        }
    }

    // ═══════════════════════════════════════
    // CHECK-INS PANEL
    // ═══════════════════════════════════════
    class CheckinsPanel : BasePanel
    {
        public CheckinsPanel()
        {
            formPanel.Height = 55;
            Button btnLoad = MakeBtn("Refresh", Color.FromArgb(59, 130, 246), 10, 10, 100);
            btnLoad.Click += (s, e) => Load();
            formPanel.Controls.Add(btnLoad);
            Load();
        }

        void Load()
        {
            try
            {
                grid.DataSource = DB.Query(
                    "SELECT c.CHECKINID, m.MEMBERNAME, c.CHECKINDATE, c.CHECKINTIME " +
                    "FROM CHECKIN c " +
                    "INNER JOIN MEMBER m ON c.MEMBERID = m.MEMBERID " +
                    "ORDER BY c.CHECKINID");
            }
            catch (Exception ex) { Msg(ex.Message, false); }
        }
    }
}
