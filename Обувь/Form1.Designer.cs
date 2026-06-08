namespace Обувь
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.DltBtn = new System.Windows.Forms.Button();
            this.AddBtn = new System.Windows.Forms.Button();
            this.EditBtn = new System.Windows.Forms.Button();
            this.InfoBtn = new System.Windows.Forms.Button();
            this.ExitBtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.product1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.обувьDataSet = new Обувь.ОбувьDataSet();
            this.product1TableAdapter = new Обувь.ОбувьDataSetTableAdapters.Product1TableAdapter();
            this.tableAdapterManager = new Обувь.ОбувьDataSetTableAdapters.TableAdapterManager();
            this.providerTableAdapter = new Обувь.ОбувьDataSetTableAdapters.ProviderTableAdapter();
            this.product1DataGridView = new System.Windows.Forms.DataGridView();
            this.nameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.manufactoryBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.обувьDataSet2 = new Обувь.ОбувьDataSet();
            this.fKOrderDetailProduct1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.orderDetailTableAdapter = new Обувь.ОбувьDataSetTableAdapters.OrderDetailTableAdapter();
            this.обувьDataSet1 = new Обувь.ОбувьDataSet1();
            this.providerBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.providerTableAdapter1 = new Обувь.ОбувьDataSet1TableAdapters.ProviderTableAdapter();
            this.manufactoryTableAdapter = new Обувь.ОбувьDataSetTableAdapters.ManufactoryTableAdapter();
            this.NameLbl = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.product1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.обувьDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.product1DataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.manufactoryBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.обувьDataSet2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fKOrderDetailProduct1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.обувьDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.providerBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // DltBtn
            // 
            this.DltBtn.Location = new System.Drawing.Point(285, 364);
            this.DltBtn.Name = "DltBtn";
            this.DltBtn.Size = new System.Drawing.Size(75, 23);
            this.DltBtn.TabIndex = 0;
            this.DltBtn.Text = "Удалить";
            this.DltBtn.UseVisualStyleBackColor = true;
            // 
            // AddBtn
            // 
            this.AddBtn.Location = new System.Drawing.Point(48, 364);
            this.AddBtn.Name = "AddBtn";
            this.AddBtn.Size = new System.Drawing.Size(75, 23);
            this.AddBtn.TabIndex = 0;
            this.AddBtn.Text = "Добавить";
            this.AddBtn.UseVisualStyleBackColor = true;
            this.AddBtn.Click += new System.EventHandler(this.AddBtn_Click);
            // 
            // EditBtn
            // 
            this.EditBtn.Location = new System.Drawing.Point(166, 364);
            this.EditBtn.Name = "EditBtn";
            this.EditBtn.Size = new System.Drawing.Size(75, 23);
            this.EditBtn.TabIndex = 0;
            this.EditBtn.Text = "Изменить";
            this.EditBtn.UseVisualStyleBackColor = true;
            // 
            // InfoBtn
            // 
            this.InfoBtn.Location = new System.Drawing.Point(394, 364);
            this.InfoBtn.Name = "InfoBtn";
            this.InfoBtn.Size = new System.Drawing.Size(75, 23);
            this.InfoBtn.TabIndex = 0;
            this.InfoBtn.Text = "Просмотр";
            this.InfoBtn.UseVisualStyleBackColor = true;
            // 
            // ExitBtn
            // 
            this.ExitBtn.Location = new System.Drawing.Point(696, 364);
            this.ExitBtn.Name = "ExitBtn";
            this.ExitBtn.Size = new System.Drawing.Size(75, 23);
            this.ExitBtn.TabIndex = 0;
            this.ExitBtn.Text = "Выйти";
            this.ExitBtn.UseVisualStyleBackColor = true;
            this.ExitBtn.Click += new System.EventHandler(this.ExitBtn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(259, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(284, 31);
            this.label1.TabIndex = 1;
            this.label1.Text = "Товары ООО \"Обувь\"";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(48, 67);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Поиск";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(310, 67);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Сортировка";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(599, 67);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Фильтрация";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(602, 95);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 21);
            this.comboBox1.TabIndex = 4;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(48, 95);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 5;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(313, 95);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 20);
            this.textBox2.TabIndex = 5;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(420, 95);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(94, 17);
            this.checkBox1.TabIndex = 6;
            this.checkBox1.Text = "По убыванию";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // product1BindingSource
            // 
            this.product1BindingSource.DataMember = "Product1";
            this.product1BindingSource.DataSource = this.обувьDataSet;
            // 
            // обувьDataSet
            // 
            this.обувьDataSet.DataSetName = "ОбувьDataSet";
            this.обувьDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // product1TableAdapter
            // 
            this.product1TableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.CategoryTableAdapter = null;
            this.tableAdapterManager.ManufactoryTableAdapter = null;
            this.tableAdapterManager.OrderDetailTableAdapter = null;
            this.tableAdapterManager.OrderTableAdapter = null;
            this.tableAdapterManager.PickpointTableAdapter = null;
            this.tableAdapterManager.Product1TableAdapter = this.product1TableAdapter;
            this.tableAdapterManager.ProviderTableAdapter = null;
            this.tableAdapterManager.RoleTableAdapter = null;
            this.tableAdapterManager.StatusTableAdapter = null;
            this.tableAdapterManager.UnitTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = Обувь.ОбувьDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.UserTableAdapter = null;
            // 
            // providerTableAdapter
            // 
            this.providerTableAdapter.ClearBeforeFill = true;
            // 
            // product1DataGridView
            // 
            this.product1DataGridView.AllowUserToAddRows = false;
            this.product1DataGridView.AllowUserToDeleteRows = false;
            this.product1DataGridView.AutoGenerateColumns = false;
            this.product1DataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.product1DataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.nameDataGridViewTextBoxColumn});
            this.product1DataGridView.DataSource = this.manufactoryBindingSource;
            this.product1DataGridView.Location = new System.Drawing.Point(48, 121);
            this.product1DataGridView.Name = "product1DataGridView";
            this.product1DataGridView.ReadOnly = true;
            this.product1DataGridView.Size = new System.Drawing.Size(144, 220);
            this.product1DataGridView.TabIndex = 13;
            // 
            // nameDataGridViewTextBoxColumn
            // 
            this.nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            this.nameDataGridViewTextBoxColumn.HeaderText = "Name";
            this.nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            this.nameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // manufactoryBindingSource
            // 
            this.manufactoryBindingSource.DataMember = "Manufactory";
            this.manufactoryBindingSource.DataSource = this.обувьDataSet2;
            // 
            // обувьDataSet2
            // 
            this.обувьDataSet2.DataSetName = "ОбувьDataSet";
            this.обувьDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // fKOrderDetailProduct1BindingSource
            // 
            this.fKOrderDetailProduct1BindingSource.DataMember = "FK_OrderDetail_Product1";
            this.fKOrderDetailProduct1BindingSource.DataSource = this.product1BindingSource;
            // 
            // orderDetailTableAdapter
            // 
            this.orderDetailTableAdapter.ClearBeforeFill = true;
            // 
            // обувьDataSet1
            // 
            this.обувьDataSet1.DataSetName = "ОбувьDataSet1";
            this.обувьDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // providerBindingSource
            // 
            this.providerBindingSource.DataMember = "Provider";
            this.providerBindingSource.DataSource = this.обувьDataSet1;
            // 
            // providerTableAdapter1
            // 
            this.providerTableAdapter1.ClearBeforeFill = true;
            // 
            // manufactoryTableAdapter
            // 
            this.manufactoryTableAdapter.ClearBeforeFill = true;
            // 
            // NameLbl
            // 
            this.NameLbl.AutoSize = true;
            this.NameLbl.Location = new System.Drawing.Point(687, 27);
            this.NameLbl.Name = "NameLbl";
            this.NameLbl.Size = new System.Drawing.Size(35, 13);
            this.NameLbl.TabIndex = 14;
            this.NameLbl.Text = "label5";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.NameLbl);
            this.Controls.Add(this.product1DataGridView);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.AddBtn);
            this.Controls.Add(this.EditBtn);
            this.Controls.Add(this.ExitBtn);
            this.Controls.Add(this.InfoBtn);
            this.Controls.Add(this.DltBtn);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.product1BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.обувьDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.product1DataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.manufactoryBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.обувьDataSet2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fKOrderDetailProduct1BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.обувьDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.providerBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button DltBtn;
        private System.Windows.Forms.Button AddBtn;
        private System.Windows.Forms.Button EditBtn;
        private System.Windows.Forms.Button InfoBtn;
        private System.Windows.Forms.Button ExitBtn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.CheckBox checkBox1;
        private ОбувьDataSet обувьDataSet;
        private System.Windows.Forms.BindingSource product1BindingSource;
        private ОбувьDataSetTableAdapters.Product1TableAdapter product1TableAdapter;
        private ОбувьDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private ОбувьDataSetTableAdapters.ProviderTableAdapter providerTableAdapter;
        private System.Windows.Forms.DataGridView product1DataGridView;
        private System.Windows.Forms.BindingSource fKOrderDetailProduct1BindingSource;
        private ОбувьDataSetTableAdapters.OrderDetailTableAdapter orderDetailTableAdapter;
        private ОбувьDataSet1 обувьDataSet1;
        private System.Windows.Forms.BindingSource providerBindingSource;
        private ОбувьDataSet1TableAdapters.ProviderTableAdapter providerTableAdapter1;
        private ОбувьDataSet обувьDataSet2;
        private System.Windows.Forms.BindingSource manufactoryBindingSource;
        private ОбувьDataSetTableAdapters.ManufactoryTableAdapter manufactoryTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private System.Windows.Forms.Label NameLbl;
    }
}

