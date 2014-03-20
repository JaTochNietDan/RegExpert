namespace RegExpert
{
    partial class frmMain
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

            this.txtRegex = new System.Windows.Forms.TextBox();
            this.tabCtrlMain = new System.Windows.Forms.TabControl();
            this.tabFind = new System.Windows.Forms.TabPage();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.treeMatches = new System.Windows.Forms.TreeView();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnSettings = new System.Windows.Forms.ToolStripButton();
            this.btnRegexReference = new System.Windows.Forms.ToolStripButton();
            this.rtbTest = new RegExpert.RegexBox();
            this.tabCtrlMain.SuspendLayout();
            this.tabFind.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtRegex
            // 
            this.txtRegex.BackColor = System.Drawing.SystemColors.Window;
            this.txtRegex.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtRegex.Location = new System.Drawing.Point(3, 3);
            this.txtRegex.Margin = new System.Windows.Forms.Padding(10, 3, 10, 3);
            this.txtRegex.Name = "txtRegex";
            this.txtRegex.Size = new System.Drawing.Size(608, 20);
            this.txtRegex.TabIndex = 0;
            this.txtRegex.TextChanged += new System.EventHandler(this.txtRegex_TextChanged);
            // 
            // tabCtrlMain
            // 
            this.tabCtrlMain.Controls.Add(this.tabFind);
            this.tabCtrlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabCtrlMain.Location = new System.Drawing.Point(0, 25);
            this.tabCtrlMain.Name = "tabCtrlMain";
            this.tabCtrlMain.SelectedIndex = 0;
            this.tabCtrlMain.Size = new System.Drawing.Size(622, 322);
            this.tabCtrlMain.TabIndex = 3;
            // 
            // tabFind
            // 
            this.tabFind.Controls.Add(this.txtRegex);
            this.tabFind.Controls.Add(this.splitContainer1);
            this.tabFind.Location = new System.Drawing.Point(4, 22);
            this.tabFind.Name = "tabFind";
            this.tabFind.Padding = new System.Windows.Forms.Padding(3);
            this.tabFind.Size = new System.Drawing.Size(614, 296);
            this.tabFind.TabIndex = 0;
            this.tabFind.Text = "Find";
            this.tabFind.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.Location = new System.Drawing.Point(3, 29);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.rtbTest);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.treeMatches);
            this.splitContainer1.Size = new System.Drawing.Size(608, 264);
            this.splitContainer1.SplitterDistance = 451;
            this.splitContainer1.TabIndex = 3;
            // 
            // treeMatches
            // 
            this.treeMatches.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeMatches.Location = new System.Drawing.Point(0, 0);
            this.treeMatches.Name = "treeMatches";
            this.treeMatches.Size = new System.Drawing.Size(153, 264);
            this.treeMatches.TabIndex = 0;
            this.treeMatches.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeMatches_AfterSelect);
            // 
            // toolStrip1
            // 
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnSettings,
            this.btnRegexReference});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.toolStrip1.Size = new System.Drawing.Size(622, 25);
            this.toolStrip1.TabIndex = 4;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // btnSettings
            // 
            this.btnSettings.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;

            this.btnSettings.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(23, 22);
            this.btnSettings.Text = "Settings";
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // btnRegexReference
            // 
            this.btnRegexReference.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;

            this.btnRegexReference.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnRegexReference.Name = "btnRegexReference";
            this.btnRegexReference.Size = new System.Drawing.Size(23, 22);
            this.btnRegexReference.Text = "Regular Expression Reference";
            this.btnRegexReference.Click += new System.EventHandler(this.btnRegexReference_Click);
            // 
            // rtbTest
            // 
            this.rtbTest.BackColor = System.Drawing.SystemColors.Window;
            this.rtbTest.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbTest.HideSelection = false;
            this.rtbTest.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rtbTest.Location = new System.Drawing.Point(0, 0);
            this.rtbTest.Margin = new System.Windows.Forms.Padding(10);
            this.rtbTest.Name = "rtbTest";
            this.rtbTest.Size = new System.Drawing.Size(451, 264);
            this.rtbTest.TabIndex = 1;
            this.rtbTest.Text = "";
            this.rtbTest.KeyUp += new System.Windows.Forms.KeyEventHandler(this.rtbTest_KeyUp);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(622, 347);
            this.Controls.Add(this.tabCtrlMain);
            this.Controls.Add(this.toolStrip1);
            this.DoubleBuffered = true;

            this.Name = "frmMain";
            this.Text = "RegExpert";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.ResizeBegin += new System.EventHandler(this.frmMain_ResizeBegin);
            this.ResizeEnd += new System.EventHandler(this.frmMain_ResizeEnd);
            this.tabCtrlMain.ResumeLayout(false);
            this.tabFind.ResumeLayout(false);
            this.tabFind.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtRegex;
        private System.Windows.Forms.TabControl tabCtrlMain;
        private System.Windows.Forms.TabPage tabFind;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private RegexBox rtbTest;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnSettings;
        private System.Windows.Forms.TreeView treeMatches;
        private System.Windows.Forms.ToolStripButton btnRegexReference;
    }
}

