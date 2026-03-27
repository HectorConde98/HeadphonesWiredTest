using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BluetoothHeadphoneTest
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        // Header
        private Panel panelHeader;
        private Label labelTitle;
        private Label labelDateTime;

        // Progress
        private Panel panelProgress;
        private Label labelProgress;
        private ProgressBar progressBarMain;

        // Main content
        private Panel panelContent;
        public Panel panelTestArea;

        // Footer
        private Panel panelFooter;
        private Button btnPass;
        private Button btnFail;
        private Label labelStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            if (disposing) _globalHook?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.SuspendLayout();

            // ── WINDOW STATE ─────────────────────────────────────
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.Bounds = Screen.PrimaryScreen.Bounds;
            this.MinimumSize = Screen.PrimaryScreen.Bounds.Size;
            this.MaximumSize = Screen.PrimaryScreen.Bounds.Size;

            // ── FORM ──────────────────────────────────────────────
            this.Text = "PRUEBA DE AUDÍFONOS BLUETOOTH";
            this.Size = new Size(900, 700);
            this.MinimumSize = new Size(900, 700);
            this.BackColor = ColorTranslator.FromHtml("#F4F7FC");
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10f);
            this.Load += MainForm_Load;

            // ── HEADER ────────────────────────────────────────────
            panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 160,
                BackColor = ColorTranslator.FromHtml("#E8EEF8"),
                Padding = new Padding(20, 0, 20, 0)
            };

            labelTitle = new Label
            {
                Text = "⬡  SISTEMA DE PRUEBA — AUDÍFONOS BLUETOOTH",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#0099BB"),
                AutoSize = false,
                Size = new Size(580, 40),
                Location = new Point(20, 20),
                TextAlign = ContentAlignment.MiddleLeft
            };

            labelDateTime = new Label
            {
                Text = DateTime.Now.ToString("dd/MMM/yyyy  HH:mm"),
                Font = new Font("Segoe UI", 9f),
                ForeColor = ColorTranslator.FromHtml("#5A6F90"),
                AutoSize = false,
                Size = new Size(200, 40),
                Location = new Point(2250, 20),
                TextAlign = ContentAlignment.MiddleRight
            };

            panelHeader.Controls.AddRange(new Control[] { labelTitle, labelDateTime });

            // Timer para fecha/hora
            var clockTimer = new System.Windows.Forms.Timer(components) { Interval = 1000, Enabled = true };
            clockTimer.Tick += (s, e) => RefreshDateTime();

            // ── PROGRESS ──────────────────────────────────────────
            panelProgress = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = ColorTranslator.FromHtml("#EAF0FA"),
                Padding = new Padding(20, 8, 20, 8)
            };

            labelProgress = new Label
            {
                Text = "Prueba 1 de 6",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#0099BB"),
                AutoSize = false,
                Size = new Size(160, 28),
                Location = new Point(30, 8),
                TextAlign = ContentAlignment.MiddleLeft
            };

            progressBarMain = new ProgressBar
            {
                Minimum = 0,
                Maximum = 100,
                Value = 0,
                Size = new Size(1550, 18),
                Location = new Point(190, 14),
                Style = ProgressBarStyle.Continuous
            };

            panelProgress.Controls.AddRange(new Control[] { labelProgress, progressBarMain });

            // ── CONTENT ───────────────────────────────────────────
            panelContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ColorTranslator.FromHtml("#F4F7FC"),
                Padding = new Padding(20)
            };

            panelTestArea = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };

            panelContent.Controls.Add(panelTestArea);

            // ── FOOTER ────────────────────────────────────────────
            panelFooter = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 72,
                BackColor = ColorTranslator.FromHtml("#E8EEF8"),
                Padding = new Padding(20, 10, 20, 10)
            };

            btnPass = new Button
            {
                Text = "✔  APROBADO",
                Size = new Size(160, 46),
                Location = new Point(20, 13),
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorTranslator.FromHtml("#00A85A"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnPass.FlatAppearance.BorderSize = 0;
            btnPass.Visible = false;

            btnFail = new Button
            {
                Text = "✘  FALLIDO",
                Size = new Size(160, 46),
                Location = new Point(196, 13),
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorTranslator.FromHtml("#CC2222"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnFail.FlatAppearance.BorderSize = 0;
            btnFail.Visible = false;

            labelStatus = new Label
            {
                Text = "Esperando inicio de prueba...",
                Font = new Font("Segoe UI", 9f, FontStyle.Italic),
                ForeColor = ColorTranslator.FromHtml("#5A6F90"),
                AutoSize = false,
                Size = new Size(820, 46),
                Location = new Point(20, 13),
                TextAlign = ContentAlignment.MiddleLeft
            };

            panelFooter.Controls.AddRange(new Control[] { btnPass, btnFail, labelStatus });

            // ── ASSEMBLE ──────────────────────────────────────────
            this.Controls.Add(panelContent);
            this.Controls.Add(panelProgress);
            this.Controls.Add(panelHeader);
            this.Controls.Add(panelFooter);

            // Expose refs
            this.BtnPass = btnPass;
            this.BtnFail = btnFail;
            this.LabelStatus = labelStatus;

            this.ResumeLayout(false);
        }

        // Public refs for TestStepManager
        public Button BtnPass { get; private set; }
        public Button BtnFail { get; private set; }
        public Label LabelStatus { get; private set; }
    }
}