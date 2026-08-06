namespace LoginApp;

partial class profileFrm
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(profileFrm));
        label1 = new System.Windows.Forms.Label();
        grbSearch = new System.Windows.Forms.GroupBox();
        button1 = new System.Windows.Forms.Button();
        textBox1 = new System.Windows.Forms.TextBox();
        groupBox1 = new System.Windows.Forms.GroupBox();
        dataGridView1 = new System.Windows.Forms.DataGridView();
        Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        Column4 = new System.Windows.Forms.DataGridViewImageColumn();
        Column5 = new System.Windows.Forms.DataGridViewImageColumn();
        button2 = new System.Windows.Forms.Button();
        grbSearch.SuspendLayout();
        groupBox1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
        SuspendLayout();
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new System.Drawing.Font("Arial", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
        label1.ForeColor = System.Drawing.Color.FromArgb(0, 192, 192);
        label1.Location = new System.Drawing.Point(14, 10);
        label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(100, 32);
        label1.TabIndex = 0;
        label1.Text = "Profile";
        // 
        // grbSearch
        // 
        grbSearch.BackColor = System.Drawing.Color.White;
        grbSearch.Controls.Add(button1);
        grbSearch.Controls.Add(textBox1);
        grbSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        grbSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
        grbSearch.ForeColor = System.Drawing.Color.FromArgb(0, 192, 192);
        grbSearch.Location = new System.Drawing.Point(21, 51);
        grbSearch.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
        grbSearch.Name = "grbSearch";
        grbSearch.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
        grbSearch.Size = new System.Drawing.Size(411, 82);
        grbSearch.TabIndex = 1;
        grbSearch.TabStop = false;
        grbSearch.Text = "Search Profile";
        grbSearch.SizeChanged += grbSearch_SizeChanged;
        // 
        // button1
        // 
        button1.BackColor = System.Drawing.Color.White;
        button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
        button1.Cursor = System.Windows.Forms.Cursors.Hand;
        button1.FlatAppearance.BorderSize = 0;
        button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
        button1.Location = new System.Drawing.Point(337, 12);
        button1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(58, 58);
        button1.TabIndex = 1;
        button1.UseVisualStyleBackColor = false;
        button1.Click += button1_Click;
        // 
        // textBox1
        // 
        textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
        textBox1.Location = new System.Drawing.Point(7, 24);
        textBox1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
        textBox1.Name = "textBox1";
        textBox1.Size = new System.Drawing.Size(310, 26);
        textBox1.TabIndex = 0;
        // 
        // groupBox1
        // 
        groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        groupBox1.BackColor = System.Drawing.Color.White;
        groupBox1.Controls.Add(dataGridView1);
        groupBox1.Controls.Add(button2);
        groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
        groupBox1.ForeColor = System.Drawing.Color.FromArgb(0, 192, 192);
        groupBox1.Location = new System.Drawing.Point(21, 140);
        groupBox1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
        groupBox1.Name = "groupBox1";
        groupBox1.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
        groupBox1.Size = new System.Drawing.Size(659, 321);
        groupBox1.TabIndex = 2;
        groupBox1.TabStop = false;
        groupBox1.Text = "Lista";
        groupBox1.Enter += groupBox1_Enter;
        // 
        // dataGridView1
        // 
        dataGridView1.AllowUserToAddRows = false;
        dataGridView1.AllowUserToDeleteRows = false;
        dataGridView1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        dataGridView1.BackgroundColor = System.Drawing.Color.White;
        dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dataGridView1.ColumnHeadersHeight = 35;
        dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5 });
        dataGridView1.Location = new System.Drawing.Point(2, 20);
        dataGridView1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
        dataGridView1.Name = "dataGridView1";
        dataGridView1.ReadOnly = true;
        dataGridView1.RowHeadersVisible = false;
        dataGridView1.RowTemplate.Height = 30;
        dataGridView1.Size = new System.Drawing.Size(589, 173);
        dataGridView1.TabIndex = 3;
        dataGridView1.CellContentClick += dataGridView1_CellContentClick;
        // 
        // Column1
        // 
        Column1.HeaderText = "ID";
        Column1.Name = "Column1";
        Column1.ReadOnly = true;
        Column1.Width = 50;
        // 
        // Column2
        // 
        Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        Column2.HeaderText = "Type";
        Column2.Name = "Column2";
        Column2.ReadOnly = true;
        // 
        // Column3
        // 
        Column3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        Column3.HeaderText = "Description";
        Column3.Name = "Column3";
        Column3.ReadOnly = true;
        // 
        // Column4
        // 
        Column4.HeaderText = "";
        Column4.Image = (System.Drawing.Image)resources.GetObject("Column4.Image");
        Column4.Name = "Column4";
        Column4.ReadOnly = true;
        Column4.Resizable = System.Windows.Forms.DataGridViewTriState.True;
        Column4.Width = 50;
        // 
        // Column5
        // 
        Column5.HeaderText = "";
        Column5.Image = (System.Drawing.Image)resources.GetObject("Column5.Image");
        Column5.Name = "Column5";
        Column5.ReadOnly = true;
        Column5.Resizable = System.Windows.Forms.DataGridViewTriState.True;
        Column5.Width = 50;
        // 
        // button2
        // 
        button2.BackColor = System.Drawing.Color.White;
        button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
        button2.Cursor = System.Windows.Forms.Cursors.Hand;
        button2.FlatAppearance.BorderSize = 0;
        button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        button2.Image = (System.Drawing.Image)resources.GetObject("button2.Image");
        button2.Location = new System.Drawing.Point(598, 9);
        button2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
        button2.Name = "button2";
        button2.Size = new System.Drawing.Size(58, 58);
        button2.TabIndex = 2;
        button2.UseVisualStyleBackColor = false;
        button2.Click += button2_Click;
        // 
        // profileFrm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.White;
        ClientSize = new System.Drawing.Size(933, 519);
        Controls.Add(groupBox1);
        Controls.Add(grbSearch);
        Controls.Add(label1);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
        Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
        Name = "profileFrm";
        Text = "profileFrm";
        Load += profileFrm_Load;
        grbSearch.ResumeLayout(false);
        grbSearch.PerformLayout();
        groupBox1.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
        ResumeLayout(false);
        PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.GroupBox grbSearch;
    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.TextBox textBox1;
    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.DataGridView dataGridView1;
    private System.Windows.Forms.Button button2;
    private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
    private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
    private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
    private System.Windows.Forms.DataGridViewImageColumn Column4;
    private System.Windows.Forms.DataGridViewImageColumn Column5;
}