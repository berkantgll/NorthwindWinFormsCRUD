namespace Project
{
    partial class Form1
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
            gbxCategory = new GroupBox();
            cbxCategory = new ComboBox();
            lblKategori = new Label();
            gbxSearch = new GroupBox();
            tbxSearch = new TextBox();
            lblSearch = new Label();
            dgwProduct = new DataGridView();
            groupBox1 = new GroupBox();
            btnUpdate = new Button();
            btnRemove = new Button();
            btnAdd = new Button();
            cbxCategoryForAdd = new ComboBox();
            tbxQuantityPerUnit = new TextBox();
            tbxUnitsInStock = new TextBox();
            tbxUnitPrice = new TextBox();
            tbxProductName = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            gbxCategory.SuspendLayout();
            gbxSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgwProduct).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // gbxCategory
            // 
            gbxCategory.Controls.Add(cbxCategory);
            gbxCategory.Controls.Add(lblKategori);
            gbxCategory.Location = new Point(12, 12);
            gbxCategory.Name = "gbxCategory";
            gbxCategory.Size = new Size(683, 100);
            gbxCategory.TabIndex = 0;
            gbxCategory.TabStop = false;
            gbxCategory.Text = "Kategoriye Göre Listele";
            // 
            // cbxCategory
            // 
            cbxCategory.FormattingEnabled = true;
            cbxCategory.Location = new Point(109, 43);
            cbxCategory.Name = "cbxCategory";
            cbxCategory.Size = new Size(233, 23);
            cbxCategory.TabIndex = 1;
            cbxCategory.SelectedIndexChanged += cbxCategory_SelectedIndexChanged;
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Location = new Point(38, 46);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(60, 15);
            lblKategori.TabIndex = 0;
            lblKategori.Text = "Kategori : ";
            // 
            // gbxSearch
            // 
            gbxSearch.Controls.Add(tbxSearch);
            gbxSearch.Controls.Add(lblSearch);
            gbxSearch.Location = new Point(12, 118);
            gbxSearch.Name = "gbxSearch";
            gbxSearch.Size = new Size(683, 107);
            gbxSearch.TabIndex = 1;
            gbxSearch.TabStop = false;
            gbxSearch.Text = "Ürün İsmine Göre Ara";
            // 
            // tbxSearch
            // 
            tbxSearch.Location = new Point(109, 46);
            tbxSearch.Name = "tbxSearch";
            tbxSearch.Size = new Size(233, 23);
            tbxSearch.TabIndex = 1;
            tbxSearch.TextChanged += tbxSearch_TextChanged;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(64, 49);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(34, 15);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Ara : ";
            // 
            // dgwProduct
            // 
            dgwProduct.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgwProduct.Location = new Point(12, 240);
            dgwProduct.Name = "dgwProduct";
            dgwProduct.Size = new Size(683, 262);
            dgwProduct.TabIndex = 2;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnUpdate);
            groupBox1.Controls.Add(btnRemove);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(cbxCategoryForAdd);
            groupBox1.Controls.Add(tbxQuantityPerUnit);
            groupBox1.Controls.Add(tbxUnitsInStock);
            groupBox1.Controls.Add(tbxUnitPrice);
            groupBox1.Controls.Add(tbxProductName);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(711, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(284, 490);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ürün Ekle / Güncelle";
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = SystemColors.ActiveCaption;
            btnUpdate.Location = new Point(162, 287);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(116, 38);
            btnUpdate.TabIndex = 12;
            btnUpdate.Text = "Güncelle";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = SystemColors.ActiveCaption;
            btnRemove.Location = new Point(99, 342);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(117, 40);
            btnRemove.TabIndex = 11;
            btnRemove.Text = "Sil";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.ActiveCaption;
            btnAdd.Location = new Point(31, 287);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(117, 38);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Ekle";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // cbxCategoryForAdd
            // 
            cbxCategoryForAdd.FormattingEnabled = true;
            cbxCategoryForAdd.Location = new Point(109, 82);
            cbxCategoryForAdd.Name = "cbxCategoryForAdd";
            cbxCategoryForAdd.Size = new Size(137, 23);
            cbxCategoryForAdd.TabIndex = 9;
            // 
            // tbxQuantityPerUnit
            // 
            tbxQuantityPerUnit.Location = new Point(109, 225);
            tbxQuantityPerUnit.Name = "tbxQuantityPerUnit";
            tbxQuantityPerUnit.Size = new Size(137, 23);
            tbxQuantityPerUnit.TabIndex = 8;
            // 
            // tbxUnitsInStock
            // 
            tbxUnitsInStock.Location = new Point(109, 176);
            tbxUnitsInStock.Name = "tbxUnitsInStock";
            tbxUnitsInStock.Size = new Size(137, 23);
            tbxUnitsInStock.TabIndex = 7;
            // 
            // tbxUnitPrice
            // 
            tbxUnitPrice.Location = new Point(109, 127);
            tbxUnitPrice.Name = "tbxUnitPrice";
            tbxUnitPrice.Size = new Size(137, 23);
            tbxUnitPrice.TabIndex = 6;
            // 
            // tbxProductName
            // 
            tbxProductName.Location = new Point(109, 40);
            tbxProductName.Name = "tbxProductName";
            tbxProductName.Size = new Size(137, 23);
            tbxProductName.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(10, 231);
            label5.Name = "label5";
            label5.Size = new Size(81, 15);
            label5.TabIndex = 4;
            label5.Text = "Birim / Paket :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(55, 187);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 3;
            label4.Text = "Stok :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(53, 130);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 2;
            label3.Text = "Fiyat :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(31, 88);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 1;
            label2.Text = "Kategori : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 46);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 0;
            label1.Text = "Ürün Adı :";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1012, 523);
            Controls.Add(groupBox1);
            Controls.Add(dgwProduct);
            Controls.Add(gbxSearch);
            Controls.Add(gbxCategory);
            Name = "Form1";
            Text = "Ürünler";
            Load += Form1_Load;
            gbxCategory.ResumeLayout(false);
            gbxCategory.PerformLayout();
            gbxSearch.ResumeLayout(false);
            gbxSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgwProduct).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbxCategory;
        private GroupBox gbxSearch;
        private Label lblKategori;
        private ComboBox cbxCategory;
        private TextBox tbxSearch;
        private Label lblSearch;
        private DataGridView dgwProduct;
        private GroupBox groupBox1;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private ComboBox cbxCategoryForAdd;
        private TextBox tbxQuantityPerUnit;
        private TextBox tbxUnitsInStock;
        private TextBox tbxUnitPrice;
        private TextBox tbxProductName;
        private Button btnUpdate;
        private Button btnRemove;
        private Button btnAdd;
    }
}
