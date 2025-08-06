using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;
using System.Runtime.InteropServices;
using System.Net.Http; // For HttpClient, StringContent, HttpResponseMessage, HttpRequestException
using System.Text;     // For Encoding
using System.Text.Json;
using System.Threading.Tasks;
using System.IO;

namespace HLNonBlockingExample.NET
{
    /// <summary>
    /// Summary description for Form1.
    /// </summary>
    public class MainForm : System.Windows.Forms.Form
    {
        private System.ComponentModel.IContainer components;

        private MenuStrip MainMenu;
        private ToolStripMenuItem FileMenu;
        private ToolStripMenuItem FileExit;

        private ToolStripMenuItem StateMenu;
        private ToolStripMenuItem StateEnabled;
        private ToolStripMenuItem StateDisabled;
        private ToolStripMenuItem StateAsleep;
        private ToolStripMenuItem StateSuspend;

        private ToolStripMenuItem SettingsMenu;
        private ToolStripMenuItem SettingsLogging;
        private ToolStripMenuItem LoggingOff;
        private ToolStripMenuItem LoggingErrorsOnly;
        private ToolStripMenuItem LoggingLowDetail;
        private ToolStripMenuItem LoggingMediumDetail;
        private ToolStripMenuItem LoggingHighDetail;
        private ToolStripMenuItem LoggingHighestDetail;

        private ToolStripMenuItem SettingsDataToSend;
        private ToolStripMenuItem SettingsSeperator;
        private ToolStripMenuItem SettingsSave;
        private ToolStripMenuItem WriteSettingsTextfile;

        private StatusStrip statusBar;
        private ToolStripStatusLabel StatePanel;
        private ToolStripStatusLabel TimePanel;

        private System.Windows.Forms.Timer timer1;
        private TabPage TimingsTab;
        private ListView TimingsList;
        private ColumnHeader Time;
        private ColumnHeader MessageName;
        private ColumnHeader MessageSize;
        private ColumnHeader Data;
        private TabPage UHFTab;
        private GroupBox EPCGroupBox;
        private Label EPCField;
        private GroupBox groupBox4;
        private Label SerialNumberValue;
        private Label SerialNumberLabel;
        private Label ModelNumberValue;
        private Label ModelNumberLabel;
        private Label MaskDesignerIDValue;
        private Label MaskDesignerIDLabel;
        private Label ManufacturerIDValue;
        private Label ManufacturerIDLabel;
        private TabPage tabPage1;
        private ListView dataFileList;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ListView validatedList;
        private ColumnHeader dataItem;
        private ColumnHeader validated;
        private GroupBox groupBox3;
        private Label lblBACStatus;
        private Label lblChipId;
        private Label lblAirBaudRate;
        private Label label7;
        private Label label6;
        private Label label4;
        private GroupBox groupBox2;
        private Label lblRFDocNumber;
        private Label lblRFDateOfBirth;
        private Label lblRFSex;
        private Label lblRFNationality;
        private Label lblRFForenames;
        private Label lblRFSurname;
        private Label label20;
        private Label label21;
        private Label label22;
        private Label label23;
        private Label label24;
        private Label label13;
        private Label lblRFCodeline;
        private PictureBox rfImage;
        private TabPage ImagesTab;
        private GroupBox groupBox1;
        private RichTextBox richTextBoxCodeline;
        private Label lblDocumentType;
        private Label lblDocumentNumber;
        private Label lblDateOfBirth;
        private Label lblSex;
        private Label lblNationality;
        private Label lblForenames;
        private Label lblSurname;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label3;
        private PictureBox photoImage;
        private Label label5;
        private PictureBox irImage;
        private PictureBox visibleImage;
        private Label label1;
        private PictureBox uvImage;
        private Label label2;
        private TabControl tabControl;
        private TabPage ImagesRearTab;
        private Label label92;
        private PictureBox irImageRear;
        private PictureBox visibleImageRear;
        private Label label93;
        private PictureBox uvImageRear;
        private Label label94;
        private TabPage tabPage2;
        private GroupBox groupBox5;
        private RichTextBox richTextBox1;
        private Label label14;
        private Label label15;
        private Label label16;
        private Label label17;
        private Label label18;
        private Label label19;
        private Label label25;
        private Label label26;
        private Label label27;
        private Label label28;
        private Label label29;
        private Label label30;
        private Label label31;
        private PictureBox pictureBox1;
        private Label label32;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Label label33;
        private PictureBox pictureBox4;
        private Label label34;
        private TabPage tabPage3;
        private ListView listView1;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ListView listView2;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private GroupBox groupBox6;
        private Label label35;
        private Label label36;
        private Label label37;
        private Label label38;
        private Label label39;
        private Label label40;
        private GroupBox groupBox7;
        private Label label41;
        private Label label42;
        private Label label43;
        private Label label44;
        private Label label45;
        private Label label46;
        private Label label47;
        private Label label48;
        private Label label49;
        private Label label50;
        private Label label51;
        private Label label52;
        private Label label53;
        private PictureBox pictureBox5;
        private TabPage tabPage4;
        private GroupBox groupBox8;
        private Label label54;
        private GroupBox groupBox9;
        private Label label55;
        private Label label56;
        private Label label57;
        private Label label58;
        private Label label59;
        private Label label60;
        private Label label61;
        private Label label62;
        private TabPage tabPage5;
        private ListView listView3;
        private ColumnHeader columnHeader7;
        private ColumnHeader columnHeader8;
        private ColumnHeader columnHeader9;
        private ColumnHeader columnHeader10;
        private GroupBox groupBox10;
        private RichTextBox richTextBox2;
        private Label label63;
        private Label label64;
        private Label label65;
        private Label label66;
        private Label label67;
        private Label label68;
        private Label label69;
        private Label label70;
        private Label label71;
        private Label label72;
        private Label label73;
        private Label label74;
        private Label label75;
        private PictureBox pictureBox6;
        private Label label76;
        private PictureBox pictureBox7;
        private PictureBox pictureBox8;
        private Label label77;
        private PictureBox pictureBox9;
        private Label label78;
        private Label lblSACStatus;
        private Label label80;
        private Label lblFaceComparison;
        private Label label86;
        private Label lblMrzComparison;
        private Label label82;
        private Label lblTAStatus;
        private Label label85;
        private Label lblCAStatus;
        private Label label83;
        private Label lblAAStatus;
        private Label label81;

        // Helper control to get around .NET 2.0 threadsafe control problem
        private Control _threadHelperControl;

        MMM.Readers.FullPage.ReaderDocumentDetectionState prDetectState;
        int prDetectStateCounter;


        public MainForm()
        {
            //
            // Required for Windows Form Designer support
            //
            InitializeComponent();

            // Initialize helper control to get around .NET 2.0 threadsafe control problem
            _threadHelperControl = new Control();
            _threadHelperControl.CreateControl();

            //
            // TODO: Add any constructor code after InitializeComponent call
            //

            prDetectStateCounter = 0;
            prDetectState = MMM.Readers.FullPage.ReaderDocumentDetectionState.NoDocument;

        }

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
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
            this.MainMenu = new System.Windows.Forms.MenuStrip();
            this.FileMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.FileExit = new System.Windows.Forms.ToolStripMenuItem();
            this.StateMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.StateEnabled = new System.Windows.Forms.ToolStripMenuItem();
            this.StateDisabled = new System.Windows.Forms.ToolStripMenuItem();
            this.StateAsleep = new System.Windows.Forms.ToolStripMenuItem();
            this.StateSuspend = new System.Windows.Forms.ToolStripMenuItem();
            this.SettingsMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.SettingsLogging = new System.Windows.Forms.ToolStripMenuItem();
            this.LoggingOff = new System.Windows.Forms.ToolStripMenuItem();
            this.LoggingErrorsOnly = new System.Windows.Forms.ToolStripMenuItem();
            this.LoggingLowDetail = new System.Windows.Forms.ToolStripMenuItem();
            this.LoggingMediumDetail = new System.Windows.Forms.ToolStripMenuItem();
            this.LoggingHighDetail = new System.Windows.Forms.ToolStripMenuItem();
            this.LoggingHighestDetail = new System.Windows.Forms.ToolStripMenuItem();
            this.SettingsDataToSend = new System.Windows.Forms.ToolStripMenuItem();
            this.SettingsSeperator = new System.Windows.Forms.ToolStripMenuItem();
            this.SettingsSave = new System.Windows.Forms.ToolStripMenuItem();
            this.WriteSettingsTextfile = new System.Windows.Forms.ToolStripMenuItem();
            this.statusBar = new System.Windows.Forms.StatusStrip();
            this.StatePanel = new System.Windows.Forms.ToolStripStatusLabel();
            this.TimePanel = new System.Windows.Forms.ToolStripStatusLabel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.TimingsTab = new System.Windows.Forms.TabPage();
            this.TimingsList = new System.Windows.Forms.ListView();
            this.Time = new System.Windows.Forms.ColumnHeader();
            this.MessageName = new System.Windows.Forms.ColumnHeader();
            this.MessageSize = new System.Windows.Forms.ColumnHeader();
            this.Data = new System.Windows.Forms.ColumnHeader();
            this.UHFTab = new System.Windows.Forms.TabPage();
            this.EPCGroupBox = new System.Windows.Forms.GroupBox();
            this.EPCField = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.SerialNumberValue = new System.Windows.Forms.Label();
            this.SerialNumberLabel = new System.Windows.Forms.Label();
            this.ModelNumberValue = new System.Windows.Forms.Label();
            this.ModelNumberLabel = new System.Windows.Forms.Label();
            this.MaskDesignerIDValue = new System.Windows.Forms.Label();
            this.MaskDesignerIDLabel = new System.Windows.Forms.Label();
            this.ManufacturerIDValue = new System.Windows.Forms.Label();
            this.ManufacturerIDLabel = new System.Windows.Forms.Label();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dataFileList = new System.Windows.Forms.ListView();
            this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
            this.validatedList = new System.Windows.Forms.ListView();
            this.dataItem = new System.Windows.Forms.ColumnHeader();
            this.validated = new System.Windows.Forms.ColumnHeader();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblFaceComparison = new System.Windows.Forms.Label();
            this.label86 = new System.Windows.Forms.Label();
            this.lblMrzComparison = new System.Windows.Forms.Label();
            this.label82 = new System.Windows.Forms.Label();
            this.lblTAStatus = new System.Windows.Forms.Label();
            this.label85 = new System.Windows.Forms.Label();
            this.lblCAStatus = new System.Windows.Forms.Label();
            this.label83 = new System.Windows.Forms.Label();
            this.lblAAStatus = new System.Windows.Forms.Label();
            this.label81 = new System.Windows.Forms.Label();
            this.lblSACStatus = new System.Windows.Forms.Label();
            this.label80 = new System.Windows.Forms.Label();
            this.lblBACStatus = new System.Windows.Forms.Label();
            this.lblChipId = new System.Windows.Forms.Label();
            this.lblAirBaudRate = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblRFDocNumber = new System.Windows.Forms.Label();
            this.lblRFDateOfBirth = new System.Windows.Forms.Label();
            this.lblRFSex = new System.Windows.Forms.Label();
            this.lblRFNationality = new System.Windows.Forms.Label();
            this.lblRFForenames = new System.Windows.Forms.Label();
            this.lblRFSurname = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.lblRFCodeline = new System.Windows.Forms.Label();
            this.rfImage = new System.Windows.Forms.PictureBox();
            this.ImagesTab = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.richTextBoxCodeline = new System.Windows.Forms.RichTextBox();
            this.lblDocumentType = new System.Windows.Forms.Label();
            this.lblDocumentNumber = new System.Windows.Forms.Label();
            this.lblDateOfBirth = new System.Windows.Forms.Label();
            this.lblSex = new System.Windows.Forms.Label();
            this.lblNationality = new System.Windows.Forms.Label();
            this.lblForenames = new System.Windows.Forms.Label();
            this.lblSurname = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.photoImage = new System.Windows.Forms.PictureBox();
            this.label5 = new System.Windows.Forms.Label();
            this.irImage = new System.Windows.Forms.PictureBox();
            this.visibleImage = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.uvImage = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.ImagesRearTab = new System.Windows.Forms.TabPage();
            this.label92 = new System.Windows.Forms.Label();
            this.irImageRear = new System.Windows.Forms.PictureBox();
            this.visibleImageRear = new System.Windows.Forms.PictureBox();
            this.label93 = new System.Windows.Forms.Label();
            this.uvImageRear = new System.Windows.Forms.PictureBox();
            this.label94 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label32 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.label33 = new System.Windows.Forms.Label();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.label34 = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader3 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader4 = new System.Windows.Forms.ColumnHeader();
            this.listView2 = new System.Windows.Forms.ListView();
            this.columnHeader5 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader6 = new System.Windows.Forms.ColumnHeader();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.label35 = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.label39 = new System.Windows.Forms.Label();
            this.label40 = new System.Windows.Forms.Label();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.label41 = new System.Windows.Forms.Label();
            this.label42 = new System.Windows.Forms.Label();
            this.label43 = new System.Windows.Forms.Label();
            this.label44 = new System.Windows.Forms.Label();
            this.label45 = new System.Windows.Forms.Label();
            this.label46 = new System.Windows.Forms.Label();
            this.label47 = new System.Windows.Forms.Label();
            this.label48 = new System.Windows.Forms.Label();
            this.label49 = new System.Windows.Forms.Label();
            this.label50 = new System.Windows.Forms.Label();
            this.label51 = new System.Windows.Forms.Label();
            this.label52 = new System.Windows.Forms.Label();
            this.label53 = new System.Windows.Forms.Label();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.groupBox8 = new System.Windows.Forms.GroupBox();
            this.label54 = new System.Windows.Forms.Label();
            this.groupBox9 = new System.Windows.Forms.GroupBox();
            this.label55 = new System.Windows.Forms.Label();
            this.label56 = new System.Windows.Forms.Label();
            this.label57 = new System.Windows.Forms.Label();
            this.label58 = new System.Windows.Forms.Label();
            this.label59 = new System.Windows.Forms.Label();
            this.label60 = new System.Windows.Forms.Label();
            this.label61 = new System.Windows.Forms.Label();
            this.label62 = new System.Windows.Forms.Label();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.listView3 = new System.Windows.Forms.ListView();
            this.columnHeader7 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader8 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader9 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader10 = new System.Windows.Forms.ColumnHeader();
            this.groupBox10 = new System.Windows.Forms.GroupBox();
            this.richTextBox2 = new System.Windows.Forms.RichTextBox();
            this.label63 = new System.Windows.Forms.Label();
            this.label64 = new System.Windows.Forms.Label();
            this.label65 = new System.Windows.Forms.Label();
            this.label66 = new System.Windows.Forms.Label();
            this.label67 = new System.Windows.Forms.Label();
            this.label68 = new System.Windows.Forms.Label();
            this.label69 = new System.Windows.Forms.Label();
            this.label70 = new System.Windows.Forms.Label();
            this.label71 = new System.Windows.Forms.Label();
            this.label72 = new System.Windows.Forms.Label();
            this.label73 = new System.Windows.Forms.Label();
            this.label74 = new System.Windows.Forms.Label();
            this.label75 = new System.Windows.Forms.Label();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.label76 = new System.Windows.Forms.Label();
            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.pictureBox8 = new System.Windows.Forms.PictureBox();
            this.label77 = new System.Windows.Forms.Label();
            this.pictureBox9 = new System.Windows.Forms.PictureBox();
            this.label78 = new System.Windows.Forms.Label();
            this.MainMenu.SuspendLayout();
            this.statusBar.SuspendLayout();
            this.TimingsTab.SuspendLayout();
            this.UHFTab.SuspendLayout();
            this.EPCGroupBox.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rfImage)).BeginInit();
            this.ImagesTab.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.photoImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.irImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.visibleImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uvImage)).BeginInit();
            this.tabControl.SuspendLayout();
            this.ImagesRearTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.irImageRear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.visibleImageRear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uvImageRear)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.tabPage3.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.tabPage4.SuspendLayout();
            this.groupBox8.SuspendLayout();
            this.groupBox9.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.groupBox10.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).BeginInit();
            this.SuspendLayout();
            // 
            // MainMenu
            // 
            this.MainMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.MainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FileMenu,
            this.StateMenu,
            this.SettingsMenu});
            this.MainMenu.Location = new System.Drawing.Point(0, 0);
            this.MainMenu.Name = "MainMenu";
            this.MainMenu.Size = new System.Drawing.Size(1105, 28);
            this.MainMenu.TabIndex = 1;
            this.MainMenu.Text = "MainMenu";
            // 
            // FileMenu
            // 
            this.FileMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FileExit});
            this.FileMenu.Name = "FileMenu";
            this.FileMenu.Size = new System.Drawing.Size(46, 24);
            this.FileMenu.Text = "File";
            // 
            // FileExit
            // 
            this.FileExit.Name = "FileExit";
            this.FileExit.Size = new System.Drawing.Size(116, 26);
            this.FileExit.Text = "E&xit";
            this.FileExit.Click += new System.EventHandler(this.fileExit_Click);
            // 
            // StateMenu
            // 
            this.StateMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.StateEnabled,
            this.StateDisabled,
            this.StateAsleep,
            this.StateSuspend});
            this.StateMenu.Name = "StateMenu";
            this.StateMenu.Size = new System.Drawing.Size(57, 24);
            this.StateMenu.Text = "State";
            // 
            // StateEnabled
            // 
            this.StateEnabled.Name = "StateEnabled";
            this.StateEnabled.Size = new System.Drawing.Size(151, 26);
            this.StateEnabled.Text = "&Enabled";
            this.StateEnabled.Click += new System.EventHandler(this.menuItem6_Click);
            // 
            // StateDisabled
            // 
            this.StateDisabled.Name = "StateDisabled";
            this.StateDisabled.Size = new System.Drawing.Size(151, 26);
            this.StateDisabled.Text = "&Disabled";
            this.StateDisabled.Click += new System.EventHandler(this.menuItem7_Click);
            // 
            // StateAsleep
            // 
            this.StateAsleep.Name = "StateAsleep";
            this.StateAsleep.Size = new System.Drawing.Size(151, 26);
            this.StateAsleep.Text = "&Asleep";
            this.StateAsleep.Click += new System.EventHandler(this.menuItem8_Click);
            // 
            // StateSuspend
            // 
            this.StateSuspend.Name = "StateSuspend";
            this.StateSuspend.Size = new System.Drawing.Size(151, 26);
            this.StateSuspend.Text = "Suspend";
            this.StateSuspend.Click += new System.EventHandler(this.menuItem9_Click);
            // 
            // SettingsMenu
            // 
            this.SettingsMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SettingsLogging,
            this.SettingsDataToSend,
            this.SettingsSeperator,
            //this.SettingsSave,
            this.WriteSettingsTextfile});
            this.SettingsMenu.Name = "SettingsMenu";
            this.SettingsMenu.Size = new System.Drawing.Size(76, 24);
            this.SettingsMenu.Text = "Settings";
            // 
            // SettingsLogging
            // 
            this.SettingsLogging.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.LoggingOff,
            this.LoggingErrorsOnly,
            this.LoggingLowDetail,
            this.LoggingMediumDetail,
            this.LoggingHighDetail,
            this.LoggingHighestDetail});
            this.SettingsLogging.Name = "SettingsLogging";
            this.SettingsLogging.Size = new System.Drawing.Size(238, 26);
            this.SettingsLogging.Text = "Logging";
            // 
            // LoggingOff
            // 
            this.LoggingOff.Name = "LoggingOff";
            this.LoggingOff.Size = new System.Drawing.Size(191, 26);
            this.LoggingOff.Text = "Off";
            this.LoggingOff.Click += new System.EventHandler(this.LoggingOff_Click);
            // 
            // LoggingErrorsOnly
            // 
            this.LoggingErrorsOnly.Name = "LoggingErrorsOnly";
            this.LoggingErrorsOnly.Size = new System.Drawing.Size(191, 26);
            this.LoggingErrorsOnly.Text = "Errors Only";
            this.LoggingErrorsOnly.Click += new System.EventHandler(this.LoggingErrorsOnly_Click);
            // 
            // LoggingLowDetail
            // 
            this.LoggingLowDetail.Name = "LoggingLowDetail";
            this.LoggingLowDetail.Size = new System.Drawing.Size(191, 26);
            this.LoggingLowDetail.Text = "Low Detail";
            this.LoggingLowDetail.Click += new System.EventHandler(this.LoggingLowDetail_Click);
            // 
            // LoggingMediumDetail
            // 
            this.LoggingMediumDetail.Name = "LoggingMediumDetail";
            this.LoggingMediumDetail.Size = new System.Drawing.Size(191, 26);
            this.LoggingMediumDetail.Text = "Medium Detail";
            this.LoggingMediumDetail.Click += new System.EventHandler(this.LoggingMediumDetail_Click);
            // 
            // LoggingHighDetail
            // 
            this.LoggingHighDetail.Name = "LoggingHighDetail";
            this.LoggingHighDetail.Size = new System.Drawing.Size(191, 26);
            this.LoggingHighDetail.Text = "High Detail";
            this.LoggingHighDetail.Click += new System.EventHandler(this.LoggingHighDetail_Click);
            // 
            // LoggingHighestDetail
            // 
            this.LoggingHighestDetail.Name = "LoggingHighestDetail";
            this.LoggingHighestDetail.Size = new System.Drawing.Size(191, 26);
            this.LoggingHighestDetail.Text = "Highest Detail";
            this.LoggingHighestDetail.Click += new System.EventHandler(this.LoggingHighestDetail_Click);
            // 
            // SettingsDataToSend
            // 
            this.SettingsDataToSend.Name = "SettingsDataToSend";
            this.SettingsDataToSend.Size = new System.Drawing.Size(238, 26);
            this.SettingsDataToSend.Text = "&Data To Send";
            this.SettingsDataToSend.Click += new System.EventHandler(this.SettingsDataToSend_Click);
            // 
            // SettingsSeperator
            // 
            this.SettingsSeperator.Name = "SettingsSeperator";
            this.SettingsSeperator.Size = new System.Drawing.Size(238, 26);
            this.SettingsSeperator.Text = "-";
            // 
            // SettingsSave
            // 
            this.SettingsSave.Name = "SettingsSave";
            this.SettingsSave.Size = new System.Drawing.Size(238, 26);
            this.SettingsSave.Text = "Save Settings";
            this.SettingsSave.Click += new System.EventHandler(this.SettingsSave_Click);
            // 
            // WriteSettingsTextfile
            // 
            this.WriteSettingsTextfile.Name = "WriteSettingsTextfile";
            this.WriteSettingsTextfile.Size = new System.Drawing.Size(238, 26);
            this.WriteSettingsTextfile.Text = "Write Settings Textfile";
            this.WriteSettingsTextfile.Click += new System.EventHandler(this.WriteSettingsTextfile_Click);
            // 
            // statusBar
            // 
            this.statusBar.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.StatePanel,
            this.TimePanel});
            this.statusBar.Location = new System.Drawing.Point(0, 649);
            this.statusBar.Name = "statusBar";
            this.statusBar.Size = new System.Drawing.Size(1105, 26);
            this.statusBar.TabIndex = 0;
            this.statusBar.Text = "statusBar";
            // 
            // StatePanel
            // 
            this.StatePanel.Name = "StatePanel";
            this.StatePanel.Padding = new System.Windows.Forms.Padding(200, 0, 0, 0);
            this.StatePanel.Size = new System.Drawing.Size(243, 20);
            this.StatePanel.Text = "State";
            this.StatePanel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TimePanel
            // 
            this.TimePanel.Name = "TimePanel";
            this.TimePanel.Size = new System.Drawing.Size(42, 20);
            this.TimePanel.Text = "Time";
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.InitialiseTimer);
            // 
            // TimingsTab
            // 
            this.TimingsTab.Controls.Add(this.TimingsList);
            this.TimingsTab.Location = new System.Drawing.Point(4, 29);
            this.TimingsTab.Name = "TimingsTab";
            this.TimingsTab.Padding = new System.Windows.Forms.Padding(20);
            this.TimingsTab.Size = new System.Drawing.Size(1134, 740);
            this.TimingsTab.TabIndex = 2;
            this.TimingsTab.Text = "Timings";
            this.TimingsTab.UseVisualStyleBackColor = true;
            // 
            // TimingsList
            // 
            this.TimingsList.AllowColumnReorder = true;
            this.TimingsList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Time,
            this.MessageName,
            this.MessageSize,
            this.Data});
            this.TimingsList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TimingsList.FullRowSelect = true;
            this.TimingsList.HideSelection = false;
            this.TimingsList.Location = new System.Drawing.Point(20, 20);
            this.TimingsList.Name = "TimingsList";
            this.TimingsList.Size = new System.Drawing.Size(1094, 700);
            this.TimingsList.TabIndex = 1;
            this.TimingsList.UseCompatibleStateImageBehavior = false;
            this.TimingsList.View = System.Windows.Forms.View.Details;
            // 
            // Time
            // 
            this.Time.Name = "Time";
            this.Time.Text = "Time";
            this.Time.Width = 78;
            // 
            // MessageName
            // 
            this.MessageName.Name = "MessageName";
            this.MessageName.Text = "Message Name";
            this.MessageName.Width = 156;
            // 
            // MessageSize
            // 
            this.MessageSize.Name = "MessageSize";
            this.MessageSize.Text = "Size";
            // 
            // Data
            // 
            this.Data.Name = "Data";
            this.Data.Text = "Data";
            this.Data.Width = 353;
            // 
            // UHFTab
            // 
            this.UHFTab.Controls.Add(this.EPCGroupBox);
            this.UHFTab.Controls.Add(this.groupBox4);
            this.UHFTab.Location = new System.Drawing.Point(4, 22);
            this.UHFTab.Name = "UHFTab";
            this.UHFTab.Size = new System.Drawing.Size(806, 407);
            this.UHFTab.TabIndex = 3;
            this.UHFTab.Text = "UHF";
            this.UHFTab.UseVisualStyleBackColor = true;
            // 
            // EPCGroupBox
            // 
            this.EPCGroupBox.Controls.Add(this.EPCField);
            this.EPCGroupBox.Location = new System.Drawing.Point(15, 104);
            this.EPCGroupBox.Name = "EPCGroupBox";
            this.EPCGroupBox.Size = new System.Drawing.Size(773, 51);
            this.EPCGroupBox.TabIndex = 1;
            this.EPCGroupBox.TabStop = false;
            this.EPCGroupBox.Text = "EPC";
            // 
            // EPCField
            // 
            this.EPCField.AutoSize = true;
            this.EPCField.Location = new System.Drawing.Point(17, 25);
            this.EPCField.Name = "EPCField";
            this.EPCField.Size = new System.Drawing.Size(0, 20);
            this.EPCField.TabIndex = 0;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.SerialNumberValue);
            this.groupBox4.Controls.Add(this.SerialNumberLabel);
            this.groupBox4.Controls.Add(this.ModelNumberValue);
            this.groupBox4.Controls.Add(this.ModelNumberLabel);
            this.groupBox4.Controls.Add(this.MaskDesignerIDValue);
            this.groupBox4.Controls.Add(this.MaskDesignerIDLabel);
            this.groupBox4.Controls.Add(this.ManufacturerIDValue);
            this.groupBox4.Controls.Add(this.ManufacturerIDLabel);
            this.groupBox4.Location = new System.Drawing.Point(15, 14);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(773, 75);
            this.groupBox4.TabIndex = 0;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Tag ID";
            // 
            // SerialNumberValue
            // 
            this.SerialNumberValue.AutoSize = true;
            this.SerialNumberValue.Location = new System.Drawing.Point(151, 55);
            this.SerialNumberValue.Name = "SerialNumberValue";
            this.SerialNumberValue.Size = new System.Drawing.Size(0, 20);
            this.SerialNumberValue.TabIndex = 8;
            // 
            // SerialNumberLabel
            // 
            this.SerialNumberLabel.AutoSize = true;
            this.SerialNumberLabel.Location = new System.Drawing.Point(17, 55);
            this.SerialNumberLabel.Name = "SerialNumberLabel";
            this.SerialNumberLabel.Size = new System.Drawing.Size(111, 20);
            this.SerialNumberLabel.TabIndex = 7;
            this.SerialNumberLabel.Text = "Serial Number: ";
            // 
            // ModelNumberValue
            // 
            this.ModelNumberValue.AutoSize = true;
            this.ModelNumberValue.Location = new System.Drawing.Point(151, 42);
            this.ModelNumberValue.Name = "ModelNumberValue";
            this.ModelNumberValue.Size = new System.Drawing.Size(0, 20);
            this.ModelNumberValue.TabIndex = 6;
            // 
            // ModelNumberLabel
            // 
            this.ModelNumberLabel.AutoSize = true;
            this.ModelNumberLabel.Location = new System.Drawing.Point(17, 42);
            this.ModelNumberLabel.Name = "ModelNumberLabel";
            this.ModelNumberLabel.Size = new System.Drawing.Size(117, 20);
            this.ModelNumberLabel.TabIndex = 5;
            this.ModelNumberLabel.Text = "Model Number: ";
            // 
            // MaskDesignerIDValue
            // 
            this.MaskDesignerIDValue.AutoSize = true;
            this.MaskDesignerIDValue.Location = new System.Drawing.Point(151, 29);
            this.MaskDesignerIDValue.Name = "MaskDesignerIDValue";
            this.MaskDesignerIDValue.Size = new System.Drawing.Size(0, 20);
            this.MaskDesignerIDValue.TabIndex = 4;
            // 
            // MaskDesignerIDLabel
            // 
            this.MaskDesignerIDLabel.AutoSize = true;
            this.MaskDesignerIDLabel.Location = new System.Drawing.Point(17, 29);
            this.MaskDesignerIDLabel.Name = "MaskDesignerIDLabel";
            this.MaskDesignerIDLabel.Size = new System.Drawing.Size(132, 20);
            this.MaskDesignerIDLabel.TabIndex = 3;
            this.MaskDesignerIDLabel.Text = "Mask Designer ID: ";
            // 
            // ManufacturerIDValue
            // 
            this.ManufacturerIDValue.AutoSize = true;
            this.ManufacturerIDValue.Location = new System.Drawing.Point(151, 16);
            this.ManufacturerIDValue.Name = "ManufacturerIDValue";
            this.ManufacturerIDValue.Size = new System.Drawing.Size(0, 20);
            this.ManufacturerIDValue.TabIndex = 2;
            // 
            // ManufacturerIDLabel
            // 
            this.ManufacturerIDLabel.AutoSize = true;
            this.ManufacturerIDLabel.Location = new System.Drawing.Point(17, 16);
            this.ManufacturerIDLabel.Name = "ManufacturerIDLabel";
            this.ManufacturerIDLabel.Size = new System.Drawing.Size(123, 20);
            this.ManufacturerIDLabel.TabIndex = 1;
            this.ManufacturerIDLabel.Text = "Manufacturer ID: ";
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dataFileList);
            this.tabPage1.Controls.Add(this.validatedList);
            this.tabPage1.Controls.Add(this.groupBox3);
            this.tabPage1.Controls.Add(this.groupBox2);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(1134, 740);
            this.tabPage1.TabIndex = 1;
            this.tabPage1.Text = "RFID";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dataFileList
            // 
            this.dataFileList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.dataFileList.HideSelection = false;
            this.dataFileList.Location = new System.Drawing.Point(560, 369);
            this.dataFileList.Name = "dataFileList";
            this.dataFileList.Size = new System.Drawing.Size(504, 342);
            this.dataFileList.TabIndex = 35;
            this.dataFileList.UseCompatibleStateImageBehavior = false;
            this.dataFileList.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Name = "columnHeader1";
            this.columnHeader1.Text = "Data Item";
            this.columnHeader1.Width = 189;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Name = "columnHeader2";
            this.columnHeader2.Text = "Data Size";
            this.columnHeader2.Width = 159;
            // 
            // validatedList
            // 
            this.validatedList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.dataItem,
            this.validated});
            this.validatedList.HideSelection = false;
            this.validatedList.Location = new System.Drawing.Point(560, 37);
            this.validatedList.Name = "validatedList";
            this.validatedList.Size = new System.Drawing.Size(504, 307);
            this.validatedList.TabIndex = 34;
            this.validatedList.UseCompatibleStateImageBehavior = false;
            this.validatedList.View = System.Windows.Forms.View.Details;
            // 
            // dataItem
            // 
            this.dataItem.Name = "dataItem";
            this.dataItem.Text = "Data Item";
            this.dataItem.Width = 189;
            // 
            // validated
            // 
            this.validated.Name = "validated";
            this.validated.Text = "Validated";
            this.validated.Width = 159;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblFaceComparison);
            this.groupBox3.Controls.Add(this.label86);
            this.groupBox3.Controls.Add(this.lblMrzComparison);
            this.groupBox3.Controls.Add(this.label82);
            this.groupBox3.Controls.Add(this.lblTAStatus);
            this.groupBox3.Controls.Add(this.label85);
            this.groupBox3.Controls.Add(this.lblCAStatus);
            this.groupBox3.Controls.Add(this.label83);
            this.groupBox3.Controls.Add(this.lblAAStatus);
            this.groupBox3.Controls.Add(this.label81);
            this.groupBox3.Controls.Add(this.lblSACStatus);
            this.groupBox3.Controls.Add(this.label80);
            this.groupBox3.Controls.Add(this.lblBACStatus);
            this.groupBox3.Controls.Add(this.lblChipId);
            this.groupBox3.Controls.Add(this.lblAirBaudRate);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Location = new System.Drawing.Point(34, 357);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(492, 354);
            this.groupBox3.TabIndex = 33;
            this.groupBox3.TabStop = false;
            // 
            // lblFaceComparison
            // 
            this.lblFaceComparison.Location = new System.Drawing.Point(224, 265);
            this.lblFaceComparison.Name = "lblFaceComparison";
            this.lblFaceComparison.Size = new System.Drawing.Size(246, 26);
            this.lblFaceComparison.TabIndex = 17;
            // 
            // label86
            // 
            this.label86.Location = new System.Drawing.Point(34, 265);
            this.label86.Name = "label86";
            this.label86.Size = new System.Drawing.Size(170, 26);
            this.label86.TabIndex = 16;
            this.label86.Text = "Face Comparison:";
            // 
            // lblMrzComparison
            // 
            this.lblMrzComparison.Location = new System.Drawing.Point(224, 240);
            this.lblMrzComparison.Name = "lblMrzComparison";
            this.lblMrzComparison.Size = new System.Drawing.Size(246, 25);
            this.lblMrzComparison.TabIndex = 15;
            // 
            // label82
            // 
            this.label82.Location = new System.Drawing.Point(34, 240);
            this.label82.Name = "label82";
            this.label82.Size = new System.Drawing.Size(170, 25);
            this.label82.TabIndex = 14;
            this.label82.Text = "MRZ Comparison:";
            // 
            // lblTAStatus
            // 
            this.lblTAStatus.Location = new System.Drawing.Point(224, 189);
            this.lblTAStatus.Name = "lblTAStatus";
            this.lblTAStatus.Size = new System.Drawing.Size(246, 26);
            this.lblTAStatus.TabIndex = 13;
            // 
            // label85
            // 
            this.label85.Location = new System.Drawing.Point(34, 189);
            this.label85.Name = "label85";
            this.label85.Size = new System.Drawing.Size(140, 26);
            this.label85.TabIndex = 12;
            this.label85.Text = "TA Status:";
            // 
            // lblCAStatus
            // 
            this.lblCAStatus.Location = new System.Drawing.Point(224, 164);
            this.lblCAStatus.Name = "lblCAStatus";
            this.lblCAStatus.Size = new System.Drawing.Size(246, 25);
            this.lblCAStatus.TabIndex = 11;
            // 
            // label83
            // 
            this.label83.Location = new System.Drawing.Point(34, 164);
            this.label83.Name = "label83";
            this.label83.Size = new System.Drawing.Size(140, 25);
            this.label83.TabIndex = 10;
            this.label83.Text = "CA Status:";
            // 
            // lblAAStatus
            // 
            this.lblAAStatus.Location = new System.Drawing.Point(224, 136);
            this.lblAAStatus.Name = "lblAAStatus";
            this.lblAAStatus.Size = new System.Drawing.Size(246, 25);
            this.lblAAStatus.TabIndex = 9;
            // 
            // label81
            // 
            this.label81.Location = new System.Drawing.Point(34, 136);
            this.label81.Name = "label81";
            this.label81.Size = new System.Drawing.Size(140, 25);
            this.label81.TabIndex = 8;
            this.label81.Text = "AA Status:";
            // 
            // lblSACStatus
            // 
            this.lblSACStatus.Location = new System.Drawing.Point(224, 215);
            this.lblSACStatus.Name = "lblSACStatus";
            this.lblSACStatus.Size = new System.Drawing.Size(246, 25);
            this.lblSACStatus.TabIndex = 7;
            // 
            // label80
            // 
            this.label80.Location = new System.Drawing.Point(34, 215);
            this.label80.Name = "label80";
            this.label80.Size = new System.Drawing.Size(140, 25);
            this.label80.TabIndex = 6;
            this.label80.Text = "SAC Status:";
            // 
            // lblBACStatus
            // 
            this.lblBACStatus.Location = new System.Drawing.Point(224, 97);
            this.lblBACStatus.Name = "lblBACStatus";
            this.lblBACStatus.Size = new System.Drawing.Size(246, 26);
            this.lblBACStatus.TabIndex = 5;
            // 
            // lblChipId
            // 
            this.lblChipId.Location = new System.Drawing.Point(224, 61);
            this.lblChipId.Name = "lblChipId";
            this.lblChipId.Size = new System.Drawing.Size(246, 24);
            this.lblChipId.TabIndex = 4;
            // 
            // lblAirBaudRate
            // 
            this.lblAirBaudRate.Location = new System.Drawing.Point(224, 24);
            this.lblAirBaudRate.Name = "lblAirBaudRate";
            this.lblAirBaudRate.Size = new System.Drawing.Size(246, 24);
            this.lblAirBaudRate.TabIndex = 3;
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(34, 97);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(140, 26);
            this.label7.TabIndex = 2;
            this.label7.Text = "BAC Status:";
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(34, 61);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(140, 24);
            this.label6.TabIndex = 1;
            this.label6.Text = "Chip id:";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(34, 24);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(140, 24);
            this.label4.TabIndex = 0;
            this.label4.Text = "Air Baud Rate:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblRFDocNumber);
            this.groupBox2.Controls.Add(this.lblRFDateOfBirth);
            this.groupBox2.Controls.Add(this.lblRFSex);
            this.groupBox2.Controls.Add(this.lblRFNationality);
            this.groupBox2.Controls.Add(this.lblRFForenames);
            this.groupBox2.Controls.Add(this.lblRFSurname);
            this.groupBox2.Controls.Add(this.label20);
            this.groupBox2.Controls.Add(this.label21);
            this.groupBox2.Controls.Add(this.label22);
            this.groupBox2.Controls.Add(this.label23);
            this.groupBox2.Controls.Add(this.label24);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.lblRFCodeline);
            this.groupBox2.Controls.Add(this.rfImage);
            this.groupBox2.Location = new System.Drawing.Point(34, 24);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(492, 320);
            this.groupBox2.TabIndex = 32;
            this.groupBox2.TabStop = false;
            // 
            // lblRFDocNumber
            // 
            this.lblRFDocNumber.Location = new System.Drawing.Point(336, 197);
            this.lblRFDocNumber.Name = "lblRFDocNumber";
            this.lblRFDocNumber.Size = new System.Drawing.Size(146, 24);
            this.lblRFDocNumber.TabIndex = 32;
            // 
            // lblRFDateOfBirth
            // 
            this.lblRFDateOfBirth.Location = new System.Drawing.Point(336, 172);
            this.lblRFDateOfBirth.Name = "lblRFDateOfBirth";
            this.lblRFDateOfBirth.Size = new System.Drawing.Size(146, 25);
            this.lblRFDateOfBirth.TabIndex = 31;
            // 
            // lblRFSex
            // 
            this.lblRFSex.Location = new System.Drawing.Point(336, 148);
            this.lblRFSex.Name = "lblRFSex";
            this.lblRFSex.Size = new System.Drawing.Size(146, 24);
            this.lblRFSex.TabIndex = 30;
            // 
            // lblRFNationality
            // 
            this.lblRFNationality.Location = new System.Drawing.Point(336, 123);
            this.lblRFNationality.Name = "lblRFNationality";
            this.lblRFNationality.Size = new System.Drawing.Size(146, 25);
            this.lblRFNationality.TabIndex = 29;
            // 
            // lblRFForenames
            // 
            this.lblRFForenames.Location = new System.Drawing.Point(336, 99);
            this.lblRFForenames.Name = "lblRFForenames";
            this.lblRFForenames.Size = new System.Drawing.Size(146, 24);
            this.lblRFForenames.TabIndex = 28;
            // 
            // lblRFSurname
            // 
            this.lblRFSurname.Location = new System.Drawing.Point(336, 73);
            this.lblRFSurname.Name = "lblRFSurname";
            this.lblRFSurname.Size = new System.Drawing.Size(146, 26);
            this.lblRFSurname.TabIndex = 27;
            // 
            // label20
            // 
            this.label20.Location = new System.Drawing.Point(190, 197);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(146, 24);
            this.label20.TabIndex = 26;
            this.label20.Text = "Document Number:";
            // 
            // label21
            // 
            this.label21.Location = new System.Drawing.Point(190, 172);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(118, 25);
            this.label21.TabIndex = 25;
            this.label21.Text = "Date of Birth:";
            // 
            // label22
            // 
            this.label22.Location = new System.Drawing.Point(190, 148);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(78, 24);
            this.label22.TabIndex = 24;
            this.label22.Text = "Sex:";
            // 
            // label23
            // 
            this.label23.Location = new System.Drawing.Point(190, 123);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(96, 25);
            this.label23.TabIndex = 23;
            this.label23.Text = "Nationality:";
            // 
            // label24
            // 
            this.label24.Location = new System.Drawing.Point(190, 99);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(96, 24);
            this.label24.TabIndex = 22;
            this.label24.Text = "Forenames:";
            // 
            // label13
            // 
            this.label13.Location = new System.Drawing.Point(190, 73);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(78, 26);
            this.label13.TabIndex = 11;
            this.label13.Text = "Surname:";
            // 
            // lblRFCodeline
            // 
            this.lblRFCodeline.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblRFCodeline.Location = new System.Drawing.Point(22, 247);
            this.lblRFCodeline.Name = "lblRFCodeline";
            this.lblRFCodeline.Size = new System.Drawing.Size(448, 49);
            this.lblRFCodeline.TabIndex = 3;
            // 
            // rfImage
            // 
            this.rfImage.Location = new System.Drawing.Point(22, 73);
            this.rfImage.Name = "rfImage";
            this.rfImage.Size = new System.Drawing.Size(146, 148);
            this.rfImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.rfImage.TabIndex = 9;
            this.rfImage.TabStop = false;
            // 
            // ImagesTab
            // 
            this.ImagesTab.BackColor = System.Drawing.SystemColors.Control;
            this.ImagesTab.Controls.Add(this.groupBox1);
            this.ImagesTab.Controls.Add(this.label5);
            this.ImagesTab.Controls.Add(this.irImage);
            this.ImagesTab.Controls.Add(this.visibleImage);
            this.ImagesTab.Controls.Add(this.label1);
            this.ImagesTab.Controls.Add(this.uvImage);
            this.ImagesTab.Controls.Add(this.label2);
            this.ImagesTab.Location = new System.Drawing.Point(4, 25);
            this.ImagesTab.Name = "ImagesTab";
            this.ImagesTab.Size = new System.Drawing.Size(1134, 744);
            this.ImagesTab.TabIndex = 0;
            this.ImagesTab.Text = "Images";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.richTextBoxCodeline);
            this.groupBox1.Controls.Add(this.lblDocumentType);
            this.groupBox1.Controls.Add(this.lblDocumentNumber);
            this.groupBox1.Controls.Add(this.lblDateOfBirth);
            this.groupBox1.Controls.Add(this.lblSex);
            this.groupBox1.Controls.Add(this.lblNationality);
            this.groupBox1.Controls.Add(this.lblForenames);
            this.groupBox1.Controls.Add(this.lblSurname);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.photoImage);
            this.groupBox1.Location = new System.Drawing.Point(35, 10);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(492, 316);
            this.groupBox1.TabIndex = 31;
            this.groupBox1.TabStop = false;
            // 
            // richTextBoxCodeline
            // 
            this.richTextBoxCodeline.BackColor = System.Drawing.SystemColors.Control;
            this.richTextBoxCodeline.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextBoxCodeline.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.richTextBoxCodeline.Location = new System.Drawing.Point(22, 237);
            this.richTextBoxCodeline.Name = "richTextBoxCodeline";
            this.richTextBoxCodeline.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
            this.richTextBoxCodeline.Size = new System.Drawing.Size(448, 70);
            this.richTextBoxCodeline.TabIndex = 33;
            this.richTextBoxCodeline.Text = "";
            // 
            // lblDocumentType
            // 
            this.lblDocumentType.Location = new System.Drawing.Point(34, 37);
            this.lblDocumentType.Name = "lblDocumentType";
            this.lblDocumentType.Size = new System.Drawing.Size(134, 24);
            this.lblDocumentType.TabIndex = 22;
            // 
            // lblDocumentNumber
            // 
            this.lblDocumentNumber.Location = new System.Drawing.Point(336, 197);
            this.lblDocumentNumber.Name = "lblDocumentNumber";
            this.lblDocumentNumber.Size = new System.Drawing.Size(146, 24);
            this.lblDocumentNumber.TabIndex = 21;
            // 
            // lblDateOfBirth
            // 
            this.lblDateOfBirth.Location = new System.Drawing.Point(336, 172);
            this.lblDateOfBirth.Name = "lblDateOfBirth";
            this.lblDateOfBirth.Size = new System.Drawing.Size(146, 25);
            this.lblDateOfBirth.TabIndex = 20;
            // 
            // lblSex
            // 
            this.lblSex.Location = new System.Drawing.Point(336, 148);
            this.lblSex.Name = "lblSex";
            this.lblSex.Size = new System.Drawing.Size(146, 24);
            this.lblSex.TabIndex = 19;
            // 
            // lblNationality
            // 
            this.lblNationality.Location = new System.Drawing.Point(336, 123);
            this.lblNationality.Name = "lblNationality";
            this.lblNationality.Size = new System.Drawing.Size(146, 25);
            this.lblNationality.TabIndex = 18;
            // 
            // lblForenames
            // 
            this.lblForenames.Location = new System.Drawing.Point(336, 99);
            this.lblForenames.Name = "lblForenames";
            this.lblForenames.Size = new System.Drawing.Size(146, 24);
            this.lblForenames.TabIndex = 17;
            // 
            // lblSurname
            // 
            this.lblSurname.Location = new System.Drawing.Point(336, 73);
            this.lblSurname.Name = "lblSurname";
            this.lblSurname.Size = new System.Drawing.Size(146, 26);
            this.lblSurname.TabIndex = 16;
            // 
            // label12
            // 
            this.label12.Location = new System.Drawing.Point(190, 197);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(146, 24);
            this.label12.TabIndex = 15;
            this.label12.Text = "Document Number:";
            // 
            // label11
            // 
            this.label11.Location = new System.Drawing.Point(190, 172);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(118, 25);
            this.label11.TabIndex = 14;
            this.label11.Text = "Date of Birth:";
            // 
            // label10
            // 
            this.label10.Location = new System.Drawing.Point(190, 148);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(78, 24);
            this.label10.TabIndex = 13;
            this.label10.Text = "Sex:";
            // 
            // label9
            // 
            this.label9.Location = new System.Drawing.Point(190, 123);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(96, 25);
            this.label9.TabIndex = 12;
            this.label9.Text = "Nationality:";
            // 
            // label8
            // 
            this.label8.Location = new System.Drawing.Point(190, 99);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(96, 24);
            this.label8.TabIndex = 11;
            this.label8.Text = "Forenames:";
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(190, 73);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 26);
            this.label3.TabIndex = 10;
            this.label3.Text = "Surname:";
            // 
            // photoImage
            // 
            this.photoImage.Location = new System.Drawing.Point(34, 73);
            this.photoImage.Name = "photoImage";
            this.photoImage.Size = new System.Drawing.Size(134, 148);
            this.photoImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.photoImage.TabIndex = 9;
            this.photoImage.TabStop = false;
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(5, 369);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(25, 24);
            this.label5.TabIndex = 29;
            this.label5.Text = "IR:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // irImage
            // 
            this.irImage.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.irImage.Location = new System.Drawing.Point(35, 341);
            this.irImage.Name = "irImage";
            this.irImage.Size = new System.Drawing.Size(492, 240);
            this.irImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.irImage.TabIndex = 24;
            this.irImage.TabStop = false;
            // 
            // visibleImage
            // 
            this.visibleImage.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.visibleImage.Location = new System.Drawing.Point(586, 17);
            this.visibleImage.Name = "visibleImage";
            this.visibleImage.Size = new System.Drawing.Size(492, 274);
            this.visibleImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.visibleImage.TabIndex = 20;
            this.visibleImage.TabStop = false;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(539, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(39, 24);
            this.label1.TabIndex = 25;
            this.label1.Text = "Vis:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // uvImage
            // 
            this.uvImage.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.uvImage.Location = new System.Drawing.Point(586, 311);
            this.uvImage.Name = "uvImage";
            this.uvImage.Size = new System.Drawing.Size(492, 273);
            this.uvImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.uvImage.TabIndex = 21;
            this.uvImage.TabStop = false;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(536, 332);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 25);
            this.label2.TabIndex = 26;
            this.label2.Text = "UV:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.ImagesTab);
            this.tabControl.Controls.Add(this.tabPage1);
            this.tabControl.Controls.Add(this.TimingsTab);
            this.tabControl.Controls.Add(this.ImagesRearTab);
            this.tabControl.Location = new System.Drawing.Point(7, 30);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1142, 773);
            this.tabControl.TabIndex = 32;
            // 
            // ImagesRearTab
            // 
            this.ImagesRearTab.BackColor = System.Drawing.SystemColors.Control;
            this.ImagesRearTab.Controls.Add(this.label92);
            this.ImagesRearTab.Controls.Add(this.irImageRear);
            this.ImagesRearTab.Controls.Add(this.visibleImageRear);
            this.ImagesRearTab.Controls.Add(this.label93);
            this.ImagesRearTab.Controls.Add(this.uvImageRear);
            this.ImagesRearTab.Controls.Add(this.label94);
            this.ImagesRearTab.Location = new System.Drawing.Point(4, 29);
            this.ImagesRearTab.Name = "ImagesRearTab";
            this.ImagesRearTab.Size = new System.Drawing.Size(1134, 740);
            this.ImagesRearTab.TabIndex = 4;
            this.ImagesRearTab.Text = "Images Rear";
            // 
            // label92
            // 
            this.label92.Location = new System.Drawing.Point(19, 41);
            this.label92.Name = "label92";
            this.label92.Size = new System.Drawing.Size(32, 26);
            this.label92.TabIndex = 29;
            this.label92.Text = "IR:";
            this.label92.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // irImageRear
            // 
            this.irImageRear.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.irImageRear.Location = new System.Drawing.Point(61, 41);
            this.irImageRear.Name = "irImageRear";
            this.irImageRear.Size = new System.Drawing.Size(492, 275);
            this.irImageRear.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.irImageRear.TabIndex = 24;
            this.irImageRear.TabStop = false;
            // 
            // visibleImageRear
            // 
            this.visibleImageRear.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.visibleImageRear.Location = new System.Drawing.Point(616, 37);
            this.visibleImageRear.Name = "visibleImageRear";
            this.visibleImageRear.Size = new System.Drawing.Size(492, 274);
            this.visibleImageRear.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.visibleImageRear.TabIndex = 20;
            this.visibleImageRear.TabStop = false;
            // 
            // label93
            // 
            this.label93.Location = new System.Drawing.Point(569, 37);
            this.label93.Name = "label93";
            this.label93.Size = new System.Drawing.Size(39, 24);
            this.label93.TabIndex = 25;
            this.label93.Text = "Vis:";
            this.label93.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // uvImageRear
            // 
            this.uvImageRear.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.uvImageRear.Location = new System.Drawing.Point(616, 329);
            this.uvImageRear.Name = "uvImageRear";
            this.uvImageRear.Size = new System.Drawing.Size(492, 274);
            this.uvImageRear.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.uvImageRear.TabIndex = 21;
            this.uvImageRear.TabStop = false;
            // 
            // label94
            // 
            this.label94.Location = new System.Drawing.Point(566, 332);
            this.label94.Name = "label94";
            this.label94.Size = new System.Drawing.Size(42, 25);
            this.label94.TabIndex = 26;
            this.label94.Text = "UV:";
            this.label94.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.SystemColors.Control;
            this.tabPage2.Controls.Add(this.groupBox5);
            this.tabPage2.Controls.Add(this.label32);
            this.tabPage2.Controls.Add(this.pictureBox2);
            this.tabPage2.Controls.Add(this.pictureBox3);
            this.tabPage2.Controls.Add(this.label33);
            this.tabPage2.Controls.Add(this.pictureBox4);
            this.tabPage2.Controls.Add(this.label34);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(806, 407);
            this.tabPage2.TabIndex = 0;
            this.tabPage2.Text = "Images";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.richTextBox1);
            this.groupBox5.Controls.Add(this.label14);
            this.groupBox5.Controls.Add(this.label15);
            this.groupBox5.Controls.Add(this.label16);
            this.groupBox5.Controls.Add(this.label17);
            this.groupBox5.Controls.Add(this.label18);
            this.groupBox5.Controls.Add(this.label19);
            this.groupBox5.Controls.Add(this.label25);
            this.groupBox5.Controls.Add(this.label26);
            this.groupBox5.Controls.Add(this.label27);
            this.groupBox5.Controls.Add(this.label28);
            this.groupBox5.Controls.Add(this.label29);
            this.groupBox5.Controls.Add(this.label30);
            this.groupBox5.Controls.Add(this.label31);
            this.groupBox5.Controls.Add(this.pictureBox1);
            this.groupBox5.Location = new System.Drawing.Point(33, 24);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(352, 208);
            this.groupBox5.TabIndex = 31;
            this.groupBox5.TabStop = false;
            // 
            // richTextBox1
            // 
            this.richTextBox1.BackColor = System.Drawing.SystemColors.Control;
            this.richTextBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextBox1.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.richTextBox1.Location = new System.Drawing.Point(16, 154);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
            this.richTextBox1.Size = new System.Drawing.Size(320, 40);
            this.richTextBox1.TabIndex = 33;
            this.richTextBox1.Text = "";
            // 
            // label14
            // 
            this.label14.Location = new System.Drawing.Point(24, 24);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(96, 16);
            this.label14.TabIndex = 22;
            // 
            // label15
            // 
            this.label15.Location = new System.Drawing.Point(240, 128);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(104, 16);
            this.label15.TabIndex = 21;
            // 
            // label16
            // 
            this.label16.Location = new System.Drawing.Point(240, 112);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(104, 16);
            this.label16.TabIndex = 20;
            // 
            // label17
            // 
            this.label17.Location = new System.Drawing.Point(240, 96);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(104, 16);
            this.label17.TabIndex = 19;
            // 
            // label18
            // 
            this.label18.Location = new System.Drawing.Point(240, 80);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(104, 16);
            this.label18.TabIndex = 18;
            // 
            // label19
            // 
            this.label19.Location = new System.Drawing.Point(240, 64);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(104, 16);
            this.label19.TabIndex = 17;
            // 
            // label25
            // 
            this.label25.Location = new System.Drawing.Point(240, 48);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(104, 16);
            this.label25.TabIndex = 16;
            // 
            // label26
            // 
            this.label26.Location = new System.Drawing.Point(136, 128);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(104, 16);
            this.label26.TabIndex = 15;
            this.label26.Text = "Document Number:";
            // 
            // label27
            // 
            this.label27.Location = new System.Drawing.Point(136, 112);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(84, 16);
            this.label27.TabIndex = 14;
            this.label27.Text = "Date of Birth:";
            // 
            // label28
            // 
            this.label28.Location = new System.Drawing.Point(136, 96);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(56, 16);
            this.label28.TabIndex = 13;
            this.label28.Text = "Sex:";
            // 
            // label29
            // 
            this.label29.Location = new System.Drawing.Point(136, 80);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(68, 16);
            this.label29.TabIndex = 12;
            this.label29.Text = "Nationality:";
            // 
            // label30
            // 
            this.label30.Location = new System.Drawing.Point(136, 64);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(68, 16);
            this.label30.TabIndex = 11;
            this.label30.Text = "Forenames:";
            // 
            // label31
            // 
            this.label31.Location = new System.Drawing.Point(136, 48);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(56, 16);
            this.label31.TabIndex = 10;
            this.label31.Text = "Surname:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(24, 48);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(96, 96);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // label32
            // 
            this.label32.Location = new System.Drawing.Point(3, 240);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(24, 16);
            this.label32.TabIndex = 29;
            this.label32.Text = "IR:";
            this.label32.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBox2.Location = new System.Drawing.Point(33, 240);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(352, 152);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 24;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBox3.Location = new System.Drawing.Point(440, 24);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(352, 178);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 20;
            this.pictureBox3.TabStop = false;
            // 
            // label33
            // 
            this.label33.Location = new System.Drawing.Point(407, 24);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(27, 16);
            this.label33.TabIndex = 25;
            this.label33.Text = "Vis:";
            this.label33.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pictureBox4
            // 
            this.pictureBox4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBox4.Location = new System.Drawing.Point(440, 214);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(352, 178);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 21;
            this.pictureBox4.TabStop = false;
            // 
            // label34
            // 
            this.label34.Location = new System.Drawing.Point(404, 216);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(30, 16);
            this.label34.TabIndex = 26;
            this.label34.Text = "UV:";
            this.label34.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.listView1);
            this.tabPage3.Controls.Add(this.listView2);
            this.tabPage3.Controls.Add(this.groupBox6);
            this.tabPage3.Controls.Add(this.groupBox7);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(806, 407);
            this.tabPage3.TabIndex = 1;
            this.tabPage3.Text = "RFID";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader3,
            this.columnHeader4});
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(400, 240);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(360, 152);
            this.listView1.TabIndex = 35;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Name = "columnHeader3";
            this.columnHeader3.Text = "Data Item";
            this.columnHeader3.Width = 189;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Name = "columnHeader4";
            this.columnHeader4.Text = "Data Size";
            this.columnHeader4.Width = 159;
            // 
            // listView2
            // 
            this.listView2.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader5,
            this.columnHeader6});
            this.listView2.HideSelection = false;
            this.listView2.Location = new System.Drawing.Point(400, 24);
            this.listView2.Name = "listView2";
            this.listView2.Size = new System.Drawing.Size(360, 200);
            this.listView2.TabIndex = 34;
            this.listView2.UseCompatibleStateImageBehavior = false;
            this.listView2.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Name = "columnHeader5";
            this.columnHeader5.Text = "Data Item";
            this.columnHeader5.Width = 189;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Name = "columnHeader6";
            this.columnHeader6.Text = "Validated";
            this.columnHeader6.Width = 159;
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.label35);
            this.groupBox6.Controls.Add(this.label36);
            this.groupBox6.Controls.Add(this.label37);
            this.groupBox6.Controls.Add(this.label38);
            this.groupBox6.Controls.Add(this.label39);
            this.groupBox6.Controls.Add(this.label40);
            this.groupBox6.Location = new System.Drawing.Point(24, 232);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(352, 168);
            this.groupBox6.TabIndex = 33;
            this.groupBox6.TabStop = false;
            // 
            // label35
            // 
            this.label35.Location = new System.Drawing.Point(160, 76);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(100, 16);
            this.label35.TabIndex = 5;
            // 
            // label36
            // 
            this.label36.Location = new System.Drawing.Point(160, 56);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(100, 16);
            this.label36.TabIndex = 4;
            // 
            // label37
            // 
            this.label37.Location = new System.Drawing.Point(160, 32);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(100, 16);
            this.label37.TabIndex = 3;
            // 
            // label38
            // 
            this.label38.Location = new System.Drawing.Point(24, 80);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(100, 16);
            this.label38.TabIndex = 2;
            this.label38.Text = "BAC Status:";
            // 
            // label39
            // 
            this.label39.Location = new System.Drawing.Point(24, 56);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(100, 16);
            this.label39.TabIndex = 1;
            this.label39.Text = "Chip id:";
            // 
            // label40
            // 
            this.label40.Location = new System.Drawing.Point(24, 32);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(100, 16);
            this.label40.TabIndex = 0;
            this.label40.Text = "Air Baud Rate:";
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.label41);
            this.groupBox7.Controls.Add(this.label42);
            this.groupBox7.Controls.Add(this.label43);
            this.groupBox7.Controls.Add(this.label44);
            this.groupBox7.Controls.Add(this.label45);
            this.groupBox7.Controls.Add(this.label46);
            this.groupBox7.Controls.Add(this.label47);
            this.groupBox7.Controls.Add(this.label48);
            this.groupBox7.Controls.Add(this.label49);
            this.groupBox7.Controls.Add(this.label50);
            this.groupBox7.Controls.Add(this.label51);
            this.groupBox7.Controls.Add(this.label52);
            this.groupBox7.Controls.Add(this.label53);
            this.groupBox7.Controls.Add(this.pictureBox5);
            this.groupBox7.Location = new System.Drawing.Point(24, 16);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(352, 208);
            this.groupBox7.TabIndex = 32;
            this.groupBox7.TabStop = false;
            // 
            // label41
            // 
            this.label41.Location = new System.Drawing.Point(240, 128);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(104, 16);
            this.label41.TabIndex = 32;
            // 
            // label42
            // 
            this.label42.Location = new System.Drawing.Point(240, 112);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(104, 16);
            this.label42.TabIndex = 31;
            // 
            // label43
            // 
            this.label43.Location = new System.Drawing.Point(240, 96);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(104, 16);
            this.label43.TabIndex = 30;
            // 
            // label44
            // 
            this.label44.Location = new System.Drawing.Point(240, 80);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(104, 16);
            this.label44.TabIndex = 29;
            // 
            // label45
            // 
            this.label45.Location = new System.Drawing.Point(240, 64);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(104, 16);
            this.label45.TabIndex = 28;
            // 
            // label46
            // 
            this.label46.Location = new System.Drawing.Point(240, 48);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(104, 16);
            this.label46.TabIndex = 27;
            // 
            // label47
            // 
            this.label47.Location = new System.Drawing.Point(136, 128);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(104, 16);
            this.label47.TabIndex = 26;
            this.label47.Text = "Document Number:";
            // 
            // label48
            // 
            this.label48.Location = new System.Drawing.Point(136, 112);
            this.label48.Name = "label48";
            this.label48.Size = new System.Drawing.Size(84, 16);
            this.label48.TabIndex = 25;
            this.label48.Text = "Date of Birth:";
            // 
            // label49
            // 
            this.label49.Location = new System.Drawing.Point(136, 96);
            this.label49.Name = "label49";
            this.label49.Size = new System.Drawing.Size(56, 16);
            this.label49.TabIndex = 24;
            this.label49.Text = "Sex:";
            // 
            // label50
            // 
            this.label50.Location = new System.Drawing.Point(136, 80);
            this.label50.Name = "label50";
            this.label50.Size = new System.Drawing.Size(68, 16);
            this.label50.TabIndex = 23;
            this.label50.Text = "Nationality:";
            // 
            // label51
            // 
            this.label51.Location = new System.Drawing.Point(136, 64);
            this.label51.Name = "label51";
            this.label51.Size = new System.Drawing.Size(68, 16);
            this.label51.TabIndex = 22;
            this.label51.Text = "Forenames:";
            // 
            // label52
            // 
            this.label52.Location = new System.Drawing.Point(136, 48);
            this.label52.Name = "label52";
            this.label52.Size = new System.Drawing.Size(56, 16);
            this.label52.TabIndex = 11;
            this.label52.Text = "Surname:";
            // 
            // label53
            // 
            this.label53.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label53.Location = new System.Drawing.Point(16, 160);
            this.label53.Name = "label53";
            this.label53.Size = new System.Drawing.Size(320, 32);
            this.label53.TabIndex = 3;
            // 
            // pictureBox5
            // 
            this.pictureBox5.Location = new System.Drawing.Point(16, 48);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(104, 96);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox5.TabIndex = 9;
            this.pictureBox5.TabStop = false;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.groupBox8);
            this.tabPage4.Controls.Add(this.groupBox9);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(806, 407);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "UHF";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // groupBox8
            // 
            this.groupBox8.Controls.Add(this.label54);
            this.groupBox8.Location = new System.Drawing.Point(15, 104);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new System.Drawing.Size(773, 51);
            this.groupBox8.TabIndex = 1;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "EPC";
            // 
            // label54
            // 
            this.label54.AutoSize = true;
            this.label54.Location = new System.Drawing.Point(17, 25);
            this.label54.Name = "label54";
            this.label54.Size = new System.Drawing.Size(0, 20);
            this.label54.TabIndex = 0;
            // 
            // groupBox9
            // 
            this.groupBox9.Controls.Add(this.label55);
            this.groupBox9.Controls.Add(this.label56);
            this.groupBox9.Controls.Add(this.label57);
            this.groupBox9.Controls.Add(this.label58);
            this.groupBox9.Controls.Add(this.label59);
            this.groupBox9.Controls.Add(this.label60);
            this.groupBox9.Controls.Add(this.label61);
            this.groupBox9.Controls.Add(this.label62);
            this.groupBox9.Location = new System.Drawing.Point(15, 14);
            this.groupBox9.Name = "groupBox9";
            this.groupBox9.Size = new System.Drawing.Size(773, 75);
            this.groupBox9.TabIndex = 0;
            this.groupBox9.TabStop = false;
            this.groupBox9.Text = "Tag ID";
            // 
            // label55
            // 
            this.label55.AutoSize = true;
            this.label55.Location = new System.Drawing.Point(151, 55);
            this.label55.Name = "label55";
            this.label55.Size = new System.Drawing.Size(0, 20);
            this.label55.TabIndex = 8;
            // 
            // label56
            // 
            this.label56.AutoSize = true;
            this.label56.Location = new System.Drawing.Point(17, 55);
            this.label56.Name = "label56";
            this.label56.Size = new System.Drawing.Size(111, 20);
            this.label56.TabIndex = 7;
            this.label56.Text = "Serial Number: ";
            // 
            // label57
            // 
            this.label57.AutoSize = true;
            this.label57.Location = new System.Drawing.Point(151, 42);
            this.label57.Name = "label57";
            this.label57.Size = new System.Drawing.Size(0, 20);
            this.label57.TabIndex = 6;
            // 
            // label58
            // 
            this.label58.AutoSize = true;
            this.label58.Location = new System.Drawing.Point(17, 42);
            this.label58.Name = "label58";
            this.label58.Size = new System.Drawing.Size(117, 20);
            this.label58.TabIndex = 5;
            this.label58.Text = "Model Number: ";
            // 
            // label59
            // 
            this.label59.AutoSize = true;
            this.label59.Location = new System.Drawing.Point(151, 29);
            this.label59.Name = "label59";
            this.label59.Size = new System.Drawing.Size(0, 20);
            this.label59.TabIndex = 4;
            // 
            // label60
            // 
            this.label60.AutoSize = true;
            this.label60.Location = new System.Drawing.Point(17, 29);
            this.label60.Name = "label60";
            this.label60.Size = new System.Drawing.Size(132, 20);
            this.label60.TabIndex = 3;
            this.label60.Text = "Mask Designer ID: ";
            // 
            // label61
            // 
            this.label61.AutoSize = true;
            this.label61.Location = new System.Drawing.Point(151, 16);
            this.label61.Name = "label61";
            this.label61.Size = new System.Drawing.Size(0, 20);
            this.label61.TabIndex = 2;
            // 
            // label62
            // 
            this.label62.AutoSize = true;
            this.label62.Location = new System.Drawing.Point(17, 16);
            this.label62.Name = "label62";
            this.label62.Size = new System.Drawing.Size(123, 20);
            this.label62.TabIndex = 1;
            this.label62.Text = "Manufacturer ID: ";
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.listView3);
            this.tabPage5.Location = new System.Drawing.Point(4, 22);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(20);
            this.tabPage5.Size = new System.Drawing.Size(806, 407);
            this.tabPage5.TabIndex = 2;
            this.tabPage5.Text = "Timings";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // listView3
            // 
            this.listView3.AllowColumnReorder = true;
            this.listView3.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader7,
            this.columnHeader8,
            this.columnHeader9,
            this.columnHeader10});
            this.listView3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listView3.FullRowSelect = true;
            this.listView3.HideSelection = false;
            this.listView3.Location = new System.Drawing.Point(20, 20);
            this.listView3.Name = "listView3";
            this.listView3.Size = new System.Drawing.Size(766, 367);
            this.listView3.TabIndex = 1;
            this.listView3.UseCompatibleStateImageBehavior = false;
            this.listView3.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Name = "columnHeader7";
            this.columnHeader7.Text = "Time";
            this.columnHeader7.Width = 78;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Name = "columnHeader8";
            this.columnHeader8.Text = "Message Name";
            this.columnHeader8.Width = 156;
            // 
            // columnHeader9
            // 
            this.columnHeader9.Name = "columnHeader9";
            this.columnHeader9.Text = "Size";
            // 
            // columnHeader10
            // 
            this.columnHeader10.Name = "columnHeader10";
            this.columnHeader10.Text = "Data";
            this.columnHeader10.Width = 353;
            // 
            // groupBox10
            // 
            this.groupBox10.Controls.Add(this.richTextBox2);
            this.groupBox10.Controls.Add(this.label63);
            this.groupBox10.Controls.Add(this.label64);
            this.groupBox10.Controls.Add(this.label65);
            this.groupBox10.Controls.Add(this.label66);
            this.groupBox10.Controls.Add(this.label67);
            this.groupBox10.Controls.Add(this.label68);
            this.groupBox10.Controls.Add(this.label69);
            this.groupBox10.Controls.Add(this.label70);
            this.groupBox10.Controls.Add(this.label71);
            this.groupBox10.Controls.Add(this.label72);
            this.groupBox10.Controls.Add(this.label73);
            this.groupBox10.Controls.Add(this.label74);
            this.groupBox10.Controls.Add(this.label75);
            this.groupBox10.Controls.Add(this.pictureBox6);
            this.groupBox10.Location = new System.Drawing.Point(33, 24);
            this.groupBox10.Name = "groupBox10";
            this.groupBox10.Size = new System.Drawing.Size(352, 208);
            this.groupBox10.TabIndex = 31;
            this.groupBox10.TabStop = false;
            // 
            // richTextBox2
            // 
            this.richTextBox2.BackColor = System.Drawing.SystemColors.Control;
            this.richTextBox2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextBox2.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.richTextBox2.Location = new System.Drawing.Point(16, 154);
            this.richTextBox2.Name = "richTextBox2";
            this.richTextBox2.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
            this.richTextBox2.Size = new System.Drawing.Size(320, 40);
            this.richTextBox2.TabIndex = 33;
            this.richTextBox2.Text = "";
            // 
            // label63
            // 
            this.label63.Location = new System.Drawing.Point(24, 24);
            this.label63.Name = "label63";
            this.label63.Size = new System.Drawing.Size(96, 16);
            this.label63.TabIndex = 22;
            // 
            // label64
            // 
            this.label64.Location = new System.Drawing.Point(240, 128);
            this.label64.Name = "label64";
            this.label64.Size = new System.Drawing.Size(104, 16);
            this.label64.TabIndex = 21;
            // 
            // label65
            // 
            this.label65.Location = new System.Drawing.Point(240, 112);
            this.label65.Name = "label65";
            this.label65.Size = new System.Drawing.Size(104, 16);
            this.label65.TabIndex = 20;
            // 
            // label66
            // 
            this.label66.Location = new System.Drawing.Point(240, 96);
            this.label66.Name = "label66";
            this.label66.Size = new System.Drawing.Size(104, 16);
            this.label66.TabIndex = 19;
            // 
            // label67
            // 
            this.label67.Location = new System.Drawing.Point(240, 80);
            this.label67.Name = "label67";
            this.label67.Size = new System.Drawing.Size(104, 16);
            this.label67.TabIndex = 18;
            // 
            // label68
            // 
            this.label68.Location = new System.Drawing.Point(240, 64);
            this.label68.Name = "label68";
            this.label68.Size = new System.Drawing.Size(104, 16);
            this.label68.TabIndex = 17;
            // 
            // label69
            // 
            this.label69.Location = new System.Drawing.Point(240, 48);
            this.label69.Name = "label69";
            this.label69.Size = new System.Drawing.Size(104, 16);
            this.label69.TabIndex = 16;
            // 
            // label70
            // 
            this.label70.Location = new System.Drawing.Point(136, 128);
            this.label70.Name = "label70";
            this.label70.Size = new System.Drawing.Size(104, 16);
            this.label70.TabIndex = 15;
            this.label70.Text = "Document Number:";
            // 
            // label71
            // 
            this.label71.Location = new System.Drawing.Point(136, 112);
            this.label71.Name = "label71";
            this.label71.Size = new System.Drawing.Size(84, 16);
            this.label71.TabIndex = 14;
            this.label71.Text = "Date of Birth:";
            // 
            // label72
            // 
            this.label72.Location = new System.Drawing.Point(136, 96);
            this.label72.Name = "label72";
            this.label72.Size = new System.Drawing.Size(56, 16);
            this.label72.TabIndex = 13;
            this.label72.Text = "Sex:";
            // 
            // label73
            // 
            this.label73.Location = new System.Drawing.Point(136, 80);
            this.label73.Name = "label73";
            this.label73.Size = new System.Drawing.Size(68, 16);
            this.label73.TabIndex = 12;
            this.label73.Text = "Nationality:";
            // 
            // label74
            // 
            this.label74.Location = new System.Drawing.Point(136, 64);
            this.label74.Name = "label74";
            this.label74.Size = new System.Drawing.Size(68, 16);
            this.label74.TabIndex = 11;
            this.label74.Text = "Forenames:";
            // 
            // label75
            // 
            this.label75.Location = new System.Drawing.Point(136, 48);
            this.label75.Name = "label75";
            this.label75.Size = new System.Drawing.Size(56, 16);
            this.label75.TabIndex = 10;
            this.label75.Text = "Surname:";
            // 
            // pictureBox6
            // 
            this.pictureBox6.Location = new System.Drawing.Point(24, 48);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(96, 96);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox6.TabIndex = 9;
            this.pictureBox6.TabStop = false;
            // 
            // label76
            // 
            this.label76.Location = new System.Drawing.Point(3, 240);
            this.label76.Name = "label76";
            this.label76.Size = new System.Drawing.Size(24, 16);
            this.label76.TabIndex = 29;
            this.label76.Text = "IR:";
            this.label76.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pictureBox7
            // 
            this.pictureBox7.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBox7.Location = new System.Drawing.Point(33, 240);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Size = new System.Drawing.Size(352, 152);
            this.pictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox7.TabIndex = 24;
            this.pictureBox7.TabStop = false;
            // 
            // pictureBox8
            // 
            this.pictureBox8.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBox8.Location = new System.Drawing.Point(440, 24);
            this.pictureBox8.Name = "pictureBox8";
            this.pictureBox8.Size = new System.Drawing.Size(352, 178);
            this.pictureBox8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox8.TabIndex = 20;
            this.pictureBox8.TabStop = false;
            // 
            // label77
            // 
            this.label77.Location = new System.Drawing.Point(407, 24);
            this.label77.Name = "label77";
            this.label77.Size = new System.Drawing.Size(27, 16);
            this.label77.TabIndex = 25;
            this.label77.Text = "Vis:";
            this.label77.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pictureBox9
            // 
            this.pictureBox9.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBox9.Location = new System.Drawing.Point(440, 214);
            this.pictureBox9.Name = "pictureBox9";
            this.pictureBox9.Size = new System.Drawing.Size(352, 178);
            this.pictureBox9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox9.TabIndex = 21;
            this.pictureBox9.TabStop = false;
            // 
            // label78
            // 
            this.label78.Location = new System.Drawing.Point(404, 216);
            this.label78.Name = "label78";
            this.label78.Size = new System.Drawing.Size(30, 16);
            this.label78.TabIndex = 26;
            this.label78.Text = "UV:";
            this.label78.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // MainForm
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(6, 15);
            this.ClientSize = new System.Drawing.Size(1105, 675);
            this.Controls.Add(this.statusBar);
            this.Controls.Add(this.MainMenu);
            this.Controls.Add(this.tabControl);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.MainMenuStrip = this.MainMenu;
            this.Name = "MainForm";
            this.Text = "Page Reader Non-Blocking High Level Example - .NET";
            this.Closing += new System.ComponentModel.CancelEventHandler(this.MainForm_Closing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.MainMenu.ResumeLayout(false);
            this.MainMenu.PerformLayout();
            this.statusBar.ResumeLayout(false);
            this.statusBar.PerformLayout();
            this.TimingsTab.ResumeLayout(false);
            this.UHFTab.ResumeLayout(false);
            this.EPCGroupBox.ResumeLayout(false);
            this.EPCGroupBox.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.rfImage)).EndInit();
            this.ImagesTab.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.photoImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.irImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.visibleImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uvImage)).EndInit();
            this.tabControl.ResumeLayout(false);
            this.ImagesRearTab.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.irImageRear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.visibleImageRear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uvImageRear)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            this.groupBox7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.tabPage4.ResumeLayout(false);
            this.groupBox8.ResumeLayout(false);
            this.groupBox8.PerformLayout();
            this.groupBox9.ResumeLayout(false);
            this.groupBox9.PerformLayout();
            this.tabPage5.ResumeLayout(false);
            this.groupBox10.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        [System.Runtime.InteropServices.DllImport("kernel32.dll")]
        private static extern bool AllocConsole();
        static void Main()
        {
            AllocConsole();
            //Console.WriteLine("in main app rinning");
            Application.Run(new MainForm());
        }

        void DataCallbackThreadHelper(MMM.Readers.FullPage.DataType aDataType, object aData)
        {
            if (_threadHelperControl.InvokeRequired)
            {
                //Console.WriteLine("in threadhelper control");
                _threadHelperControl.Invoke(
                    new MMM.Readers.FullPage.DataDelegate(DataCallback),
                    new object[] { aDataType, aData }
                );
            }
            else
            {
                //Console.WriteLine("in else");
                DataCallback(aDataType, aData);
            }
        }
        private Image? facePhotoImage;
        private Image? documentPhotoImage;

        private Image? irPhotoImage;

        private Image? uvPhotoImage;

        private MMM.Readers.CodelineData? reqBody;
        string getImageBase64(Bitmap data)
        {
            string returnBase64;
            using (MemoryStream ms = new MemoryStream())
            {
                data.Save(ms, ImageFormat.Jpeg); // Corrected: ImageFormat now found
                byte[] imageBytes = ms.ToArray();
                returnBase64 = Convert.ToBase64String(imageBytes);
                //Console.WriteLine("Image successfully converted to Base64.");
            }
            return returnBase64;
        }
        private void AttemptSendPassportData()
        {
            // Only send if both codeline data (reqBody) and photo image (_currentPhotoImage) are available
            if (
                    reqBody.HasValue && facePhotoImage != null &&
                    documentPhotoImage != null && irPhotoImage != null &&
                    uvPhotoImage != null
                )
            {
                Console.WriteLine("Both codeline data and photo image are ready. Attempting to send request.");

                string faceImage64 = null;
                string documentImage64 = null;
                string irImage64 = null;
                string uvImage64 = null;

                try
                {
                    {
                        // Corrected: Explicitly cast facePhotoImage to Bitmap
                        Bitmap faceBitmapToSave = facePhotoImage as Bitmap;
                        Bitmap docBitmapToSave = documentPhotoImage as Bitmap;
                        Bitmap irBitmapToSave = irPhotoImage as Bitmap;
                        Bitmap uvBitmapToSave = uvPhotoImage as Bitmap;

                        if (faceBitmapToSave != null)
                        {
                            faceImage64 = getImageBase64(faceBitmapToSave);
                        }
                        if (docBitmapToSave != null)
                        {
                            documentImage64 = getImageBase64(docBitmapToSave);
                        }
                        if (irBitmapToSave != null)
                        {
                            irImage64 = getImageBase64(irBitmapToSave);
                        }
                        if (uvBitmapToSave != null)
                        {
                            uvImage64 = getImageBase64(uvBitmapToSave);
                        }

                    }
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error converting image to Base64: {ex.Message}");
                    faceImage64 = null;
                    documentImage64 = null;
                    irImage64 = null;
                    uvImage64 = null;
                }

                PassportService passportService = new PassportService();
                passportService.PostRequest(reqBody, faceImage64, documentImage64,
                    irImage64, uvImage64);
                
                //Console.WriteLine(reqBody.Value.Surname);

                Console.WriteLine(reqBody.Value.Surname);
                reqBody = null;
                facePhotoImage = null;
                documentPhotoImage = null;
                irPhotoImage = null;
                uvPhotoImage = null;

                Console.WriteLine("Passport data sent. Fields reset for next scan.");
            }
        }

        void DataCallback(MMM.Readers.FullPage.DataType aDataType, object aData)
        {
            try
            {
                LogDataItem(aDataType, aData);

                if (aData != null)
                {
                    switch (aDataType)
                    {
                        case MMM.Readers.FullPage.DataType.CD_CODELINE_DATA:
                            {
                                MMM.Readers.CodelineData codeline = (MMM.Readers.CodelineData)aData;
                                reqBody = (MMM.Readers.CodelineData)aData;
                                //MMM.Readers.CodelineData data = (MMM.Readers.CodelineData)aData;

                                //bool needsFlip = false;
                                //if (codeline.LineCount == 0 ||
                                //    (codeline.LineCount > 0 && codeline.Line1.Length <= 36) ||
                                //    (codeline.LineCount > 1 && codeline.Line2.Length <= 36) ||
                                //    (codeline.LineCount > 2 && codeline.Line3.Length <= 36) ||
                                //    string.Compare(codeline.DocType, "UNKNOWN DOCUMENT", true) == 0)
                                //{
                                //    needsFlip = true;
                                //}

                                richTextBoxCodeline.Text =
                                    codeline.Line1 + "\n" +
                                    codeline.Line2 + "\n" +
                                    codeline.Line3;
                                HighlightCodelineCheckDigits(codeline);
                                lblSurname.Text = codeline.Surname;
                                lblForenames.Text = codeline.Forenames;
                                lblNationality.Text = codeline.Nationality;
                                lblSex.Text = codeline.Sex;
                                lblDateOfBirth.Text = string.Format(
                                    "{0:00}-{1:00}-{2:00}",
                                    codeline.DateOfBirth.Day,
                                    codeline.DateOfBirth.Month,
                                    codeline.DateOfBirth.Year
                                );
                                Console.WriteLine(codeline.DateOfBirth);
                                lblDocumentNumber.Text = codeline.DocNumber;
                                lblDocumentType.Text = codeline.DocType;
                                //Console.WriteLine("Data set ", reqBody);
                                AttemptSendPassportData();
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_IMAGEIR:
                            {
                                irImage.Image = aData as Bitmap;
                                irPhotoImage = aData as Bitmap;
                                AttemptSendPassportData();

                                //bool needsFlip = false;

                                //const int TD36MM_Width = 110;

                                //Bitmap test = aData as Bitmap;
                                //int widthMM = (int)(test.Width * 25.6 / test.VerticalResolution);

                                //if (widthMM < (TD36MM_Width + 5))
                                //{
                                //    // Must be less than passport width
                                //    needsFlip = true;
                                //}

                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_IMAGEVIS:
                            {
                                visibleImage.Image = aData as Bitmap;
                                documentPhotoImage = aData as Bitmap;
                                AttemptSendPassportData();
                                break;
                            }

                        case MMM.Readers.FullPage.DataType.CD_BARCODE_PDF417:
                        case MMM.Readers.FullPage.DataType.CD_BARCODE_1D_INDUSTRIAL_2_OF_5:
                        case MMM.Readers.FullPage.DataType.CD_BARCODE_1D_INTERLEAVED_2_OF_5:
                        case MMM.Readers.FullPage.DataType.CD_BARCODE_1D_IATA_2_OF_5:
                        case MMM.Readers.FullPage.DataType.CD_BARCODE_1D_3_OF_9:
                        case MMM.Readers.FullPage.DataType.CD_BARCODE_1D_128:
                        case MMM.Readers.FullPage.DataType.CD_BARCODE_1D_CODE_93:
                        case MMM.Readers.FullPage.DataType.CD_BARCODE_1D_CODABAR:
                        case MMM.Readers.FullPage.DataType.CD_BARCODE_1D_UPC_EAN:
                            {
                                if (aData is MMM.Readers.FullPage.PluginData)
                                {
                                    MMM.Readers.FullPage.PluginData barcodeData = (MMM.Readers.FullPage.PluginData)aData;
                                    if (barcodeData.puDataFormat == MMM.Readers.FullPage.DataFormat.DF_STRING_ASCII)
                                    {
                                        if (barcodeData.puData is string)
                                        {
                                            string data = barcodeData.puData.ToString();
                                        }
                                        else
                                        {
                                            // In the event a barcode is not really ASCII and has embedded 0x00
                                            byte[] data = (byte[])barcodeData.puData;
                                        }
                                    }
                                    else if (barcodeData.puDataFormat == MMM.Readers.FullPage.DataFormat.DF_BINARYDATA)
                                    {
                                        byte[] data = (byte[])barcodeData.puData;
                                    }

                                    //if (!String.IsNullOrEmpty(barcodeData.puFieldName) && barcodeData.puFieldName.Equals("side2", StringComparison.InvariantCultureIgnoreCase))
                                }
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_IMAGEPHOTO:
                            {
                                photoImage.Image = aData as Bitmap;

                                facePhotoImage = aData as Bitmap;
                                AttemptSendPassportData();
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_IMAGEUV:
                            {
                                uvImage.Image = aData as Bitmap;

                                uvPhotoImage = aData as Bitmap;

                                AttemptSendPassportData();

                                //Bitmap test = aData as Bitmap;
                                //float xDpi = (float)test.Width / 3.375f;
                                //float yDpi = (float)test.Height / 2.125f;
                                //test.SetResolution(xDpi, yDpi);

                                //test.Save("C:\\temp\\cr5400dpitestUV.png", System.Drawing.Imaging.ImageFormat.Png);

                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_IMAGEIRREAR:
                            {
                                irImageRear.Image = aData as Bitmap;
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_IMAGEVISREAR:
                            {
                                visibleImageRear.Image = aData as Bitmap;
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_IMAGEUVREAR:
                            {
                                uvImageRear.Image = aData as Bitmap;
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_SCAIRBAUD:
                            {
                                lblAirBaudRate.Text = aData as string;
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_BACKEY_CORRECTION:
                            {
                                bool lTemp = _threadHelperControl.InvokeRequired;
                                {
                                    System.Text.StringBuilder lStringBuilder =
                                        aData as System.Text.StringBuilder;

                                    if (lStringBuilder != null)
                                    {
                                        FormBACKeyCorrection lForm = new FormBACKeyCorrection();
                                        lForm.SetCodeline(lStringBuilder.ToString());

                                        if (lForm.ShowDialog() == DialogResult.OK)
                                        {
                                            lStringBuilder.Clear();
                                            lStringBuilder.Append(lForm.GetCodeline());
                                        }
                                    }
                                }

                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_SCDG1_CODELINE_DATA:
                            {
                                MMM.Readers.CodelineData codeline = (MMM.Readers.CodelineData)aData;

                                lblRFCodeline.Text = codeline.Data;

                                lblRFSurname.Text = codeline.Surname;
                                lblRFForenames.Text = codeline.Forenames;
                                lblRFNationality.Text = codeline.Nationality;
                                lblRFSex.Text = codeline.Sex;
                                lblRFDateOfBirth.Text = string.Format(
                                    "{0:00}-{1:00}-{2:00}",
                                    codeline.DateOfBirth.Day,
                                    codeline.DateOfBirth.Month,
                                    codeline.DateOfBirth.Year
                                );
                                lblRFDocNumber.Text = codeline.DocNumber;
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_SCDG2_PHOTO:
                        case MMM.Readers.FullPage.DataType.CD_SCDG6_EDL_PHOTO:
                            {
                                byte[] lInputBuffer = aData as byte[];
                                try
                                {
                                    // .NET bitmaps can be constructed from JPEG images
                                    System.IO.Stream streamBuffer = new System.IO.MemoryStream();
                                    streamBuffer.Write(lInputBuffer, 0, lInputBuffer.Length);
                                    streamBuffer.Seek(0, System.IO.SeekOrigin.Begin);
                                    rfImage.Image = new Bitmap(streamBuffer);
                                }
                                catch (Exception imgExcept)
                                {
                                    // but it throws an exception if its a JPEG 2000. You can use the 
                                    // low level API to convert JPEG 2000 to BMP though.
                                    byte[] lOutputBuffer = null;

                                    MMM.Readers.Modules.Imaging.ConvertFormat
                                                (MMM.Readers.FullPage.ImageFormats.RTE_BMP,
                                                lInputBuffer, out lOutputBuffer);

                                    if (lOutputBuffer != null)
                                    {
                                        try
                                        {
                                            System.IO.Stream j2kStream = new System.IO.MemoryStream();
                                            j2kStream.Write(lOutputBuffer, 0, lOutputBuffer.Length);
                                            j2kStream.Seek(0, System.IO.SeekOrigin.Begin);
                                            rfImage.Image = new Bitmap(j2kStream);
                                        }
                                        catch (Exception decodeExcept)
                                        {
                                            System.Windows.Forms.MessageBox.Show(decodeExcept.ToString());
                                        }
                                    }
                                }

                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_SCCHIPID:
                            {
                                lblChipId.Text = aData as string;
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_SCDG1_VALIDATE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG2_VALIDATE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG3_VALIDATE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG4_VALIDATE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG5_VALIDATE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG6_VALIDATE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG7_VALIDATE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG8_VALIDATE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG9_VALIDATE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG10_VALIDATE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG11_VALIDATE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG12_VALIDATE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG13_VALIDATE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG14_VALIDATE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG15_VALIDATE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG16_VALIDATE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG1_VALIDATE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG2_VALIDATE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG3_VALIDATE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG4_VALIDATE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG5_VALIDATE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG6_VALIDATE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG7_VALIDATE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG8_VALIDATE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG9_VALIDATE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG10_VALIDATE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG11_VALIDATE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG12_VALIDATE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG13_VALIDATE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG14_VALIDATE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG15_VALIDATE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG16_VALIDATE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG17_VALIDATE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG18_VALIDATE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG19_VALIDATE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG20_VALIDATE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG21_VALIDATE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG22_VALIDATE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG1_VALIDATE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG2_VALIDATE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG3_VALIDATE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG4_VALIDATE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG5_VALIDATE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG6_VALIDATE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG7_VALIDATE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG8_VALIDATE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG9_VALIDATE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG10_VALIDATE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG11_VALIDATE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG12_VALIDATE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG13_VALIDATE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG14_VALIDATE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCSIGNEDATTRS_VALIDATE:
                        case MMM.Readers.FullPage.DataType.CD_SCSIGNEDATTRS_VALIDATE_CARD_SECURITY_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCSIGNEDATTRS_VALIDATE_CHIP_SECURITY_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCSIGNATURE_VALIDATE:
                        case MMM.Readers.FullPage.DataType.CD_SCSIGNATURE_VALIDATE_CARD_SECURITY_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCSIGNATURE_VALIDATE_CHIP_SECURITY_FILE:
                        case MMM.Readers.FullPage.DataType.CD_VALIDATE_DOC_SIGNER_CERT:
                            {
                                ListViewItem thisItem = validatedList.Items.Add(aDataType.ToString());

                                MMM.Readers.Modules.RF.ValidationCode lValidationResult = (MMM.Readers.Modules.RF.ValidationCode)aData;
                                thisItem.SubItems.Add(lValidationResult.ToString());
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_ACTIVE_AUTHENTICATION:
                        case MMM.Readers.FullPage.DataType.CD_SCBAC_STATUS:
                        case MMM.Readers.FullPage.DataType.CD_SAC_STATUS:
                        case MMM.Readers.FullPage.DataType.CD_SCTERMINAL_AUTHENTICATION_STATUS:
                        case MMM.Readers.FullPage.DataType.CD_SCCHIP_AUTHENTICATION_STATUS:
                        case MMM.Readers.FullPage.DataType.CD_DATAPAGE_TO_CHIP_MRZ_COMPARISON:
                        case MMM.Readers.FullPage.DataType.CD_DATAPAGE_TO_CHIP_FACE_COMPARISON:
                            {
                                ListViewItem thisItem = validatedList.Items.Add(aDataType.ToString());

                                MMM.Readers.Modules.RF.TriState lState = (MMM.Readers.Modules.RF.TriState)aData;
                                thisItem.SubItems.Add(lState.ToString());
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_SCDG1_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG2_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG3_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG4_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG5_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG6_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG7_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG8_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG9_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG10_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG11_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG12_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG13_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG14_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG15_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG16_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG1_FILE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG2_FILE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG3_FILE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG4_FILE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG5_FILE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG6_FILE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG7_FILE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG8_FILE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG9_FILE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG10_FILE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG11_FILE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG12_FILE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG13_FILE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG14_FILE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG15_FILE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG16_FILE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG17_FILE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG18_FILE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG19_FILE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG20_FILE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG21_FILE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG22_FILE_EID:
                        case MMM.Readers.FullPage.DataType.CD_SCEF_COM_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCEF_SOD_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCEF_CVCA_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCEF_CARD_SECURITY_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCEF_CHIP_SECURITY_FILE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG1_FILE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG2_FILE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG3_FILE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG4_FILE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG5_FILE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG6_FILE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG7_FILE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG8_FILE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG9_FILE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG10_FILE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG11_FILE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG12_FILE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG13_FILE_EDL:
                        case MMM.Readers.FullPage.DataType.CD_SCDG14_FILE_EDL:
                            {
                                byte[] lFileData = aData as byte[];

                                ListViewItem thisItem = dataFileList.Items.Add(aDataType.ToString());
                                thisItem.SubItems.Add(lFileData.Length.ToString() + " bytes");
                                break;
                            }

                        case MMM.Readers.FullPage.DataType.CD_UHF_EPC:
                            {
                                String lEPCString = "";
                                foreach (byte lByte in (byte[])aData)
                                {
                                    if (lEPCString.Length != 0)
                                        lEPCString += "-";
                                    lEPCString += lByte.ToString("X4");
                                }

                                EPCField.Text = lEPCString;
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_UHF_TAGID:
                            {
                                if (aData is MMM.Readers.FullPage.UHFTagIDData)
                                {
                                    DisplayUHFTagID(
                                        (MMM.Readers.FullPage.UHFTagIDData)aData);
                                }
                                break;
                            }
                        #region eID
                        // eID related data for reference
                        case MMM.Readers.FullPage.DataType.CD_SCDG2_EID_ISSUING_ENTITY:
                            {
                                MMM.Readers.FullPage.EIDASIssuingEntity data = (MMM.Readers.FullPage.EIDASIssuingEntity)aData;
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_SCDG3_EID_VALIDITY_PERIOD:
                            {
                                MMM.Readers.FullPage.EIDASValidityPeriod data = (MMM.Readers.FullPage.EIDASValidityPeriod)aData;
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_SCDG9_EID_PLACE_OF_BIRTH:
                            {
                                MMM.Readers.FullPage.EIDASGeneralPlace data = (MMM.Readers.FullPage.EIDASGeneralPlace)aData;
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_SCDG17_EID_PLACE_OF_RESIDENCE:
                            {
                                MMM.Readers.FullPage.EIDASPlaceOfResidence data = (MMM.Readers.FullPage.EIDASPlaceOfResidence)aData;
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_SCDG12_EID_OPTIONAL_DATA_R:
                        case MMM.Readers.FullPage.DataType.CD_SCDG14_EID_WRITTEN_SIGNATURE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG18_EID_MUNICIPALITY_ID:
                        case MMM.Readers.FullPage.DataType.CD_SCDG21_EID_OPTIONAL_DATA_RW:
                            {
                                byte[] data = (byte[])aData;
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_SCDG1_EID_DOCUMENT_TYPE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG4_EID_GIVEN_NAMES:
                        case MMM.Readers.FullPage.DataType.CD_SCDG5_EID_FAMILY_NAMES:
                        case MMM.Readers.FullPage.DataType.CD_SCDG6_EID_NOM_DE_PLUME:
                        case MMM.Readers.FullPage.DataType.CD_SCDG7_EID_ACADEMIC_TITLE:
                        case MMM.Readers.FullPage.DataType.CD_SCDG8_EID_DATE_OF_BIRTH:
                        case MMM.Readers.FullPage.DataType.CD_SCDG10_EID_NATIONALITY:
                        case MMM.Readers.FullPage.DataType.CD_SCDG11_EID_SEX:
                        case MMM.Readers.FullPage.DataType.CD_SCDG13_EID_BIRTH_NAME:
                        case MMM.Readers.FullPage.DataType.CD_SCDG19_EID_RESIDENCE_PERMIT_1:
                        case MMM.Readers.FullPage.DataType.CD_SCDG20_EID_RESIDENCE_PERMIT_2:
                            {
                                string test = aData.ToString();
                                break;
                            }
                        #endregion
                        case MMM.Readers.FullPage.DataType.CD_SCDG1_EDL_DATA:
                            {
                                MMM.Readers.FullPage.EDLDataGroup1Data data = (MMM.Readers.FullPage.EDLDataGroup1Data)aData;
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_INSPECTION:
                            {
                                MMM.Readers.FullPage.AuthInspectionData data = (MMM.Readers.FullPage.AuthInspectionData)aData;
                                break;
                            }
                    }

                    switch (aDataType)
                    {
                        case MMM.Readers.FullPage.DataType.CD_SCBAC_STATUS:
                            {
                                MMM.Readers.Modules.RF.TriState lState = (MMM.Readers.Modules.RF.TriState)aData;
                                this.lblBACStatus.Text = lState.ToString();
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_ACTIVE_AUTHENTICATION:
                            {
                                MMM.Readers.Modules.RF.TriState lState = (MMM.Readers.Modules.RF.TriState)aData;
                                this.lblAAStatus.Text = lState.ToString();
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_SCCHIP_AUTHENTICATION_STATUS:
                            {
                                MMM.Readers.Modules.RF.TriState lState = (MMM.Readers.Modules.RF.TriState)aData;
                                this.lblCAStatus.Text = lState.ToString();
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_SCTERMINAL_AUTHENTICATION_STATUS:
                            {
                                MMM.Readers.Modules.RF.TriState lState = (MMM.Readers.Modules.RF.TriState)aData;
                                this.lblTAStatus.Text = lState.ToString();
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_SAC_STATUS:
                            {
                                MMM.Readers.Modules.RF.TriState lState = (MMM.Readers.Modules.RF.TriState)aData;
                                this.lblSACStatus.Text = lState.ToString();
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_DATAPAGE_TO_CHIP_MRZ_COMPARISON:
                            {
                                MMM.Readers.Modules.RF.TriState lState = (MMM.Readers.Modules.RF.TriState)aData;
                                this.lblMrzComparison.Text = lState.ToString();
                                break;
                            }
                        case MMM.Readers.FullPage.DataType.CD_DATAPAGE_TO_CHIP_FACE_COMPARISON:
                            {
                                MMM.Readers.Modules.RF.TriState lState = (MMM.Readers.Modules.RF.TriState)aData;
                                this.lblFaceComparison.Text = lState.ToString();
                                break;
                            }
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(
                    e.ToString(),
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        void HighlightCodelineCheckDigits(MMM.Readers.CodelineData aCodeline)
        {
            for (int loop = 0; loop < aCodeline.CheckDigitDataListCount; loop++)
            {
                MMM.Readers.CodelineCheckDigitData lCDData = aCodeline.CheckDigitDataList[loop];
                int lIndex = lCDData.puCodelinePos;
                for (int line = 1; line < lCDData.puCodelineNumber; line++)
                {
                    switch (line)
                    {
                        case 1:
                            lIndex += aCodeline.Line1.Length;
                            ++lIndex; //Add 1 for EOL char
                            break;
                        case 2:
                            lIndex += aCodeline.Line2.Length;
                            ++lIndex; //Add 1 for EOL char
                            break;
                    }
                }

                richTextBoxCodeline.Select(lIndex, 1);
                if (lCDData.puValueExpected == lCDData.puValueRead)
                    richTextBoxCodeline.SelectionColor = Color.Green;
                else
                    richTextBoxCodeline.SelectionColor = Color.Red;
                richTextBoxCodeline.DeselectAll();
            }
        }


        void EventCallbackThreadHelper(MMM.Readers.FullPage.EventCode aEventType)
        {
            if (_threadHelperControl.InvokeRequired)
            {
                _threadHelperControl.Invoke(
                    new MMM.Readers.FullPage.EventDelegate(EventCallback),
                    new object[] { aEventType }
                );
            }
            else
            {
                EventCallback(aEventType);
            }
        }

        void EventCallback(MMM.Readers.FullPage.EventCode aEventType)
        {
            try
            {
                LogEvent(aEventType);

                switch (aEventType)
                {
                    case MMM.Readers.FullPage.EventCode.SETTINGS_INITIALISED:
                        {
                            // You may wish to change the settings immediately after they have 
                            // been loaded - for example, to turn off options that you do not 
                            // want.
                            MMM.Readers.FullPage.ReaderSettings settings;
                            MMM.Readers.ErrorCode errorCode = MMM.Readers.FullPage.Reader.GetSettings(
                                out settings
                            );

                            if (errorCode == MMM.Readers.ErrorCode.NO_ERROR_OCCURRED)
                            {
                                if (settings.puCameraSettings.puSplitImage == false)
                                    this.tabControl.Controls.Remove(this.ImagesRearTab);

                                settings.puDataToSend.send |=
                                    MMM.Readers.FullPage.DataSendSet.Flags.DOCMARKERS;
                                settings.puDataToSend.special |=
                                    MMM.Readers.FullPage.DataSendSet.Flags.VISIBLEIMAGE |
                                    MMM.Readers.FullPage.DataSendSet.Flags.IRIMAGE;

                                settings.puDataToSend.special &= ~MMM.Readers.FullPage.DataSendSet.Flags.UVIMAGE;

                                MMM.Readers.FullPage.Reader.UpdateSettings(settings);

                                MMM.Readers.FullPage.Reader.EnableLogging(
                                    true,
                                    settings.puLoggingSettings.logLevel,
                                    (int)settings.puLoggingSettings.logMask,
                                    "HLNonBlockingExample.Net.log"
                                );
                            }
                            else
                            {
                                MessageBox.Show(
                                    "GetSettings failure, check for Settings " +
                                    "structure mis-match. Error: " +
                                    errorCode.ToString(),
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error
                                );
                            }
                            break;
                        }
                    case MMM.Readers.FullPage.EventCode.DOC_ON_WINDOW:
                        {
                            // If using a CR5400, you can control insertion of the document by setting the initial reader 
                            // state to READER_DISABLED, which will leave the card in the up position in the reader.
                            // When you receive DOC_ON_WINDOW here, you can insert the document and enable the
                            // reader to process the document.  Then, on END_OF_DOCUMENT_DATA, set the reader state back to READER_DISABLED.
                            //if (MMM.Readers.FullPage.Reader.GetState() == MMM.Readers.FullPage.ReaderState.READER_DISABLED)
                            //{
                            //    MMM.Readers.FullPage.Reader.InsertDocument();
                            //    MMM.Readers.FullPage.Reader.SetState(MMM.Readers.FullPage.ReaderState.READER_ENABLED, false);
                            //}
                            prDocStartTime = System.DateTime.UtcNow;
                            Clear();
                            break;
                        }
                    case MMM.Readers.FullPage.EventCode.PLUGINS_INITIALISED:
                        {
                            int lIndex = 0;
                            string lPluginName = "";

                            while (
                                MMM.Readers.FullPage.Reader.GetPluginName(
                                    ref lPluginName,
                                    lIndex
                                ) == MMM.Readers.ErrorCode.NO_ERROR_OCCURRED &&
                                lPluginName.Length > 0
                            )
                            {
                                ListViewItem thisItem = TimingsList.Items.Add(
                                    System.DateTime.UtcNow.ToLongTimeString()
                                );
                                thisItem.SubItems.Add("Plugin Found");
                                thisItem.SubItems.Add("");
                                thisItem.SubItems.Add(lPluginName);
                                ++lIndex;

                                //							//Example of how to enable a plugin
                                //							MMM.Readers.FullPage.Reader.EnablePlugin(
                                //								lPluginName,
                                //								true
                                //							);
                            }

                            // The folloiwng code shows how to enable Hardware AutoCapture on the AT10K 550.
                            // This requires setting detection to ActiveReader mode (on reader firmware) and
                            // enabling AutoCapture.  This should result in faster image capture time for improved
                            // document reading times and better images for decoding barcodes on paper/phones.
                            //MMM.Readers.ErrorCode result = MMM.Readers.ErrorCode.NO_ERROR_OCCURRED;
                            //MMM.Readers.FullPage.HardwareConfig hardwareConfig = MMM.Readers.Modules.Reader.GetHardwareConfig(false);

                            //var firmwareVersion = new string(hardwareConfig.puLCBPartNum);
                            //if (!string.IsNullOrEmpty(firmwareVersion) && firmwareVersion.StartsWith("FW00286")) // AT10K 550 DPI
                            //{
                            //    MMM.Readers.FullPage.ReaderSettings settings;
                            //    result = MMM.Readers.FullPage.Reader.GetSettings(
                            //        out settings
                            //    );
                            //    if (result == MMM.Readers.ErrorCode.NO_ERROR_OCCURRED)
                            //    {
                            //        settings.puCameraSettings.flap = 0x20;
                            //        settings.puDocDetectSettings.useHardwareAutoCapture = 1;

                            //        result = MMM.Readers.FullPage.Reader.UpdateSettings(settings);
                            //    }

                            //}

                            break;
                        }
                    case MMM.Readers.FullPage.EventCode.END_OF_DOCUMENT_DATA:
                        {
                            System.TimeSpan duration = (System.DateTime.UtcNow - prDocStartTime);
                            float docTime = duration.Ticks / System.TimeSpan.TicksPerSecond;
                            TimePanel.Text =
                                "Time: " + docTime.ToString() + "s";

                            //if (MMM.Readers.FullPage.Reader.GetState() != MMM.Readers.FullPage.ReaderState.READER_DISABLED)
                            //{
                            //    MMM.Readers.FullPage.Reader.SetState(MMM.Readers.FullPage.ReaderState.READER_DISABLED, false);
                            //}
                            break;
                        }
                }

                UpdateState(MMM.Readers.FullPage.Reader.GetState());
            }
            catch (Exception e)
            {
                LogError(0, e.Message);
            }
        }

        void Clear()
        {
            richTextBoxCodeline.Text = "";
            lblSurname.Text = "";
            lblForenames.Text = "";
            lblNationality.Text = "";
            lblSex.Text = "";
            lblDateOfBirth.Text = "";
            lblDocumentNumber.Text = "";
            lblDocumentType.Text = "";
            irImage.Image = null;
            visibleImage.Image = null;
            photoImage.Image = null;
            uvImage.Image = null;

            irImageRear.Image = null;
            visibleImageRear.Image = null;
            uvImageRear.Image = null;

            lblRFCodeline.Text = "";
            lblRFSurname.Text = "";
            lblRFForenames.Text = "";
            lblRFNationality.Text = "";
            lblRFSex.Text = "";
            lblRFDateOfBirth.Text = "";
            lblRFDocNumber.Text = "";
            rfImage.Image = null;
            validatedList.Items.Clear();
            dataFileList.Items.Clear();

            lblChipId.Text = "";
            lblAirBaudRate.Text = "";
            lblBACStatus.Text = "";
            lblAAStatus.Text = "";
            lblCAStatus.Text = "";
            lblTAStatus.Text = "";
            lblSACStatus.Text = "";
            lblMrzComparison.Text = "";
            lblFaceComparison.Text = "";
        }

        void UpdateState(MMM.Readers.FullPage.ReaderState state)
        {
            StatePanel.Text = "State:" + state.ToString();

            System.TimeSpan duration = (System.DateTime.UtcNow - prDocStartTime);
            float docTime = duration.Ticks / System.TimeSpan.TicksPerSecond;
            TimePanel.Text =
                "Time: " + docTime.ToString() + "s";
        }

        void ErrorCallbackThreadHelper(
            MMM.Readers.ErrorCode aErrorCode,
            string aErrorMessage
        )
        {
            if (_threadHelperControl.InvokeRequired)
            {
                _threadHelperControl.Invoke(
                    new MMM.Readers.ErrorDelegate(ErrorCallback),
                    new object[] { aErrorCode, aErrorMessage }
                );
            }
            else
            {
                ErrorCallback(aErrorCode, aErrorMessage);
            }
        }

        void ErrorCallback(MMM.Readers.ErrorCode aErrorCode, string aErrorMessage)
        {
            LogError(aErrorCode, aErrorMessage);
        }

        void WarningCallbackThreadHelper(
            MMM.Readers.WarningCode aWarningCode,
            string aWarningMessage
        )
        {
            if (_threadHelperControl.InvokeRequired)
            {
                _threadHelperControl.Invoke(
                    new MMM.Readers.WarningDelegate(WarningCallback),
                    new object[] { aWarningCode, aWarningMessage }
                );
            }
            else
            {
                WarningCallback(aWarningCode, aWarningMessage);
            }
        }

        void WarningCallback(MMM.Readers.WarningCode aWarningCode, string aWarningMessage)
        {
            LogWarning(aWarningCode, aWarningMessage);
        }

        bool CertificateCallbackThreadHelper(
            byte[] aCertIdentifier,
            MMM.Readers.Modules.RF.CertType aCertType,
            out byte[] aCertBuffer
        )
        {
            if (_threadHelperControl.InvokeRequired)
            {
                aCertBuffer = null;
                object[] lParams = new object[]
                {
                    aCertIdentifier, aCertType, aCertBuffer
                };
                bool lResult = (bool)_threadHelperControl.Invoke(
                    new MMM.Readers.FullPage.CertificateDelegate(CertificateCallback),
                    lParams
                    );

                aCertBuffer = (byte[])lParams[2];

                return lResult;
            }
            else
            {
                return CertificateCallback(aCertIdentifier, aCertType, out aCertBuffer);
            }
        }

        bool CertificateCallback(
            byte[] aCertIdentifier,
            MMM.Readers.Modules.RF.CertType aCertType,
            out byte[] aCertBuffer
        )
        {
            bool lSuccess = false;
            OpenFileDialog fileSelector = new OpenFileDialog();
            aCertBuffer = null;

            //aCertType determines what data is held in aCertIdentifier
            //switch (aCertType)
            //{
            //    case MMM.Readers.Modules.RF.CertType.CT_CERTIFICATE_REVOCATION_LIST:
            //        //ASN.1 DER Encoded Issuer and Serial Number
            //        break;
            //    case MMM.Readers.Modules.RF.CertType.CT_COUNTRY_SIGNER_CERT:
            //        //ASN.1 DER Encoded Authority Key Identifier
            //        break;
            //    case MMM.Readers.Modules.RF.CertType.CT_DOC_SIGNER_CERT:
            //        //ASN.1 DER Encoded SignerIdentifier
            //        break;
            //    case MMM.Readers.Modules.RF.CertType.CT_CVCA_CERT:
            //        //Country Verifier Certificate Authority Reference (CV CAR) ascii string
            //    case MMM.Readers.Modules.RF.CertType.CT_DV_CERT:
            //        //Document Verifier Certificate Authority Reference (DV CAR) ascii string
            //    case MMM.Readers.Modules.RF.CertType.CT_IS_CERT:
            //        //Insepction System Certificate Authority Reference (IS CAR) ascii string
            //    case MMM.Readers.Modules.RF.CertType.CT_AT_CERT:
            //        //Authentication Terminal Certificate Authority Reference (AT CAR) ascii string
            //    case MMM.Readers.Modules.RF.CertType.CT_IS_PRIVATE_KEY:
            //        //Inspection System Certificate Holder Reference (IS CHR) ascii string
            //        break;
            //    case MMM.Readers.Modules.RF.CertType.CT_DOC_SIGNER_CERT_DGC:
            //        //KID from the CBOR Web Token used to lookup the DSC.  KID is the first
            //        //8 bytes of the sha256 hash of the certificate.
            //        break;
            //    case MMM.Readers.Modules.RF.CertType.CT_DOC_SIGNER_CERT_2D_DOC:
            //        //4 character CA certificate identifer followed by the 4 character DSC certificate identifier.
            //        //Ex. "FR050001"
            //        break;
            //    case MMM.Readers.Modules.RF.CertType.CT_DOC_SIGNER_CERT_VDSNE:
            //        //Ex. "DE01FFAFF" Signer Country "DE", Signer Id "01", Certificate Reference "FFAFF"
            //        break;

            //}

            fileSelector.Title = "Open external certificate: " + aCertType.ToString();
            fileSelector.InitialDirectory = "c:\\certs\\";
            fileSelector.Filter = "Certs and keys|*.cer;*.der;*.cvcert;*.pkcs8;*.bin|All files (*.*)|*.*";
            fileSelector.FilterIndex = 1;
            fileSelector.RestoreDirectory = true;

            if (fileSelector.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    System.IO.Stream fs = null;
                    if ((fs = fileSelector.OpenFile()) != null)
                    {
                        aCertBuffer = new byte[fs.Length];
                        fs.Read(aCertBuffer, 0, aCertBuffer.Length);
                        fs.Close();
                        lSuccess = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: Could not read file from disk. Original error: " + ex.Message);
                }
            }

            return lSuccess;
        }

        //		bool SignRequestCallbackThreadHelper(
        //			byte[] aBufferToSign,
        //			byte[] aCertificateBuffer,
        //			MMM.Readers.Modules.RF.CertType aCertType,
        //			out byte[] aSignature
        //		)
        //		{
        //			if (_threadHelperControl.InvokeRequired)
        //			{
        //				aSignature = null;
        //				object[] lParams = new object[] 
        //				{ 
        //					aBufferToSign, 
        //					aCertificateBuffer, 
        //					aCertType, 
        //					aSignature 
        //				};
        //				bool lResult = (bool)_threadHelperControl.Invoke(
        //					new MMM.Readers.FullPage.SignRequestDelegate(SignRequestCallback),
        //					lParams
        //					);
        //
        //				aSignature = (byte[])lParams[3];
        //				return lResult;
        //			}
        //			else
        //			{
        //				return SignRequestCallback(
        //					aBufferToSign,
        //					aCertificateBuffer,
        //					aCertType,
        //					out aSignature
        //					);
        //			}
        //		}
        //
        //		bool SignRequestCallback(        
        //			byte[] aBufferToSign,        
        //			byte[] aCertificateBuffer,
        //			MMM.Readers.Modules.RF.CertType aCertType,
        //			out byte[] aSignature
        //		)
        //		{
        //			bool lSuccess = false;
        //			aSignature = null;
        //
        //			MessageBox.Show(
        //				"SignRequestCallback Type: " + aCertType.ToString() +
        //				" Cert Buffer Len: " + System.Convert.ToString(aCertificateBuffer.Length),
        //				"Information",
        //				MessageBoxButtons.OK,
        //				MessageBoxIcon.Information,
        //				MessageBoxDefaultButton.Button1
        //				);
        //
        //			//-Decode aCertificateBuffer
        //			//-Read certificate reference
        //			//-Sign aBufferToSign with relevant key
        //			//-Fill aSignature with the signature bytes
        //			//-Return success
        //
        //			return lSuccess;
        //		}

        void LogDataItem(MMM.Readers.FullPage.DataType aDataType, object aData)
        {
            if (aDataType == MMM.Readers.FullPage.DataType.CD_SWIPE_MSR_DATA)
            {
                MMM.Readers.Modules.Swipe.MsrData msrData =
                    (MMM.Readers.Modules.Swipe.MsrData)aData;

                LogDataItem("MSR_TRACK_1", msrData.Track1);
                LogDataItem("MSR_TRACK_2", msrData.Track2);
                LogDataItem("MSR_TRACK_3", msrData.Track3);
            }
            else if (aDataType == MMM.Readers.FullPage.DataType.CD_AAMVA_DATA)
            {
                MMM.Readers.AAMVAData aamvaData = (MMM.Readers.AAMVAData)aData;

                LogDataItem("AAMVA_FULL_NAME", aamvaData.Parsed.FullName);
                LogDataItem("AAMVA_LICENCE_NUMBER", aamvaData.Parsed.LicenceNumber);
            }
            else if (aDataType > MMM.Readers.FullPage.DataType.CD_PLUGIN)
            {
                // Here is a generic example of getting data out of a plugin
                MMM.Readers.FullPage.PluginData pluginData =
                    (MMM.Readers.FullPage.PluginData)aData;

                //richTextBoxCodeline.Text = pluginData.puData;
                ListViewItem thisItem = dataFileList.Items.Add(pluginData.puDataFormat.ToString());

                string lInfo =
                    pluginData.puFeatureName + " " + pluginData.puFieldName + ": ";
                if (pluginData.puData is string)
                    LogDataItem(
                        aDataType.ToString(),
                        lInfo + (string)pluginData.puData
                    );
                else if (pluginData.puData is byte[])
                    LogDataItem(
                        aDataType.ToString(),
                        lInfo + ((byte[])pluginData.puData).Length + " bytes"
                    );
                else
                    LogDataItem(aDataType.ToString(), lInfo + aData);
            }
            else if (aDataType == MMM.Readers.FullPage.DataType.CD_DATA_CAPTURE_LITE)
            {
                MMM.Readers.LiteDataCapture lLiteDataCapture = (MMM.Readers.LiteDataCapture)aData;
                LogDataItem(aDataType.ToString(), aData);
            }
            else if (aDataType == MMM.Readers.FullPage.DataType.CD_TEXT_DATA_EXTRACTED)
            {
                MMM.Readers.TextDataExtracted lTextDataExtracted = (MMM.Readers.TextDataExtracted)aData;
                LogDataItem(aDataType.ToString(), aData);
            }
            else if (aDataType == MMM.Readers.FullPage.DataType.CD_DETECT_PROGRESS)
            {
                String name;

                MMM.Readers.FullPage.ReaderDocumentDetection lDocumentDetect = (MMM.Readers.FullPage.ReaderDocumentDetection)aData;
                MMM.Readers.FullPage.ReaderDocumentDetectionState lState = lDocumentDetect.state;

                name = lState.ToString();

                if (prDetectState != lState)
                {
                    prDetectState = lState;
                    LogDataItem(aDataType.ToString(), name);
                }
                else
                {
                    if (prDetectStateCounter > 6)
                    {
                        LogDataItem(aDataType.ToString(), name);
                        prDetectStateCounter = 0;
                    }
                    prDetectStateCounter++;
                }
            }
            else
            {
                LogDataItem(aDataType.ToString(), aData);
            }
        }
        void LogDataItem(string aDataType, object aData)
        {
            System.TimeSpan duration = (System.DateTime.UtcNow - prDocStartTime);
            float dataItemTime = duration.Ticks / System.TimeSpan.TicksPerSecond;
            ListViewItem thisItem = TimingsList.Items.Add(dataItemTime.ToString() + "s");
            thisItem.SubItems.Add(aDataType);
            thisItem.SubItems.Add("");

            if (aData != null)
            {
                if (aData is string || aData is int)
                {
                    thisItem.SubItems.Add(aData.ToString());
                }
                else
                {
                    thisItem.SubItems.Add(aData.GetType().ToString());
                }
            }
        }

        void LogEvent(MMM.Readers.FullPage.EventCode aEventType)
        {
            ListViewItem thisItem = TimingsList.Items.Add(System.DateTime.UtcNow.ToLongTimeString());
            thisItem.SubItems.Add(aEventType.ToString());
            if (aEventType == MMM.Readers.FullPage.EventCode.READER_STATE_CHANGED)
            {
                thisItem.SubItems.Add("");
                thisItem.SubItems.Add(MMM.Readers.FullPage.Reader.GetState().ToString());
            }
        }

        void LogError(MMM.Readers.ErrorCode aErrorCode, string aErrorMessage)
        {
            ListViewItem thisItem = TimingsList.Items.Add(System.DateTime.UtcNow.ToLongTimeString());
            thisItem.SubItems.Add(aErrorCode.ToString());
            thisItem.SubItems.Add("");
            thisItem.SubItems.Add(aErrorMessage);
        }

        void LogWarning(MMM.Readers.WarningCode aWarningCode, string aWarningMessage)
        {
            ListViewItem thisItem = TimingsList.Items.Add(System.DateTime.UtcNow.ToLongTimeString());
            thisItem.SubItems.Add(aWarningCode.ToString());
            thisItem.SubItems.Add("");
            thisItem.SubItems.Add(aWarningMessage);
        }

        protected System.DateTime prDocStartTime = System.DateTime.UtcNow;

        private void fileExit_Click(object sender, System.EventArgs e)
        {
            Close();
        }

        private void MainForm_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                MMM.Readers.FullPage.Reader.Shutdown();
            }
            catch (System.DllNotFoundException except)
            {
                // only happens in the case where you started without MMMReaderHighLevelAPI.dll in the search path
            }
        }

        private void MainForm_Load(object sender, System.EventArgs e)
        {
            // we wont actually do the initialisation in load so that the window opens before we do it, as it can take a while.
            timer1.Start();
        }


        bool PasswordCorrectionCallback(ref MMM.Readers.Modules.RF.RFAccessControlPasswords aPasswordsInOut,
                MMM.Readers.Modules.RF.AllowedPasswordMethods aAllowedPasswordMethods,
                ref MMM.Readers.Modules.RF.AccessControlPasswordMethod aPasswordMethodOut,
               ref bool aChipRemovedFromFieldOut)
        {
            bool result = false;
            FormBACKeyCorrection lForm = new FormBACKeyCorrection();
            if (aPasswordMethodOut == MMM.Readers.Modules.RF.AccessControlPasswordMethod.PASSWORD_MRZ)
            {
                String Line1 = "", Line2 = "", Line3 = "";

                // look for "\r" as line delimiters, max3 lines
                int lastEndPoint = 0, endPoint = aPasswordsInOut.puFullMRZ.IndexOf('\r');
                if (endPoint > 0)
                {
                    Line1 = aPasswordsInOut.puFullMRZ.Substring(0, endPoint);
                    if (aPasswordsInOut.puFullMRZ.Length > endPoint)
                    {
                        lastEndPoint = endPoint + 1;
                        endPoint = aPasswordsInOut.puFullMRZ.IndexOf('\r', lastEndPoint);
                        if (endPoint > 0)
                        {
                            Line2 = aPasswordsInOut.puFullMRZ.Substring(lastEndPoint, endPoint - lastEndPoint);
                            if (aPasswordsInOut.puFullMRZ.Length > endPoint)
                            {
                                lastEndPoint = endPoint + 1;
                                endPoint = aPasswordsInOut.puFullMRZ.IndexOf('\r', lastEndPoint);
                                if (endPoint > 0)
                                {
                                    Line3 = aPasswordsInOut.puFullMRZ.Substring(lastEndPoint, endPoint - lastEndPoint);
                                }
                                else
                                {
                                    Line3 = aPasswordsInOut.puFullMRZ.Substring(lastEndPoint);
                                }
                            }
                        }
                    }
                }

                lForm.SetCodelines(Line1, Line2, Line3);
                if (lForm.ShowDialog() == DialogResult.OK)
                {
                    aPasswordsInOut.puFullMRZ = lForm.GetCodelineWithReturns();
                    result = true;
                }
            }
            else if (aPasswordMethodOut == MMM.Readers.Modules.RF.AccessControlPasswordMethod.PASSWORD_CAN)
            {
                lForm.SetCAN(aPasswordsInOut.puCardAccessNumber);
                if (lForm.ShowDialog() == DialogResult.OK)
                {
                    aPasswordsInOut.puFullMRZ = lForm.GetCAN();
                    result = true;
                }
            }

            return result;
        }

        bool PasswordCorrectionCallbackThreadHelper(ref MMM.Readers.Modules.RF.RFAccessControlPasswords aPasswordsInOut,
                MMM.Readers.Modules.RF.AllowedPasswordMethods aAllowedPasswordMethods,
                ref MMM.Readers.Modules.RF.AccessControlPasswordMethod aPasswordMethodOut,
               ref bool aChipRemovedFromFieldOut
            )
        {
            bool lResult = false;
            if (_threadHelperControl.InvokeRequired)
            {
                object[] lParams = new object[]
                {
                    aPasswordsInOut, aAllowedPasswordMethods, aPasswordMethodOut, aChipRemovedFromFieldOut
                };

                lResult = (bool)_threadHelperControl.Invoke(
                    new MMM.Readers.FullPage.RFPasswordDelegate(PasswordCorrectionCallback),
                    lParams
                );

                aPasswordsInOut = (MMM.Readers.Modules.RF.RFAccessControlPasswords)lParams[0];
                aPasswordMethodOut = (MMM.Readers.Modules.RF.AccessControlPasswordMethod)lParams[2];
                aChipRemovedFromFieldOut = (bool)lParams[3];
            }
            else
            {
                lResult = PasswordCorrectionCallback(ref aPasswordsInOut, aAllowedPasswordMethods, ref aPasswordMethodOut, ref aChipRemovedFromFieldOut);
            }
            return lResult;
        }


        private void InitialiseTimer(object sender, System.EventArgs e)
        {
            timer1.Stop();

            try
            {
                MMM.Readers.FullPage.Reader.EnableLogging(
                    true,
                    1,
                    -1,
                    "HLNonBlockingExample.Net.log"
                );

                UpdateState(MMM.Readers.FullPage.ReaderState.READER_NOT_INITIALISED);
                prDocStartTime = System.DateTime.UtcNow;

                // Thread helper delegates are used to avoid thread-safety issues, particularly 
                // with .NET framework 2.0				
                MMM.Readers.ErrorCode lResult = MMM.Readers.ErrorCode.NO_ERROR_OCCURRED;

                Microsoft.Win32.SystemEvents.PowerModeChanged += new Microsoft.Win32.PowerModeChangedEventHandler(OnPowerModeChanged);

                lResult = MMM.Readers.FullPage.Reader.Initialise(
                    new MMM.Readers.FullPage.DataDelegate(DataCallbackThreadHelper),
                    new MMM.Readers.FullPage.EventDelegate(EventCallbackThreadHelper),
                    new MMM.Readers.ErrorDelegate(ErrorCallbackThreadHelper),
                    new MMM.Readers.FullPage.CertificateDelegate(CertificateCallbackThreadHelper),
                    true,
                    false
                );

                if (lResult != MMM.Readers.ErrorCode.NO_ERROR_OCCURRED)
                {
                    MessageBox.Show(
                        "Initialise failed - " + lResult.ToString(),
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error,
                        MessageBoxDefaultButton.Button1
                        );
                }
                MMM.Readers.FullPage.Reader.SetWarningCallback(new MMM.Readers.WarningDelegate(WarningCallbackThreadHelper));

                MMM.Readers.FullPage.ReaderSettings settings;
                MMM.Readers.ErrorCode errorCode = MMM.Readers.FullPage.Reader.GetSettings(
                    out settings
                );

                //if (errorCode == MMM.Readers.ErrorCode.NO_ERROR_OCCURRED)
                //{
                if ((settings.puDataToSend.send & MMM.Readers.FullPage.DataSendSet.Flags.SMARTCARD) != 0)
                    MMM.Readers.FullPage.Reader.SetRFPasswordCallback(new MMM.Readers.FullPage.RFPasswordDelegate(PasswordCorrectionCallbackThreadHelper));
                //}

                //			//Example of how to set the signrequest callback
                //			MMM.Readers.FullPage.Reader.SetSignRequestCallback(
                //				SignRequestCallbackThreadHelper
                //			);
            }
            catch (System.DllNotFoundException except)
            {
                MessageBox.Show(
                    except.Message +
                    "\nEnsure the \"working directory\" of the application is set to the " +
                    "Page Reader\\bin folder. When run within the IDE, set this through " +
                    "Properties -> Configuration Properties -> Debugging"
                );
            }
        }

        private void menuItem6_Click(object sender, System.EventArgs e)
        {
            MMM.Readers.FullPage.Reader.SetState(
                MMM.Readers.FullPage.ReaderState.READER_ENABLED,
                true
            );
            UpdateState(MMM.Readers.FullPage.ReaderState.READER_ENABLED);
        }

        private void menuItem7_Click(object sender, System.EventArgs e)
        {
            MMM.Readers.FullPage.Reader.SetState(
                MMM.Readers.FullPage.ReaderState.READER_DISABLED,
                true
                );
            UpdateState(MMM.Readers.FullPage.ReaderState.READER_DISABLED);
        }

        private void menuItem8_Click(object sender, System.EventArgs e)
        {
            MMM.Readers.FullPage.Reader.SetState(
                MMM.Readers.FullPage.ReaderState.READER_ASLEEP,
                true
                );
            UpdateState(MMM.Readers.FullPage.ReaderState.READER_ASLEEP);
        }

        private void menuItem9_Click(object sender, System.EventArgs e)
        {
            MMM.Readers.FullPage.Reader.SetState(
                MMM.Readers.FullPage.ReaderState.READER_SUSPENDED,
                true
                );
            UpdateState(MMM.Readers.FullPage.ReaderState.READER_SUSPENDED);
        }

        private MMM.Readers.FullPage.ReaderState prPreviousState = MMM.Readers.FullPage.ReaderState.READER_ENABLED;
        private void OnPowerModeChanged(object sender, Microsoft.Win32.PowerModeChangedEventArgs e)
        {
            switch (e.Mode)
            {
                case Microsoft.Win32.PowerModes.Resume:
                    // delay before starting up as the USB subsystem seems to take a while to startup.
                    // If you don't delay, things will recover via the error recovery system, but you'll
                    // get some "access denied" errors from USB devices until it is fully started.
                    System.Threading.Thread.Sleep(5000);
                    MMM.Readers.FullPage.Reader.SetState(prPreviousState, true);
                    UpdateState(prPreviousState);
                    break;

                case Microsoft.Win32.PowerModes.Suspend:
                    {
                        // signal that we want to change state
                        MMM.Readers.FullPage.ReaderState lCurrentState
                             = MMM.Readers.FullPage.Reader.GetState();
                        prPreviousState = lCurrentState;

                        if ((lCurrentState != MMM.Readers.FullPage.ReaderState.READER_NOT_INITIALISED) &&
                            (lCurrentState != MMM.Readers.FullPage.ReaderState.READER_ERRORED) &&
                            (lCurrentState != MMM.Readers.FullPage.ReaderState.READER_TERMINATED) &&
                            (lCurrentState != MMM.Readers.FullPage.ReaderState.READER_SUSPENDED))
                        {
                            MMM.Readers.FullPage.Reader.SetState(
                                MMM.Readers.FullPage.ReaderState.READER_SUSPENDED,
                                true
                                );

                            UpdateState(MMM.Readers.FullPage.ReaderState.READER_SUSPENDED);

                            // Wait for the state change to be applied
                            do
                            {
                                System.Threading.Thread.Sleep(10);
                                lCurrentState = MMM.Readers.FullPage.Reader.GetState();
                            }
                            while (lCurrentState == prPreviousState);
                        }
                    }
                    break;
            }
        }

        private void SettingsDataToSend_Click(Object aSender, EventArgs aEventArgs)
        {
            MMM.Readers.FullPage.ReaderState state = MMM.Readers.FullPage.Reader.GetState();
            if (state == MMM.Readers.FullPage.ReaderState.READER_NOT_INITIALISED ||
                state == MMM.Readers.FullPage.ReaderState.READER_ERRORED ||
                state == MMM.Readers.FullPage.ReaderState.READER_FATAL_ERRORED ||
                state == MMM.Readers.FullPage.ReaderState.READER_TERMINATED ||
                state == MMM.Readers.FullPage.ReaderState.READER_READING)
            {
                MessageBox.Show("Reader state unavailable for configuration change");
                return;
            }
            DataToSend lDataToSendDlg = new DataToSend();
            lDataToSendDlg.ShowDialog();
            if (lDataToSendDlg.result == true)
            {
                MMM.Readers.FullPage.ReaderSettings settings;
                MMM.Readers.ErrorCode errorCode = MMM.Readers.FullPage.Reader.GetSettings(
                    out settings
                );
                if ((settings.puDataToSend.send & MMM.Readers.FullPage.DataSendSet.Flags.SMARTCARD) != 0)
                    MMM.Readers.FullPage.Reader.SetRFPasswordCallback(new MMM.Readers.FullPage.RFPasswordDelegate(PasswordCorrectionCallbackThreadHelper));

            }
        }

        private void SettingsSave_Click(Object aSender, EventArgs aEventArgs)
        {
            MMM.Readers.FullPage.ReaderState state = MMM.Readers.FullPage.Reader.GetState();
            if (state == MMM.Readers.FullPage.ReaderState.READER_NOT_INITIALISED ||
                state == MMM.Readers.FullPage.ReaderState.READER_ERRORED ||
                state == MMM.Readers.FullPage.ReaderState.READER_FATAL_ERRORED ||
                state == MMM.Readers.FullPage.ReaderState.READER_TERMINATED ||
                state == MMM.Readers.FullPage.ReaderState.READER_READING)
            {
                MessageBox.Show("Reader state unavailable for configuration change");
                return;
            }
            MMM.Readers.FullPage.Reader.SaveSettings();
        }

        private void WriteSettingsTextfile_Click(Object aSender, EventArgs aEventArgs)
        {
            MMM.Readers.FullPage.ReaderSettings lSettings;
            MMM.Readers.ErrorCode lErrorCode =
                MMM.Readers.FullPage.Reader.GetSettings(out lSettings);

            string lPath = ".\\settings_data.txt";

            if (lErrorCode == MMM.Readers.ErrorCode.NO_ERROR_OCCURRED)
            {
                lErrorCode = MMM.Readers.FullPage.Reader.WriteTextfileSettings(lSettings, ref lPath);
                if (lErrorCode == MMM.Readers.ErrorCode.NO_ERROR_OCCURRED)
                {
                }
            }
        }

        private void DisplayUHFTagID(MMM.Readers.FullPage.UHFTagIDData aData)
        {
            ManufacturerIDValue.Text = aData.puManufacturerID.ToString();
            MaskDesignerIDValue.Text = aData.puMaskDesignerID.ToString();
            ModelNumberValue.Text = aData.puModelNumber.ToString();

            String lSerialNum = "";
            foreach (Byte lByte in aData.puSerialNumber)
            {
                if (lSerialNum.Length != 0)
                    lSerialNum += "-";
                lSerialNum += lByte.ToString("X4");
            }
            SerialNumberValue.Text = lSerialNum;
        }

        private void LoggingOff_Click(object sender, EventArgs e)
        {
            SetLoggingLevel(0);
        }

        private void LoggingErrorsOnly_Click(object sender, EventArgs e)
        {
            SetLoggingLevel(1);
        }

        private void LoggingLowDetail_Click(object sender, EventArgs e)
        {
            SetLoggingLevel(2);
        }

        private void LoggingMediumDetail_Click(object sender, EventArgs e)
        {
            SetLoggingLevel(3);
        }

        private void LoggingHighDetail_Click(object sender, EventArgs e)
        {
            SetLoggingLevel(4);
        }

        private void LoggingHighestDetail_Click(object sender, EventArgs e)
        {
            SetLoggingLevel(5);
        }

        private void SetLoggingLevel(int aLogLevel)
        {
            MMM.Readers.FullPage.ReaderSettings lSettings;
            if (MMM.Readers.FullPage.Reader.GetSettings(out lSettings) == MMM.Readers.ErrorCode.NO_ERROR_OCCURRED)
                MMM.Readers.FullPage.Reader.EnableLogging((aLogLevel > 0 ? true : false), aLogLevel, (int)lSettings.puLoggingSettings.logMask, "HLNonBlockingExample.Net.log");
        }

    }
}
