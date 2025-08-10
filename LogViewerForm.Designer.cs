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
            this.comboLevel = new System.Windows.Forms.ComboBox();
            this.listBoxLogs = new System.Windows.Forms.ListBox();
            this.flowLayoutPanelView = new System.Windows.Forms.FlowLayoutPanel();
            this.tableLayoutPanelButton = new System.Windows.Forms.TableLayoutPanel();
            this.textFilter = new System.Windows.Forms.TextBox();
            this.tableLayoutPanelTop = new System.Windows.Forms.TableLayoutPanel();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.flowLayoutPanelView.SuspendLayout();
            this.tableLayoutPanelButton.SuspendLayout();
            this.tableLayoutPanelTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnApplyFilter
            // 
            this.btnApplyFilter.Location = new System.Drawing.Point(109, 3);
            this.btnApplyFilter.Name = "btnApplyFilter";
            this.btnApplyFilter.Size = new System.Drawing.Size(121, 31);
            this.btnApplyFilter.TabIndex = 0;
            this.btnApplyFilter.Text = "Filter";
            this.btnApplyFilter.UseVisualStyleBackColor = true;
            this.btnApplyFilter.Click += new System.EventHandler(this.btnApplyFilter_Click_1);
            // 
            // comboLevel
            // 
            this.comboLevel.FormattingEnabled = true;
            this.comboLevel.Location = new System.Drawing.Point(109, 40);
            this.comboLevel.Name = "comboLevel";
            this.comboLevel.Size = new System.Drawing.Size(120, 23);
            this.comboLevel.TabIndex = 2;
            // 
            // listBoxLogs
            // 
            this.listBoxLogs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBoxLogs.FormattingEnabled = true;
            this.listBoxLogs.ItemHeight = 15;
            this.listBoxLogs.Location = new System.Drawing.Point(3, 3);
            this.listBoxLogs.MinimumSize = new System.Drawing.Size(500, 500);
            this.listBoxLogs.Name = "listBoxLogs";
            this.listBoxLogs.Size = new System.Drawing.Size(1296, 500);
            this.listBoxLogs.TabIndex = 3;
            this.listBoxLogs.SelectedIndexChanged += new System.EventHandler(this.listBoxLogs_SelectedIndexChanged);
            // 
            // flowLayoutPanelView
            // 
            this.flowLayoutPanelView.Controls.Add(this.listBoxLogs);
            this.flowLayoutPanelView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanelView.Location = new System.Drawing.Point(3, 3);
            this.flowLayoutPanelView.Name = "flowLayoutPanelView";
            this.flowLayoutPanelView.Size = new System.Drawing.Size(1824, 785);
            this.flowLayoutPanelView.TabIndex = 4;
            // 
            // tableLayoutPanelButton
            // 
            this.tableLayoutPanelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanelButton.ColumnCount = 2;
            this.tableLayoutPanelButton.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanelButton.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanelButton.Controls.Add(this.textBox1, 0, 0);
            this.tableLayoutPanelButton.Controls.Add(this.btnApplyFilter, 1, 0);
            this.tableLayoutPanelButton.Controls.Add(this.comboLevel, 1, 1);
            this.tableLayoutPanelButton.Controls.Add(this.textFilter, 1, 2);
            this.tableLayoutPanelButton.Location = new System.Drawing.Point(298, 794);
            this.tableLayoutPanelButton.Name = "tableLayoutPanelButton";
            this.tableLayoutPanelButton.RowCount = 3;
            this.tableLayoutPanelButton.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanelButton.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanelButton.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanelButton.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanelButton.Size = new System.Drawing.Size(1529, 102);
            this.tableLayoutPanelButton.TabIndex = 4;
            // 
            // textFilter
            // 
            this.textFilter.Location = new System.Drawing.Point(109, 69);
            this.textFilter.Name = "textFilter";
            this.textFilter.Size = new System.Drawing.Size(121, 25);
            this.textFilter.TabIndex = 1;
            this.textFilter.TextChanged += new System.EventHandler(this.textFilter_TextChanged);
            // 
            // tableLayoutPanelTop
            // 
            this.tableLayoutPanelTop.ColumnCount = 1;
            this.tableLayoutPanelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanelTop.Controls.Add(this.tableLayoutPanelButton, 0, 2);
            this.tableLayoutPanelTop.Controls.Add(this.flowLayoutPanelView, 0, 1);
            this.tableLayoutPanelTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelTop.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanelTop.Name = "tableLayoutPanelTop";
            this.tableLayoutPanelTop.RowCount = 3;
            this.tableLayoutPanelTop.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanelTop.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanelTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanelTop.Size = new System.Drawing.Size(1830, 1105);
            this.tableLayoutPanelTop.TabIndex = 5;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(3, 3);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 25);
            this.textBox1.TabIndex = 7;
            // 
            // LogViewerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1830, 1105);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanelTop);
            this.MinimumSize = new System.Drawing.Size(100, 100);
            this.Name = "LogViewerForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.LogViewerForm_Load);
            this.flowLayoutPanelView.ResumeLayout(false);
            this.tableLayoutPanelButton.ResumeLayout(false);
            this.tableLayoutPanelButton.PerformLayout();
            this.tableLayoutPanelTop.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ComboBox comboLevel;
        private System.Windows.Forms.Button btnApplyFilter;
        private System.Windows.Forms.ListBox listBoxLogs;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelView;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelButton;
        private System.Windows.Forms.TextBox textFilter;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelTop;
        private System.Windows.Forms.TextBox textBox1;
    }
}