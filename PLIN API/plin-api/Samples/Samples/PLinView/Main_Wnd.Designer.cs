namespace PLinView
{
    partial class MainWnd
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainWnd));
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem(new string[] {
            "0x01",
            "2",
            "Classic",
            "Subscriber",
            "0x01"}, -1);
            System.Windows.Forms.ListViewItem listViewItem2 = new System.Windows.Forms.ListViewItem("");
            System.Windows.Forms.ListViewItem listViewItem3 = new System.Windows.Forms.ListViewItem("");
            this.StatusBar = new System.Windows.Forms.StatusStrip();
            this.SB_LIN_Connect = new System.Windows.Forms.ToolStripStatusLabel();
            this.SB_LIN_Channel = new System.Windows.Forms.ToolStripStatusLabel();
            this.SB_LIN_Mode = new System.Windows.Forms.ToolStripStatusLabel();
            this.SB_LIN_Status = new System.Windows.Forms.ToolStripStatusLabel();
            this.SB_LIN_Overruns = new System.Windows.Forms.ToolStripStatusLabel();
            this.TransmitPopup = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.PM_Transmit_New = new System.Windows.Forms.ToolStripMenuItem();
            this.PM_Transmit_Edit = new System.Windows.Forms.ToolStripMenuItem();
            this.PM_Transmit_Delete = new System.Windows.Forms.ToolStripMenuItem();
            this.PM_Transmit_ClearAll = new System.Windows.Forms.ToolStripMenuItem();
            this.MM_File = new System.Windows.Forms.ToolStripMenuItem();
            this.MM_File_New = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.MM_File_Open = new System.Windows.Forms.ToolStripMenuItem();
            this.MM_File_Save = new System.Windows.Forms.ToolStripMenuItem();
            this.MM_File_SaveAs = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripSeparator();
            this.MM_File_Exit = new System.Windows.Forms.ToolStripMenuItem();
            this.MM_LIN = new System.Windows.Forms.ToolStripMenuItem();
            this.MM_LIN_Connect = new System.Windows.Forms.ToolStripMenuItem();
            this.MM_LIN_Disconnect = new System.Windows.Forms.ToolStripMenuItem();
            this.MM_LIN_Reset = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripSeparator();
            this.MM_LIN_GoToSleep = new System.Windows.Forms.ToolStripMenuItem();
            this.MM_LIN_WakeUp = new System.Windows.Forms.ToolStripMenuItem();
            this.MM_Transmit = new System.Windows.Forms.ToolStripMenuItem();
            this.MM_Transmit_New = new System.Windows.Forms.ToolStripMenuItem();
            this.MM_Transmit_Edit = new System.Windows.Forms.ToolStripMenuItem();
            this.MM_Transmit_Delete = new System.Windows.Forms.ToolStripMenuItem();
            this.MM_Transmit_ClearAll = new System.Windows.Forms.ToolStripMenuItem();
            this.MM_Transmit_Send = new System.Windows.Forms.ToolStripMenuItem();
            this.MM_Tools = new System.Windows.Forms.ToolStripMenuItem();
            this.MM_Tools_ResetGFT = new System.Windows.Forms.ToolStripMenuItem();
            this.MM_Help = new System.Windows.Forms.ToolStripMenuItem();
            this.MM_Help_Contents = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.MM_Help_About = new System.Windows.Forms.ToolStripMenuItem();
            this.MainMenu = new System.Windows.Forms.MenuStrip();
            this.StandardBar = new System.Windows.Forms.ToolStrip();
            this.TB_File_New = new System.Windows.Forms.ToolStripButton();
            this.TB_File_Open = new System.Windows.Forms.ToolStripButton();
            this.TB_File_Save = new System.Windows.Forms.ToolStripButton();
            this.TB_File_Exit = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.TB_LIN_Connect = new System.Windows.Forms.ToolStripButton();
            this.TB_LIN_Reset = new System.Windows.Forms.ToolStripButton();
            this.TB_Transmit_AddNew = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.TB_Help_Contents = new System.Windows.Forms.ToolStripButton();
            this.TB_Help_About = new System.Windows.Forms.ToolStripButton();
            this.SplitCtrClient = new System.Windows.Forms.SplitContainer();
            this.SplitCtrRcvXmt = new System.Windows.Forms.SplitContainer();
            this.lvReceive = new PLinView.peakListView();
            this.ColRcvID = new System.Windows.Forms.ColumnHeader();
            this.ColRcvLen = new System.Windows.Forms.ColumnHeader();
            this.ColRcvData = new System.Windows.Forms.ColumnHeader();
            this.ColRcvPeriod = new System.Windows.Forms.ColumnHeader();
            this.ColRcvCount = new System.Windows.Forms.ColumnHeader();
            this.ColRcvDirect = new System.Windows.Forms.ColumnHeader();
            this.ColRcvErrors = new System.Windows.Forms.ColumnHeader();
            this.ColRcvCST = new System.Windows.Forms.ColumnHeader();
            this.ColRcvCS = new System.Windows.Forms.ColumnHeader();
            this.ReceivePopup = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.PM_Tools_SelfReceive = new System.Windows.Forms.ToolStripMenuItem();
            this.PM_Receive_Delete = new System.Windows.Forms.ToolStripMenuItem();
            this.pbReceive = new System.Windows.Forms.PictureBox();
            this.lvTransmit = new PLinView.peakListView();
            this.ColXmtID = new System.Windows.Forms.ColumnHeader();
            this.ColXmtLen = new System.Windows.Forms.ColumnHeader();
            this.ColXmtData = new System.Windows.Forms.ColumnHeader();
            this.ColXmtCount = new System.Windows.Forms.ColumnHeader();
            this.ColXmtDirect = new System.Windows.Forms.ColumnHeader();
            this.ColXmtCST = new System.Windows.Forms.ColumnHeader();
            this.pbTransmit = new System.Windows.Forms.PictureBox();
            this.SplitCtrGFT = new System.Windows.Forms.SplitContainer();
            this.lvGFT = new PLinView.peakListView();
            this.ColGFTID = new System.Windows.Forms.ColumnHeader();
            this.ColGFTPID = new System.Windows.Forms.ColumnHeader();
            this.ColGFTDirect = new System.Windows.Forms.ColumnHeader();
            this.ColGFTLen = new System.Windows.Forms.ColumnHeader();
            this.ColGFTChecksum = new System.Windows.Forms.ColumnHeader();
            this.PanelGFT = new System.Windows.Forms.Panel();
            this.lbGFT = new System.Windows.Forms.Label();
            this.pgGFTDef = new System.Windows.Forms.PropertyGrid();
            this.cbGFT = new System.Windows.Forms.ComboBox();
            this.PanelProperties = new System.Windows.Forms.Panel();
            this.lbProperties = new System.Windows.Forms.Label();
            this.MainTimer = new System.Windows.Forms.Timer(this.components);
            this.OpenDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.SaveDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.OnlineHelp = new System.Windows.Forms.HelpProvider();
            this.StatusBar.SuspendLayout();
            this.TransmitPopup.SuspendLayout();
            this.MainMenu.SuspendLayout();
            this.StandardBar.SuspendLayout();
            this.SplitCtrClient.Panel1.SuspendLayout();
            this.SplitCtrClient.Panel2.SuspendLayout();
            this.SplitCtrClient.SuspendLayout();
            this.SplitCtrRcvXmt.Panel1.SuspendLayout();
            this.SplitCtrRcvXmt.Panel2.SuspendLayout();
            this.SplitCtrRcvXmt.SuspendLayout();
            this.ReceivePopup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbReceive)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTransmit)).BeginInit();
            this.SplitCtrGFT.Panel1.SuspendLayout();
            this.SplitCtrGFT.Panel2.SuspendLayout();
            this.SplitCtrGFT.SuspendLayout();
            this.PanelGFT.SuspendLayout();
            this.PanelProperties.SuspendLayout();
            this.SuspendLayout();
            // 
            // StatusBar
            // 
            this.StatusBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SB_LIN_Connect,
            this.SB_LIN_Channel,
            this.SB_LIN_Mode,
            this.SB_LIN_Status,
            this.SB_LIN_Overruns});
            this.StatusBar.Location = new System.Drawing.Point(0, 424);
            this.StatusBar.Name = "StatusBar";
            this.StatusBar.Size = new System.Drawing.Size(731, 22);
            this.StatusBar.TabIndex = 6;
            this.StatusBar.Text = "statusStrip1";
            // 
            // SB_LIN_Connect
            // 
            this.SB_LIN_Connect.ForeColor = System.Drawing.Color.Red;
            this.SB_LIN_Connect.Name = "SB_LIN_Connect";
            this.SB_LIN_Connect.Size = new System.Drawing.Size(86, 17);
            this.SB_LIN_Connect.Text = "Not connected";
            this.SB_LIN_Connect.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SB_LIN_Connect.DoubleClick += new System.EventHandler(this.LIN_Connect);
            // 
            // SB_LIN_Channel
            // 
            this.SB_LIN_Channel.ForeColor = System.Drawing.Color.Red;
            this.SB_LIN_Channel.Name = "SB_LIN_Channel";
            this.SB_LIN_Channel.Size = new System.Drawing.Size(0, 17);
            // 
            // SB_LIN_Mode
            // 
            this.SB_LIN_Mode.ForeColor = System.Drawing.Color.Red;
            this.SB_LIN_Mode.Name = "SB_LIN_Mode";
            this.SB_LIN_Mode.Size = new System.Drawing.Size(0, 17);
            // 
            // SB_LIN_Status
            // 
            this.SB_LIN_Status.ForeColor = System.Drawing.Color.Red;
            this.SB_LIN_Status.Name = "SB_LIN_Status";
            this.SB_LIN_Status.Size = new System.Drawing.Size(0, 17);
            // 
            // SB_LIN_Overruns
            // 
            this.SB_LIN_Overruns.Name = "SB_LIN_Overruns";
            this.SB_LIN_Overruns.Size = new System.Drawing.Size(0, 17);
            // 
            // TransmitPopup
            // 
            this.TransmitPopup.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.PM_Transmit_New,
            this.PM_Transmit_Edit,
            this.PM_Transmit_Delete,
            this.PM_Transmit_ClearAll});
            this.TransmitPopup.Name = "XmtPopup";
            this.TransmitPopup.Size = new System.Drawing.Size(173, 92);
            // 
            // PM_Transmit_New
            // 
            this.PM_Transmit_New.Image = global::PLinView.Properties.Resources.FrameNew;
            this.PM_Transmit_New.ImageTransparentColor = System.Drawing.Color.Fuchsia;
            this.PM_Transmit_New.Name = "PM_Transmit_New";
            this.PM_Transmit_New.ShortcutKeys = System.Windows.Forms.Keys.Insert;
            this.PM_Transmit_New.Size = new System.Drawing.Size(172, 22);
            this.PM_Transmit_New.Text = "&New...";
            this.PM_Transmit_New.Click += new System.EventHandler(this.Transmit_AddNew);
            // 
            // PM_Transmit_Edit
            // 
            this.PM_Transmit_Edit.Enabled = false;
            this.PM_Transmit_Edit.Name = "PM_Transmit_Edit";
            this.PM_Transmit_Edit.Size = new System.Drawing.Size(172, 22);
            this.PM_Transmit_Edit.Text = "&Edit...";
            this.PM_Transmit_Edit.Click += new System.EventHandler(this.Transmit_Edit);
            // 
            // PM_Transmit_Delete
            // 
            this.PM_Transmit_Delete.Enabled = false;
            this.PM_Transmit_Delete.Name = "PM_Transmit_Delete";
            this.PM_Transmit_Delete.ShortcutKeyDisplayString = "";
            this.PM_Transmit_Delete.ShortcutKeys = System.Windows.Forms.Keys.Delete;
            this.PM_Transmit_Delete.Size = new System.Drawing.Size(172, 22);
            this.PM_Transmit_Delete.Text = "&Delete";
            this.PM_Transmit_Delete.Click += new System.EventHandler(this.Transmit_Delete);
            // 
            // PM_Transmit_ClearAll
            // 
            this.PM_Transmit_ClearAll.Name = "PM_Transmit_ClearAll";
            this.PM_Transmit_ClearAll.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.Delete)));
            this.PM_Transmit_ClearAll.Size = new System.Drawing.Size(172, 22);
            this.PM_Transmit_ClearAll.Text = "&Clear all";
            this.PM_Transmit_ClearAll.Click += new System.EventHandler(this.Transmit_ClearAll);
            // 
            // MM_File
            // 
            this.MM_File.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MM_File_New,
            this.toolStripMenuItem1,
            this.MM_File_Open,
            this.MM_File_Save,
            this.MM_File_SaveAs,
            this.toolStripMenuItem4,
            this.MM_File_Exit});
            this.MM_File.Name = "MM_File";
            this.MM_File.Size = new System.Drawing.Size(37, 20);
            this.MM_File.Text = "&File";
            // 
            // MM_File_New
            // 
            this.MM_File_New.Image = global::PLinView.Properties.Resources.FileNew;
            this.MM_File_New.ImageTransparentColor = System.Drawing.Color.Fuchsia;
            this.MM_File_New.Name = "MM_File_New";
            this.MM_File_New.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.MM_File_New.Size = new System.Drawing.Size(155, 22);
            this.MM_File_New.Text = "&New";
            this.MM_File_New.Click += new System.EventHandler(this.File_New);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(152, 6);
            // 
            // MM_File_Open
            // 
            this.MM_File_Open.Image = global::PLinView.Properties.Resources.FileOpen;
            this.MM_File_Open.ImageTransparentColor = System.Drawing.Color.Fuchsia;
            this.MM_File_Open.Name = "MM_File_Open";
            this.MM_File_Open.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.MM_File_Open.Size = new System.Drawing.Size(155, 22);
            this.MM_File_Open.Text = "&Open...";
            this.MM_File_Open.Click += new System.EventHandler(this.File_Open);
            // 
            // MM_File_Save
            // 
            this.MM_File_Save.Image = global::PLinView.Properties.Resources.FileSave;
            this.MM_File_Save.ImageTransparentColor = System.Drawing.Color.Fuchsia;
            this.MM_File_Save.Name = "MM_File_Save";
            this.MM_File_Save.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.MM_File_Save.Size = new System.Drawing.Size(155, 22);
            this.MM_File_Save.Text = "&Save";
            this.MM_File_Save.Click += new System.EventHandler(this.File_Save);
            // 
            // MM_File_SaveAs
            // 
            this.MM_File_SaveAs.Image = global::PLinView.Properties.Resources.FileSaveAs;
            this.MM_File_SaveAs.ImageTransparentColor = System.Drawing.Color.Fuchsia;
            this.MM_File_SaveAs.Name = "MM_File_SaveAs";
            this.MM_File_SaveAs.Size = new System.Drawing.Size(155, 22);
            this.MM_File_SaveAs.Text = "Save &As...";
            this.MM_File_SaveAs.Click += new System.EventHandler(this.File_SaveAs);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(152, 6);
            // 
            // MM_File_Exit
            // 
            this.MM_File_Exit.Image = global::PLinView.Properties.Resources.ApplicationExit;
            this.MM_File_Exit.ImageTransparentColor = System.Drawing.Color.Fuchsia;
            this.MM_File_Exit.Name = "MM_File_Exit";
            this.MM_File_Exit.Size = new System.Drawing.Size(155, 22);
            this.MM_File_Exit.Text = "&Exit";
            this.MM_File_Exit.Click += new System.EventHandler(this.File_Exit);
            // 
            // MM_LIN
            // 
            this.MM_LIN.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MM_LIN_Connect,
            this.MM_LIN_Disconnect,
            this.MM_LIN_Reset,
            this.toolStripMenuItem3,
            this.MM_LIN_GoToSleep,
            this.MM_LIN_WakeUp});
            this.MM_LIN.Name = "MM_LIN";
            this.MM_LIN.Size = new System.Drawing.Size(37, 20);
            this.MM_LIN.Text = "&LIN";
            // 
            // MM_LIN_Connect
            // 
            this.MM_LIN_Connect.Image = global::PLinView.Properties.Resources.Connect;
            this.MM_LIN_Connect.ImageTransparentColor = System.Drawing.Color.Fuchsia;
            this.MM_LIN_Connect.Name = "MM_LIN_Connect";
            this.MM_LIN_Connect.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
            this.MM_LIN_Connect.Size = new System.Drawing.Size(170, 22);
            this.MM_LIN_Connect.Text = "&Connect...";
            this.MM_LIN_Connect.Click += new System.EventHandler(this.LIN_Connect);
            // 
            // MM_LIN_Disconnect
            // 
            this.MM_LIN_Disconnect.Name = "MM_LIN_Disconnect";
            this.MM_LIN_Disconnect.Size = new System.Drawing.Size(170, 22);
            this.MM_LIN_Disconnect.Text = "&Disconnect";
            this.MM_LIN_Disconnect.Click += new System.EventHandler(this.LIN_Disconnect);
            // 
            // MM_LIN_Reset
            // 
            this.MM_LIN_Reset.Image = global::PLinView.Properties.Resources.LINReset;
            this.MM_LIN_Reset.ImageTransparentColor = System.Drawing.Color.Fuchsia;
            this.MM_LIN_Reset.Name = "MM_LIN_Reset";
            this.MM_LIN_Reset.Size = new System.Drawing.Size(170, 22);
            this.MM_LIN_Reset.Text = "&Reset";
            this.MM_LIN_Reset.Click += new System.EventHandler(this.LIN_Reset);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(167, 6);
            // 
            // MM_LIN_GoToSleep
            // 
            this.MM_LIN_GoToSleep.Name = "MM_LIN_GoToSleep";
            this.MM_LIN_GoToSleep.Size = new System.Drawing.Size(170, 22);
            this.MM_LIN_GoToSleep.Text = "&Got to Sleep";
            this.MM_LIN_GoToSleep.Click += new System.EventHandler(this.LIN_GoToSleep);
            // 
            // MM_LIN_WakeUp
            // 
            this.MM_LIN_WakeUp.Name = "MM_LIN_WakeUp";
            this.MM_LIN_WakeUp.Size = new System.Drawing.Size(170, 22);
            this.MM_LIN_WakeUp.Text = "&Wake Up";
            this.MM_LIN_WakeUp.Click += new System.EventHandler(this.LIN_WakeUp);
            // 
            // MM_Transmit
            // 
            this.MM_Transmit.BackColor = System.Drawing.SystemColors.Control;
            this.MM_Transmit.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MM_Transmit_New,
            this.MM_Transmit_Edit,
            this.MM_Transmit_Delete,
            this.MM_Transmit_ClearAll,
            this.MM_Transmit_Send});
            this.MM_Transmit.Name = "MM_Transmit";
            this.MM_Transmit.Size = new System.Drawing.Size(66, 20);
            this.MM_Transmit.Text = "&Transmit";
            // 
            // MM_Transmit_New
            // 
            this.MM_Transmit_New.Image = global::PLinView.Properties.Resources.FrameNew;
            this.MM_Transmit_New.ImageTransparentColor = System.Drawing.Color.Fuchsia;
            this.MM_Transmit_New.Name = "MM_Transmit_New";
            this.MM_Transmit_New.ShortcutKeys = System.Windows.Forms.Keys.Insert;
            this.MM_Transmit_New.Size = new System.Drawing.Size(172, 22);
            this.MM_Transmit_New.Text = "&New...";
            this.MM_Transmit_New.Click += new System.EventHandler(this.Transmit_AddNew);
            // 
            // MM_Transmit_Edit
            // 
            this.MM_Transmit_Edit.Enabled = false;
            this.MM_Transmit_Edit.Name = "MM_Transmit_Edit";
            this.MM_Transmit_Edit.Size = new System.Drawing.Size(172, 22);
            this.MM_Transmit_Edit.Text = "&Edit...";
            this.MM_Transmit_Edit.Click += new System.EventHandler(this.Transmit_Edit);
            // 
            // MM_Transmit_Delete
            // 
            this.MM_Transmit_Delete.Enabled = false;
            this.MM_Transmit_Delete.Name = "MM_Transmit_Delete";
            this.MM_Transmit_Delete.ShortcutKeys = System.Windows.Forms.Keys.Delete;
            this.MM_Transmit_Delete.Size = new System.Drawing.Size(172, 22);
            this.MM_Transmit_Delete.Text = "&Delete";
            this.MM_Transmit_Delete.Click += new System.EventHandler(this.Transmit_Delete);
            // 
            // MM_Transmit_ClearAll
            // 
            this.MM_Transmit_ClearAll.Name = "MM_Transmit_ClearAll";
            this.MM_Transmit_ClearAll.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.Delete)));
            this.MM_Transmit_ClearAll.Size = new System.Drawing.Size(172, 22);
            this.MM_Transmit_ClearAll.Text = "&Clear all";
            this.MM_Transmit_ClearAll.Click += new System.EventHandler(this.Transmit_ClearAll);
            // 
            // MM_Transmit_Send
            // 
            this.MM_Transmit_Send.Name = "MM_Transmit_Send";
            this.MM_Transmit_Send.ShortcutKeyDisplayString = "Space";
            this.MM_Transmit_Send.Size = new System.Drawing.Size(172, 22);
            this.MM_Transmit_Send.Text = "&Send";
            this.MM_Transmit_Send.Click += new System.EventHandler(this.Transmit_Send);
            // 
            // MM_Tools
            // 
            this.MM_Tools.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MM_Tools_ResetGFT});
            this.MM_Tools.Name = "MM_Tools";
            this.MM_Tools.Size = new System.Drawing.Size(48, 20);
            this.MM_Tools.Text = "T&ools";
            // 
            // MM_Tools_ResetGFT
            // 
            this.MM_Tools_ResetGFT.Name = "MM_Tools_ResetGFT";
            this.MM_Tools_ResetGFT.Size = new System.Drawing.Size(126, 22);
            this.MM_Tools_ResetGFT.Text = "&Reset GFT";
            this.MM_Tools_ResetGFT.Click += new System.EventHandler(this.Tools_ResetGFT);
            // 
            // MM_Help
            // 
            this.MM_Help.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MM_Help_Contents,
            this.toolStripMenuItem2,
            this.MM_Help_About});
            this.MM_Help.Name = "MM_Help";
            this.MM_Help.Size = new System.Drawing.Size(44, 20);
            this.MM_Help.Text = "&Help";
            // 
            // MM_Help_Contents
            // 
            this.MM_Help_Contents.Image = global::PLinView.Properties.Resources.HelpContents;
            this.MM_Help_Contents.ImageTransparentColor = System.Drawing.Color.Fuchsia;
            this.MM_Help_Contents.Name = "MM_Help_Contents";
            this.MM_Help_Contents.Size = new System.Drawing.Size(157, 22);
            this.MM_Help_Contents.Text = "PLIN-View Help";
            this.MM_Help_Contents.Click += new System.EventHandler(this.Help_Help);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(154, 6);
            // 
            // MM_Help_About
            // 
            this.MM_Help_About.Image = global::PLinView.Properties.Resources.HelpAbout;
            this.MM_Help_About.ImageTransparentColor = System.Drawing.Color.Fuchsia;
            this.MM_Help_About.Name = "MM_Help_About";
            this.MM_Help_About.Size = new System.Drawing.Size(157, 22);
            this.MM_Help_About.Text = "&About...";
            this.MM_Help_About.Click += new System.EventHandler(this.Help_About);
            // 
            // MainMenu
            // 
            this.MainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MM_File,
            this.MM_LIN,
            this.MM_Transmit,
            this.MM_Tools,
            this.MM_Help});
            this.MainMenu.Location = new System.Drawing.Point(0, 0);
            this.MainMenu.Name = "MainMenu";
            this.MainMenu.Size = new System.Drawing.Size(731, 24);
            this.MainMenu.TabIndex = 4;
            this.MainMenu.Text = "menuStrip1";
            // 
            // StandardBar
            // 
            this.StandardBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TB_File_New,
            this.TB_File_Open,
            this.TB_File_Save,
            this.TB_File_Exit,
            this.toolStripSeparator1,
            this.TB_LIN_Connect,
            this.TB_LIN_Reset,
            this.TB_Transmit_AddNew,
            this.toolStripSeparator2,
            this.TB_Help_Contents,
            this.TB_Help_About});
            this.StandardBar.Location = new System.Drawing.Point(0, 24);
            this.StandardBar.Name = "StandardBar";
            this.StandardBar.Size = new System.Drawing.Size(731, 25);
            this.StandardBar.TabIndex = 9;
            this.StandardBar.Text = "toolStrip1";
            // 
            // TB_File_New
            // 
            this.TB_File_New.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.TB_File_New.Image = ((System.Drawing.Image)(resources.GetObject("TB_File_New.Image")));
            this.TB_File_New.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TB_File_New.Name = "TB_File_New";
            this.TB_File_New.Size = new System.Drawing.Size(23, 22);
            this.TB_File_New.Text = "New";
            this.TB_File_New.Click += new System.EventHandler(this.File_New);
            // 
            // TB_File_Open
            // 
            this.TB_File_Open.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.TB_File_Open.Image = ((System.Drawing.Image)(resources.GetObject("TB_File_Open.Image")));
            this.TB_File_Open.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TB_File_Open.Name = "TB_File_Open";
            this.TB_File_Open.Size = new System.Drawing.Size(23, 22);
            this.TB_File_Open.Text = "Open";
            this.TB_File_Open.Click += new System.EventHandler(this.File_Open);
            // 
            // TB_File_Save
            // 
            this.TB_File_Save.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.TB_File_Save.Image = global::PLinView.Properties.Resources.FileSave;
            this.TB_File_Save.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TB_File_Save.Name = "TB_File_Save";
            this.TB_File_Save.Size = new System.Drawing.Size(23, 22);
            this.TB_File_Save.Text = "Save";
            this.TB_File_Save.Click += new System.EventHandler(this.File_Save);
            // 
            // TB_File_Exit
            // 
            this.TB_File_Exit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.TB_File_Exit.Image = ((System.Drawing.Image)(resources.GetObject("TB_File_Exit.Image")));
            this.TB_File_Exit.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TB_File_Exit.Name = "TB_File_Exit";
            this.TB_File_Exit.Size = new System.Drawing.Size(23, 22);
            this.TB_File_Exit.Text = "Exit";
            this.TB_File_Exit.Click += new System.EventHandler(this.File_Exit);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // TB_LIN_Connect
            // 
            this.TB_LIN_Connect.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.TB_LIN_Connect.Image = ((System.Drawing.Image)(resources.GetObject("TB_LIN_Connect.Image")));
            this.TB_LIN_Connect.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TB_LIN_Connect.Name = "TB_LIN_Connect";
            this.TB_LIN_Connect.Size = new System.Drawing.Size(23, 22);
            this.TB_LIN_Connect.Text = "Connect";
            this.TB_LIN_Connect.Click += new System.EventHandler(this.LIN_Connect);
            // 
            // TB_LIN_Reset
            // 
            this.TB_LIN_Reset.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.TB_LIN_Reset.Image = ((System.Drawing.Image)(resources.GetObject("TB_LIN_Reset.Image")));
            this.TB_LIN_Reset.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TB_LIN_Reset.Name = "TB_LIN_Reset";
            this.TB_LIN_Reset.Size = new System.Drawing.Size(23, 22);
            this.TB_LIN_Reset.Text = "Reset";
            this.TB_LIN_Reset.Click += new System.EventHandler(this.LIN_Reset);
            // 
            // TB_Transmit_AddNew
            // 
            this.TB_Transmit_AddNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.TB_Transmit_AddNew.Image = ((System.Drawing.Image)(resources.GetObject("TB_Transmit_AddNew.Image")));
            this.TB_Transmit_AddNew.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TB_Transmit_AddNew.Name = "TB_Transmit_AddNew";
            this.TB_Transmit_AddNew.Size = new System.Drawing.Size(23, 22);
            this.TB_Transmit_AddNew.Text = "New Frame";
            this.TB_Transmit_AddNew.Click += new System.EventHandler(this.Transmit_AddNew);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // TB_Help_Contents
            // 
            this.TB_Help_Contents.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.TB_Help_Contents.Image = global::PLinView.Properties.Resources.HelpContents;
            this.TB_Help_Contents.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TB_Help_Contents.Name = "TB_Help_Contents";
            this.TB_Help_Contents.Size = new System.Drawing.Size(23, 22);
            this.TB_Help_Contents.Text = "PLIN-View Help";
            this.TB_Help_Contents.Click += new System.EventHandler(this.Help_Help);
            // 
            // TB_Help_About
            // 
            this.TB_Help_About.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.TB_Help_About.Image = global::PLinView.Properties.Resources.HelpAbout;
            this.TB_Help_About.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TB_Help_About.Name = "TB_Help_About";
            this.TB_Help_About.Size = new System.Drawing.Size(23, 22);
            this.TB_Help_About.Text = "About";
            this.TB_Help_About.Click += new System.EventHandler(this.Help_About);
            // 
            // SplitCtrClient
            // 
            this.SplitCtrClient.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SplitCtrClient.Location = new System.Drawing.Point(0, 49);
            this.SplitCtrClient.Name = "SplitCtrClient";
            // 
            // SplitCtrClient.Panel1
            // 
            this.SplitCtrClient.Panel1.Controls.Add(this.SplitCtrRcvXmt);
            // 
            // SplitCtrClient.Panel2
            // 
            this.SplitCtrClient.Panel2.Controls.Add(this.SplitCtrGFT);
            this.SplitCtrClient.Size = new System.Drawing.Size(731, 375);
            this.SplitCtrClient.SplitterDistance = 530;
            this.SplitCtrClient.TabIndex = 10;
            this.SplitCtrClient.TabStop = false;
            // 
            // SplitCtrRcvXmt
            // 
            this.SplitCtrRcvXmt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SplitCtrRcvXmt.Location = new System.Drawing.Point(0, 0);
            this.SplitCtrRcvXmt.Name = "SplitCtrRcvXmt";
            this.SplitCtrRcvXmt.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // SplitCtrRcvXmt.Panel1
            // 
            this.SplitCtrRcvXmt.Panel1.Controls.Add(this.lvReceive);
            this.SplitCtrRcvXmt.Panel1.Controls.Add(this.pbReceive);
            this.SplitCtrRcvXmt.Panel1MinSize = 85;
            // 
            // SplitCtrRcvXmt.Panel2
            // 
            this.SplitCtrRcvXmt.Panel2.Controls.Add(this.lvTransmit);
            this.SplitCtrRcvXmt.Panel2.Controls.Add(this.pbTransmit);
            this.SplitCtrRcvXmt.Panel2MinSize = 95;
            this.SplitCtrRcvXmt.Size = new System.Drawing.Size(530, 375);
            this.SplitCtrRcvXmt.SplitterDistance = 156;
            this.SplitCtrRcvXmt.TabIndex = 5;
            this.SplitCtrRcvXmt.TabStop = false;
            // 
            // lvReceive
            // 
            this.lvReceive.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ColRcvID,
            this.ColRcvLen,
            this.ColRcvData,
            this.ColRcvPeriod,
            this.ColRcvCount,
            this.ColRcvDirect,
            this.ColRcvErrors,
            this.ColRcvCST,
            this.ColRcvCS});
            this.lvReceive.ContextMenuStrip = this.ReceivePopup;
            this.lvReceive.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvReceive.DoubleBufferedEx = false;
            this.lvReceive.FullRowSelect = true;
            this.lvReceive.GridLines = true;
            this.lvReceive.HideSelection = false;
            this.lvReceive.Location = new System.Drawing.Point(30, 0);
            this.lvReceive.MultiSelect = false;
            this.lvReceive.Name = "lvReceive";
            this.lvReceive.ShowItemToolTips = true;
            this.lvReceive.Size = new System.Drawing.Size(500, 156);
            this.lvReceive.TabIndex = 8;
            this.lvReceive.UseCompatibleStateImageBehavior = false;
            this.lvReceive.View = System.Windows.Forms.View.Details;
            // 
            // ColRcvID
            // 
            this.ColRcvID.Text = "ID";
            this.ColRcvID.Width = 75;
            // 
            // ColRcvLen
            // 
            this.ColRcvLen.Text = "Length";
            this.ColRcvLen.Width = 52;
            // 
            // ColRcvData
            // 
            this.ColRcvData.Text = "Data";
            this.ColRcvData.Width = 165;
            // 
            // ColRcvPeriod
            // 
            this.ColRcvPeriod.Text = "Period";
            this.ColRcvPeriod.Width = 89;
            // 
            // ColRcvCount
            // 
            this.ColRcvCount.Text = "Count";
            // 
            // ColRcvDirect
            // 
            this.ColRcvDirect.Text = "Direction";
            // 
            // ColRcvErrors
            // 
            this.ColRcvErrors.Text = "Errors";
            // 
            // ColRcvCST
            // 
            this.ColRcvCST.Text = "CST";
            // 
            // ColRcvCS
            // 
            this.ColRcvCS.Text = "Checksum";
            // 
            // ReceivePopup
            // 
            this.ReceivePopup.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.PM_Tools_SelfReceive,
            this.PM_Receive_Delete});
            this.ReceivePopup.Name = "ReceivePopup";
            this.ReceivePopup.Size = new System.Drawing.Size(137, 48);
            // 
            // PM_Tools_SelfReceive
            // 
            this.PM_Tools_SelfReceive.Checked = true;
            this.PM_Tools_SelfReceive.CheckOnClick = true;
            this.PM_Tools_SelfReceive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.PM_Tools_SelfReceive.Name = "PM_Tools_SelfReceive";
            this.PM_Tools_SelfReceive.Size = new System.Drawing.Size(136, 22);
            this.PM_Tools_SelfReceive.Text = "Self Receive";
            this.PM_Tools_SelfReceive.Click += new System.EventHandler(this.Tools_SelfReceive);
            // 
            // PM_Receive_Delete
            // 
            this.PM_Receive_Delete.Name = "PM_Receive_Delete";
            this.PM_Receive_Delete.ShortcutKeys = System.Windows.Forms.Keys.Delete;
            this.PM_Receive_Delete.Size = new System.Drawing.Size(136, 22);
            this.PM_Receive_Delete.Text = "&Delete";
            this.PM_Receive_Delete.Click += new System.EventHandler(this.Receive_Delete);
            // 
            // pbReceive
            // 
            this.pbReceive.BackgroundImage = global::PLinView.Properties.Resources.Background;
            this.pbReceive.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbReceive.Dock = System.Windows.Forms.DockStyle.Left;
            this.pbReceive.Image = global::PLinView.Properties.Resources.RcvText;
            this.pbReceive.Location = new System.Drawing.Point(0, 0);
            this.pbReceive.Name = "pbReceive";
            this.pbReceive.Size = new System.Drawing.Size(30, 156);
            this.pbReceive.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pbReceive.TabIndex = 7;
            this.pbReceive.TabStop = false;
            // 
            // lvTransmit
            // 
            this.lvTransmit.AllowDrop = true;
            this.lvTransmit.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ColXmtID,
            this.ColXmtLen,
            this.ColXmtData,
            this.ColXmtCount,
            this.ColXmtDirect,
            this.ColXmtCST});
            this.lvTransmit.ContextMenuStrip = this.TransmitPopup;
            this.lvTransmit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvTransmit.DoubleBufferedEx = false;
            this.lvTransmit.FullRowSelect = true;
            this.lvTransmit.GridLines = true;
            this.lvTransmit.HideSelection = false;
            this.lvTransmit.Location = new System.Drawing.Point(30, 0);
            this.lvTransmit.MultiSelect = false;
            this.lvTransmit.Name = "lvTransmit";
            this.lvTransmit.ShowItemToolTips = true;
            this.lvTransmit.Size = new System.Drawing.Size(500, 215);
            this.lvTransmit.TabIndex = 8;
            this.lvTransmit.UseCompatibleStateImageBehavior = false;
            this.lvTransmit.View = System.Windows.Forms.View.Details;
            this.lvTransmit.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lvTransmit_MouseDoubleClick);
            this.lvTransmit.SelectedIndexChanged += new System.EventHandler(this.lvTransmit_SelectedIndexChanged);
            this.lvTransmit.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.lvTransmit_KeyPress);
            // 
            // ColXmtID
            // 
            this.ColXmtID.Text = "ID";
            this.ColXmtID.Width = 75;
            // 
            // ColXmtLen
            // 
            this.ColXmtLen.Text = "Length";
            this.ColXmtLen.Width = 52;
            // 
            // ColXmtData
            // 
            this.ColXmtData.Text = "Data";
            this.ColXmtData.Width = 255;
            // 
            // ColXmtCount
            // 
            this.ColXmtCount.Text = "Count";
            // 
            // ColXmtDirect
            // 
            this.ColXmtDirect.Text = "Direction";
            this.ColXmtDirect.Width = 77;
            // 
            // ColXmtCST
            // 
            this.ColXmtCST.Text = "CST";
            // 
            // pbTransmit
            // 
            this.pbTransmit.BackgroundImage = global::PLinView.Properties.Resources.Background;
            this.pbTransmit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbTransmit.Dock = System.Windows.Forms.DockStyle.Left;
            this.pbTransmit.Image = global::PLinView.Properties.Resources.XmtText;
            this.pbTransmit.Location = new System.Drawing.Point(0, 0);
            this.pbTransmit.Name = "pbTransmit";
            this.pbTransmit.Size = new System.Drawing.Size(30, 215);
            this.pbTransmit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pbTransmit.TabIndex = 7;
            this.pbTransmit.TabStop = false;
            // 
            // SplitCtrGFT
            // 
            this.SplitCtrGFT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SplitCtrGFT.Location = new System.Drawing.Point(0, 0);
            this.SplitCtrGFT.Name = "SplitCtrGFT";
            this.SplitCtrGFT.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // SplitCtrGFT.Panel1
            // 
            this.SplitCtrGFT.Panel1.Controls.Add(this.lvGFT);
            this.SplitCtrGFT.Panel1.Controls.Add(this.PanelGFT);
            // 
            // SplitCtrGFT.Panel2
            // 
            this.SplitCtrGFT.Panel2.Controls.Add(this.pgGFTDef);
            this.SplitCtrGFT.Panel2.Controls.Add(this.cbGFT);
            this.SplitCtrGFT.Panel2.Controls.Add(this.PanelProperties);
            this.SplitCtrGFT.Size = new System.Drawing.Size(197, 375);
            this.SplitCtrGFT.SplitterDistance = 156;
            this.SplitCtrGFT.TabIndex = 0;
            this.SplitCtrGFT.TabStop = false;
            // 
            // lvGFT
            // 
            this.lvGFT.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ColGFTID,
            this.ColGFTPID,
            this.ColGFTDirect,
            this.ColGFTLen,
            this.ColGFTChecksum});
            this.lvGFT.Cursor = System.Windows.Forms.Cursors.Default;
            this.lvGFT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvGFT.DoubleBufferedEx = false;
            this.lvGFT.FullRowSelect = true;
            this.lvGFT.HideSelection = false;
            this.lvGFT.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1,
            listViewItem2,
            listViewItem3});
            this.lvGFT.Location = new System.Drawing.Point(0, 25);
            this.lvGFT.Name = "lvGFT";
            this.lvGFT.ShowItemToolTips = true;
            this.lvGFT.Size = new System.Drawing.Size(197, 131);
            this.lvGFT.TabIndex = 22;
            this.lvGFT.UseCompatibleStateImageBehavior = false;
            this.lvGFT.View = System.Windows.Forms.View.Details;
            this.lvGFT.SelectedIndexChanged += new System.EventHandler(this.lvGFT_SelectedIndexChanged);
            // 
            // ColGFTID
            // 
            this.ColGFTID.Text = "ID";
            this.ColGFTID.Width = 48;
            // 
            // ColGFTPID
            // 
            this.ColGFTPID.Text = "PID";
            this.ColGFTPID.Width = 59;
            // 
            // ColGFTDirect
            // 
            this.ColGFTDirect.Text = "Direct.";
            // 
            // ColGFTLen
            // 
            this.ColGFTLen.Text = "Len.";
            this.ColGFTLen.Width = 53;
            // 
            // ColGFTChecksum
            // 
            this.ColGFTChecksum.Text = "CST";
            this.ColGFTChecksum.Width = 89;
            // 
            // PanelGFT
            // 
            this.PanelGFT.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("PanelGFT.BackgroundImage")));
            this.PanelGFT.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.PanelGFT.Controls.Add(this.lbGFT);
            this.PanelGFT.Dock = System.Windows.Forms.DockStyle.Top;
            this.PanelGFT.Location = new System.Drawing.Point(0, 0);
            this.PanelGFT.Name = "PanelGFT";
            this.PanelGFT.Size = new System.Drawing.Size(197, 25);
            this.PanelGFT.TabIndex = 18;
            // 
            // lbGFT
            // 
            this.lbGFT.AutoSize = true;
            this.lbGFT.BackColor = System.Drawing.Color.Transparent;
            this.lbGFT.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbGFT.Location = new System.Drawing.Point(3, 6);
            this.lbGFT.Name = "lbGFT";
            this.lbGFT.Size = new System.Drawing.Size(117, 13);
            this.lbGFT.TabIndex = 0;
            this.lbGFT.Text = "Global Frame Table";
            // 
            // pgGFTDef
            // 
            this.pgGFTDef.BackColor = System.Drawing.SystemColors.Control;
            this.pgGFTDef.CommandsBackColor = System.Drawing.SystemColors.Control;
            this.pgGFTDef.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pgGFTDef.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pgGFTDef.Location = new System.Drawing.Point(0, 46);
            this.pgGFTDef.Name = "pgGFTDef";
            this.pgGFTDef.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.pgGFTDef.Size = new System.Drawing.Size(197, 169);
            this.pgGFTDef.TabIndex = 20;
            this.pgGFTDef.PropertyValueChanged += new System.Windows.Forms.PropertyValueChangedEventHandler(this.pgGFTDef_PropertyValueChanged);
            // 
            // cbGFT
            // 
            this.cbGFT.Dock = System.Windows.Forms.DockStyle.Top;
            this.cbGFT.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbGFT.FormattingEnabled = true;
            this.cbGFT.Location = new System.Drawing.Point(0, 25);
            this.cbGFT.Name = "cbGFT";
            this.cbGFT.Size = new System.Drawing.Size(197, 21);
            this.cbGFT.TabIndex = 19;
            this.cbGFT.SelectedIndexChanged += new System.EventHandler(this.cbGFT_Change);
            this.cbGFT.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cbGFT_KeyDown);
            // 
            // PanelProperties
            // 
            this.PanelProperties.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("PanelProperties.BackgroundImage")));
            this.PanelProperties.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.PanelProperties.Controls.Add(this.lbProperties);
            this.PanelProperties.Dock = System.Windows.Forms.DockStyle.Top;
            this.PanelProperties.Location = new System.Drawing.Point(0, 0);
            this.PanelProperties.Name = "PanelProperties";
            this.PanelProperties.Size = new System.Drawing.Size(197, 25);
            this.PanelProperties.TabIndex = 18;
            // 
            // lbProperties
            // 
            this.lbProperties.AutoSize = true;
            this.lbProperties.BackColor = System.Drawing.Color.Transparent;
            this.lbProperties.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbProperties.Location = new System.Drawing.Point(3, 6);
            this.lbProperties.Name = "lbProperties";
            this.lbProperties.Size = new System.Drawing.Size(64, 13);
            this.lbProperties.TabIndex = 0;
            this.lbProperties.Text = "Properties";
            // 
            // MainTimer
            // 
            this.MainTimer.Interval = 500;
            this.MainTimer.Tick += new System.EventHandler(this.OnMainTimerTick);
            // 
            // OpenDialog1
            // 
            this.OpenDialog1.FileName = "openFileDialog1";
            this.OpenDialog1.Filter = "LIN frame files (*.lin)|*.lin";
            this.OpenDialog1.Title = "Open";
            // 
            // SaveDialog1
            // 
            this.SaveDialog1.Filter = "LIN frame files (*.lin)|*.lin";
            // 
            // OnlineHelp
            // 
            this.OnlineHelp.HelpNamespace = "PlinView.chm";
            // 
            // MainWnd
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(731, 446);
            this.Controls.Add(this.SplitCtrClient);
            this.Controls.Add(this.StandardBar);
            this.Controls.Add(this.StatusBar);
            this.Controls.Add(this.MainMenu);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.MainMenu;
            this.Name = "MainWnd";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PLin-View";
            this.Shown += new System.EventHandler(this.MainWnd_Shown);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainWnd_FormClosing);
            this.StatusBar.ResumeLayout(false);
            this.StatusBar.PerformLayout();
            this.TransmitPopup.ResumeLayout(false);
            this.MainMenu.ResumeLayout(false);
            this.MainMenu.PerformLayout();
            this.StandardBar.ResumeLayout(false);
            this.StandardBar.PerformLayout();
            this.SplitCtrClient.Panel1.ResumeLayout(false);
            this.SplitCtrClient.Panel2.ResumeLayout(false);
            this.SplitCtrClient.ResumeLayout(false);
            this.SplitCtrRcvXmt.Panel1.ResumeLayout(false);
            this.SplitCtrRcvXmt.Panel2.ResumeLayout(false);
            this.SplitCtrRcvXmt.ResumeLayout(false);
            this.ReceivePopup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbReceive)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTransmit)).EndInit();
            this.SplitCtrGFT.Panel1.ResumeLayout(false);
            this.SplitCtrGFT.Panel2.ResumeLayout(false);
            this.SplitCtrGFT.ResumeLayout(false);
            this.PanelGFT.ResumeLayout(false);
            this.PanelGFT.PerformLayout();
            this.PanelProperties.ResumeLayout(false);
            this.PanelProperties.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip StatusBar;
        private System.Windows.Forms.ContextMenuStrip TransmitPopup;
        private System.Windows.Forms.ToolStripMenuItem PM_Transmit_New;
        private System.Windows.Forms.ToolStripMenuItem PM_Transmit_Edit;
        private System.Windows.Forms.ToolStripMenuItem PM_Transmit_Delete;
        private System.Windows.Forms.ToolStripMenuItem PM_Transmit_ClearAll;
        private System.Windows.Forms.ToolStripMenuItem MM_File;
        private System.Windows.Forms.ToolStripMenuItem MM_File_New;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem MM_File_Open;
        private System.Windows.Forms.ToolStripMenuItem MM_File_Save;
        private System.Windows.Forms.ToolStripMenuItem MM_File_SaveAs;
        private System.Windows.Forms.ToolStripMenuItem MM_File_Exit;
        private System.Windows.Forms.ToolStripMenuItem MM_LIN;
        private System.Windows.Forms.ToolStripMenuItem MM_LIN_Connect;
        private System.Windows.Forms.ToolStripMenuItem MM_LIN_Reset;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem MM_LIN_GoToSleep;
        private System.Windows.Forms.ToolStripMenuItem MM_LIN_WakeUp;
        private System.Windows.Forms.ToolStripMenuItem MM_Transmit;
        private System.Windows.Forms.ToolStripMenuItem MM_Transmit_New;
        private System.Windows.Forms.ToolStripMenuItem MM_Transmit_Edit;
        private System.Windows.Forms.ToolStripMenuItem MM_Transmit_Delete;
        private System.Windows.Forms.ToolStripMenuItem MM_Transmit_ClearAll;
        private System.Windows.Forms.ToolStripMenuItem MM_Tools;
        private System.Windows.Forms.ToolStripMenuItem MM_Tools_ResetGFT;
        private System.Windows.Forms.ToolStripMenuItem MM_Help;
        private System.Windows.Forms.ToolStripMenuItem MM_Help_About;
        private System.Windows.Forms.MenuStrip MainMenu;
        private System.Windows.Forms.ToolStrip StandardBar;
        private System.Windows.Forms.SplitContainer SplitCtrClient;
        private System.Windows.Forms.SplitContainer SplitCtrRcvXmt;
        private PLinView.peakListView lvReceive;
        private System.Windows.Forms.ColumnHeader ColRcvID;
        private System.Windows.Forms.ColumnHeader ColRcvLen;
        private System.Windows.Forms.ColumnHeader ColRcvData;
        private System.Windows.Forms.ColumnHeader ColRcvPeriod;
        private System.Windows.Forms.ColumnHeader ColRcvCount;
        private System.Windows.Forms.PictureBox pbReceive;
        private PLinView.peakListView lvTransmit;
        private System.Windows.Forms.ColumnHeader ColXmtID;
        private System.Windows.Forms.ColumnHeader ColXmtData;
        private System.Windows.Forms.ColumnHeader ColXmtCount;
        private System.Windows.Forms.PictureBox pbTransmit;
        private System.Windows.Forms.SplitContainer SplitCtrGFT;
        private System.Windows.Forms.Panel PanelGFT;
        private System.Windows.Forms.Label lbGFT;
        private System.Windows.Forms.PropertyGrid pgGFTDef;
        private System.Windows.Forms.ComboBox cbGFT;
        private System.Windows.Forms.Panel PanelProperties;
        private System.Windows.Forms.Label lbProperties;
        private System.Windows.Forms.ToolStripButton TB_File_New;
        private System.Windows.Forms.ToolStripButton TB_File_Open;
        private System.Windows.Forms.ToolStripButton TB_File_Exit;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton TB_LIN_Connect;
        private System.Windows.Forms.ToolStripButton TB_LIN_Reset;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton TB_Transmit_AddNew;
        private System.Windows.Forms.ToolStripButton TB_File_Save;
        private System.Windows.Forms.ToolStripMenuItem MM_Transmit_Send;
        private System.Windows.Forms.Timer MainTimer;
        private System.Windows.Forms.ToolStripStatusLabel SB_LIN_Connect;
        private System.Windows.Forms.ToolStripStatusLabel SB_LIN_Status;
        private System.Windows.Forms.ToolStripButton TB_Help_About;
        private System.Windows.Forms.ToolStripStatusLabel SB_LIN_Mode;
        private System.Windows.Forms.OpenFileDialog OpenDialog1;
        private System.Windows.Forms.SaveFileDialog SaveDialog1;
        private System.Windows.Forms.ToolStripStatusLabel SB_LIN_Channel;
        private System.Windows.Forms.ColumnHeader ColRcvDirect;
        private System.Windows.Forms.ColumnHeader ColXmtDirect;
        private PLinView.peakListView lvGFT;
        private System.Windows.Forms.ColumnHeader ColGFTID;
        private System.Windows.Forms.ColumnHeader ColGFTPID;
        private System.Windows.Forms.ColumnHeader ColGFTDirect;
        private System.Windows.Forms.ColumnHeader ColGFTLen;
        private System.Windows.Forms.ColumnHeader ColGFTChecksum;
        private System.Windows.Forms.ContextMenuStrip ReceivePopup;
        private System.Windows.Forms.ToolStripMenuItem PM_Tools_SelfReceive;
        private System.Windows.Forms.ToolStripStatusLabel SB_LIN_Overruns;
        private System.Windows.Forms.ColumnHeader ColRcvErrors;
        private System.Windows.Forms.ColumnHeader ColXmtLen;
        private System.Windows.Forms.ToolStripMenuItem PM_Receive_Delete;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem4;
        private System.Windows.Forms.ColumnHeader ColXmtCST;
        private System.Windows.Forms.ColumnHeader ColRcvCST;
        private System.Windows.Forms.ColumnHeader ColRcvCS;
        private System.Windows.Forms.ToolStripMenuItem MM_LIN_Disconnect;
        private System.Windows.Forms.HelpProvider OnlineHelp;
        private System.Windows.Forms.ToolStripMenuItem MM_Help_Contents;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
        private System.Windows.Forms.ToolStripButton TB_Help_Contents;

    }
}

