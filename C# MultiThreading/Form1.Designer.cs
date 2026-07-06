namespace C__MultiThreading
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lbLogs = new ListBox();
            btnListMailTaks = new Button();
            dataGridView1 = new DataGridView();
            mailTaksBindingSource = new BindingSource(components);
            btnStartTask = new Button();
            btnStopTask = new Button();
            btnRunTask = new Button();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            TaskId = new DataGridViewTextBoxColumn();
            ProviderType = new DataGridViewTextBoxColumn();
            ısRunningDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            ısStartedDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            secondDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            nextRunningDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)mailTaksBindingSource).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lbLogs
            // 
            lbLogs.BackColor = SystemColors.ScrollBar;
            lbLogs.Dock = DockStyle.Bottom;
            lbLogs.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lbLogs.FormattingEnabled = true;
            lbLogs.ItemHeight = 15;
            lbLogs.Location = new Point(0, 617);
            lbLogs.Name = "lbLogs";
            lbLogs.Size = new Size(878, 199);
            lbLogs.TabIndex = 0;
            // 
            // btnListMailTaks
            // 
            btnListMailTaks.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnListMailTaks.Location = new Point(0, 0);
            btnListMailTaks.Name = "btnListMailTaks";
            btnListMailTaks.Size = new Size(874, 56);
            btnListMailTaks.TabIndex = 1;
            btnListMailTaks.Text = "List Mail Tasks";
            btnListMailTaks.UseVisualStyleBackColor = true;
            btnListMailTaks.Click += btnListMailTaks_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { TaskId, ProviderType, ısRunningDataGridViewCheckBoxColumn, ısStartedDataGridViewCheckBoxColumn, secondDataGridViewTextBoxColumn, nextRunningDataGridViewTextBoxColumn });
            dataGridView1.DataSource = mailTaksBindingSource;
            dataGridView1.Dock = DockStyle.Bottom;
            dataGridView1.Location = new Point(0, 467);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(878, 150);
            dataGridView1.TabIndex = 2;
            // 
            // mailTaksBindingSource
            // 
            mailTaksBindingSource.AllowNew = false;
            mailTaksBindingSource.DataSource = typeof(MailTaks);
            mailTaksBindingSource.CurrentItemChanged += mailTaksBindingSource_CurrentItemChanged;
            // 
            // btnStartTask
            // 
            btnStartTask.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnStartTask.Enabled = false;
            btnStartTask.Location = new Point(12, 13);
            btnStartTask.Name = "btnStartTask";
            btnStartTask.Size = new Size(75, 23);
            btnStartTask.TabIndex = 3;
            btnStartTask.Text = "Start";
            btnStartTask.UseVisualStyleBackColor = true;
            btnStartTask.Click += btnStartTask_Click;
            // 
            // btnStopTask
            // 
            btnStopTask.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnStopTask.Enabled = false;
            btnStopTask.Location = new Point(126, 13);
            btnStopTask.Name = "btnStopTask";
            btnStopTask.Size = new Size(75, 23);
            btnStopTask.TabIndex = 4;
            btnStopTask.Text = "Stop";
            btnStopTask.UseVisualStyleBackColor = true;
            btnStopTask.Click += btnStopTask_Click;
            // 
            // btnRunTask
            // 
            btnRunTask.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRunTask.Enabled = false;
            btnRunTask.Location = new Point(797, 13);
            btnRunTask.Name = "btnRunTask";
            btnRunTask.Size = new Size(75, 23);
            btnRunTask.TabIndex = 5;
            btnRunTask.Text = "Run";
            btnRunTask.UseVisualStyleBackColor = true;
            btnRunTask.Click += btnRunTask_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnStartTask);
            groupBox1.Controls.Add(btnRunTask);
            groupBox1.Controls.Add(btnStopTask);
            groupBox1.Dock = DockStyle.Bottom;
            groupBox1.Location = new Point(0, 423);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(878, 44);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.Dock = DockStyle.Bottom;
            groupBox2.Location = new Point(0, 370);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(878, 53);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            // 
            // TaskId
            // 
            TaskId.DataPropertyName = "TaskId";
            TaskId.HeaderText = "TaskId";
            TaskId.Name = "TaskId";
            TaskId.ReadOnly = true;
            // 
            // ProviderType
            // 
            ProviderType.DataPropertyName = "ProviderType";
            ProviderType.HeaderText = "ProviderType";
            ProviderType.Name = "ProviderType";
            // 
            // ısRunningDataGridViewCheckBoxColumn
            // 
            ısRunningDataGridViewCheckBoxColumn.DataPropertyName = "IsRunning";
            ısRunningDataGridViewCheckBoxColumn.HeaderText = "IsRunning";
            ısRunningDataGridViewCheckBoxColumn.Name = "ısRunningDataGridViewCheckBoxColumn";
            ısRunningDataGridViewCheckBoxColumn.ReadOnly = true;
            // 
            // ısStartedDataGridViewCheckBoxColumn
            // 
            ısStartedDataGridViewCheckBoxColumn.DataPropertyName = "IsStarted";
            ısStartedDataGridViewCheckBoxColumn.HeaderText = "IsStarted";
            ısStartedDataGridViewCheckBoxColumn.Name = "ısStartedDataGridViewCheckBoxColumn";
            ısStartedDataGridViewCheckBoxColumn.ReadOnly = true;
            // 
            // secondDataGridViewTextBoxColumn
            // 
            secondDataGridViewTextBoxColumn.DataPropertyName = "Second";
            secondDataGridViewTextBoxColumn.HeaderText = "Second";
            secondDataGridViewTextBoxColumn.Name = "secondDataGridViewTextBoxColumn";
            secondDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // nextRunningDataGridViewTextBoxColumn
            // 
            nextRunningDataGridViewTextBoxColumn.DataPropertyName = "NextRunning";
            nextRunningDataGridViewTextBoxColumn.HeaderText = "NextRunning";
            nextRunningDataGridViewTextBoxColumn.Name = "nextRunningDataGridViewTextBoxColumn";
            nextRunningDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(878, 816);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(dataGridView1);
            Controls.Add(btnListMailTaks);
            Controls.Add(lbLogs);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Main Courier App";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)mailTaksBindingSource).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ListBox lbLogs;
        private Button btnListMailTaks;
        private DataGridView dataGridView1;
        private BindingSource mailTaksBindingSource;
        private Button btnStartTask;
        private Button btnStopTask;
        private Button btnRunTask;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private DataGridViewTextBoxColumn TaskId;
        private DataGridViewTextBoxColumn ProviderType;
        private DataGridViewCheckBoxColumn ısRunningDataGridViewCheckBoxColumn;
        private DataGridViewCheckBoxColumn ısStartedDataGridViewCheckBoxColumn;
        private DataGridViewTextBoxColumn secondDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nextRunningDataGridViewTextBoxColumn;
    }
}
