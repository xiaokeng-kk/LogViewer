namespace LogViewer
{
    partial class LogViewerForm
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
            this.btnApplyFilter = new System.Windows.Forms.Button();
            this.textFilter = new System.Windows.Forms.TextBox();
            this.comboLevel = new System.Windows.Forms.ComboBox();
            this.listBoxLogs = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // btnApplyFilter
            // 
            this.btnApplyFilter.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnApplyFilter.Location = new System.Drawing.Point(0, 0);
            this.btnApplyFilter.Name = "btnApplyFilter";
            this.btnApplyFilter.Size = new System.Drawing.Size(75, 956);
            this.btnApplyFilter.TabIndex = 0;
            this.btnApplyFilter.Text = "Filter";
            this.btnApplyFilter.UseVisualStyleBackColor = true;
            this.btnApplyFilter.Click += new System.EventHandler(this.btnApplyFilter_Click_1);
            // 
            // textFilter
            // 
            this.textFilter.Dock = System.Windows.Forms.DockStyle.Left;
            this.textFilter.Location = new System.Drawing.Point(75, 0);
            this.textFilter.Name = "textFilter";
            this.textFilter.Size = new System.Drawing.Size(100, 25);
            this.textFilter.TabIndex = 1;
            // 
            // comboLevel
            // 
            this.comboLevel.Dock = System.Windows.Forms.DockStyle.Left;
            this.comboLevel.FormattingEnabled = true;
            this.comboLevel.Location = new System.Drawing.Point(175, 0);
            this.comboLevel.Name = "comboLevel";
            this.comboLevel.Size = new System.Drawing.Size(121, 23);
            this.comboLevel.TabIndex = 2;
            // 
            // listBoxLogs
            // 
            this.listBoxLogs.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.listBoxLogs.FormattingEnabled = true;
            this.listBoxLogs.ItemHeight = 15;
            this.listBoxLogs.Location = new System.Drawing.Point(296, 7);
            this.listBoxLogs.Name = "listBoxLogs";
            this.listBoxLogs.Size = new System.Drawing.Size(936, 949);
            this.listBoxLogs.TabIndex = 3;
            this.listBoxLogs.SelectedIndexChanged += new System.EventHandler(this.listBoxLogs_SelectedIndexChanged);
            // 
            // LogViewerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1232, 956);
            this.ControlBox = false;
            this.Controls.Add(this.listBoxLogs);
            this.Controls.Add(this.comboLevel);
            this.Controls.Add(this.textFilter);
            this.Controls.Add(this.btnApplyFilter);
            this.Name = "LogViewerForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.LogViewerForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnApplyFilter;
        private System.Windows.Forms.TextBox textFilter;
        private System.Windows.Forms.ComboBox comboLevel;
        private System.Windows.Forms.ListBox listBoxLogs;
    }
}