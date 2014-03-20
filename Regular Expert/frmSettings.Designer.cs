namespace RegExpert
{
    partial class frmSettings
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

            this.grpColours = new System.Windows.Forms.GroupBox();
            this.btnSetTextColour = new System.Windows.Forms.Button();
            this.txtTextColour = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSetForeColour = new System.Windows.Forms.Button();
            this.txtForeColour = new System.Windows.Forms.TextBox();
            this.lblForeColour = new System.Windows.Forms.Label();
            this.colourPicker = new System.Windows.Forms.ColorDialog();
            this.grpColours.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpColours
            // 
            this.grpColours.Controls.Add(this.btnSetTextColour);
            this.grpColours.Controls.Add(this.txtTextColour);
            this.grpColours.Controls.Add(this.label1);
            this.grpColours.Controls.Add(this.btnSetForeColour);
            this.grpColours.Controls.Add(this.txtForeColour);
            this.grpColours.Controls.Add(this.lblForeColour);
            this.grpColours.Location = new System.Drawing.Point(12, 12);
            this.grpColours.Name = "grpColours";
            this.grpColours.Size = new System.Drawing.Size(359, 82);
            this.grpColours.TabIndex = 0;
            this.grpColours.TabStop = false;
            this.grpColours.Text = "Colours";
            // 
            // btnSetTextColour
            // 
            this.btnSetTextColour.Location = new System.Drawing.Point(276, 49);
            this.btnSetTextColour.Name = "btnSetTextColour";
            this.btnSetTextColour.Size = new System.Drawing.Size(77, 23);
            this.btnSetTextColour.TabIndex = 5;
            this.btnSetTextColour.Text = "Pick...";
            this.btnSetTextColour.UseVisualStyleBackColor = true;
            this.btnSetTextColour.Click += new System.EventHandler(this.btnSetTextColour_Click);
            // 
            // txtTextColour
            // 
            this.txtTextColour.Enabled = false;
            this.txtTextColour.Location = new System.Drawing.Point(75, 51);
            this.txtTextColour.Name = "txtTextColour";
            this.txtTextColour.Size = new System.Drawing.Size(195, 20);
            this.txtTextColour.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(38, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Text:";
            // 
            // btnSetForeColour
            // 
            this.btnSetForeColour.Location = new System.Drawing.Point(276, 20);
            this.btnSetForeColour.Name = "btnSetForeColour";
            this.btnSetForeColour.Size = new System.Drawing.Size(77, 23);
            this.btnSetForeColour.TabIndex = 2;
            this.btnSetForeColour.Text = "Pick...";
            this.btnSetForeColour.UseVisualStyleBackColor = true;
            this.btnSetForeColour.Click += new System.EventHandler(this.btnSetForeColour_Click);
            // 
            // txtForeColour
            // 
            this.txtForeColour.Enabled = false;
            this.txtForeColour.Location = new System.Drawing.Point(75, 22);
            this.txtForeColour.Name = "txtForeColour";
            this.txtForeColour.Size = new System.Drawing.Size(195, 20);
            this.txtForeColour.TabIndex = 1;
            // 
            // lblForeColour
            // 
            this.lblForeColour.AutoSize = true;
            this.lblForeColour.Location = new System.Drawing.Point(18, 25);
            this.lblForeColour.Name = "lblForeColour";
            this.lblForeColour.Size = new System.Drawing.Size(51, 13);
            this.lblForeColour.TabIndex = 0;
            this.lblForeColour.Text = "Highlight:";
            // 
            // frmSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(383, 108);
            this.Controls.Add(this.grpColours);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;

            this.Name = "frmSettings";
            this.Text = "Settings";
            this.TopMost = true;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmSettings_FormClosing);
            this.grpColours.ResumeLayout(false);
            this.grpColours.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpColours;
        private System.Windows.Forms.Button btnSetForeColour;
        private System.Windows.Forms.TextBox txtForeColour;
        private System.Windows.Forms.Label lblForeColour;
        private System.Windows.Forms.Button btnSetTextColour;
        private System.Windows.Forms.TextBox txtTextColour;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ColorDialog colourPicker;
    }
}