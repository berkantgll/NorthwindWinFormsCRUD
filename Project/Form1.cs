
using Project.entities;

namespace Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ListProducts();
            ListCategories();
            LoadCategoriesForAdd();
        }

        private void ListProducts()
        {
            using (NorthwindContext context = new NorthwindContext())
            {
                dgwProduct.DataSource = context.Products.ToList();
            }
        }
        private void ListCategories()
        {
            using (NorthwindContext context = new NorthwindContext())
            {
                cbxCategory.DataSource = context.Categories.ToList();
                cbxCategory.DisplayMember = "CategoryName";
                cbxCategory.ValueMember = "CategoryId";
            }
        }
        private void ListProductsByCategory(int categoryId)
        {
            using (NorthwindContext context = new NorthwindContext())
            {
                dgwProduct.DataSource = context.Products.Where(p => p.CategoryId == categoryId).ToList();
            }
        }

        private void ListProductsByProductName(string key)
        {
            using (NorthwindContext context = new NorthwindContext())
            {
                dgwProduct.DataSource = context.Products.Where(p => p.ProductName.ToLower().Contains(key.ToLower())).ToList();
            }
        }

        private void LoadCategoriesForAdd()
        {
            using (NorthwindContext context = new NorthwindContext())
            {
                var categories = context.Categories.ToList();
                cbxCategoryForAdd.DataSource = categories;
                cbxCategoryForAdd.DisplayMember = "CategoryName";
                cbxCategoryForAdd.ValueMember = "CategoryId";
            }
        }

        private void dgwProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgwProduct.CurrentRow == null) return;

            tbxProductName.Text = dgwProduct.CurrentRow.Cells["ProductName"].Value?.ToString();
            cbxCategoryForAdd.SelectedValue = dgwProduct.CurrentRow.Cells["CategoryId"].Value;
            tbxUnitPrice.Text = dgwProduct.CurrentRow.Cells["UnitPrice"].Value?.ToString();
            tbxUnitsInStock.Text = dgwProduct.CurrentRow.Cells["UnitsInStock"].Value?.ToString();
            tbxQuantityPerUnit.Text = dgwProduct.CurrentRow.Cells["QuantityPerUnit"].Value?.ToString();
        }
        private void ClearProductForm()
        {
            tbxProductName.Text = "";
            cbxCategoryForAdd.SelectedIndex = -1;
            tbxUnitPrice.Text = "";
            tbxUnitsInStock.Text = "";
            tbxQuantityPerUnit.Text = "";
        }

        private void cbxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ListProductsByCategory(Convert.ToInt32(cbxCategory.SelectedValue));
            }
            catch
            {

            }

        }

        private void tbxSearch_TextChanged(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(tbxSearch.Text))
            {
                ListProductsByProductName(tbxSearch.Text);
            }
            else
            {
                ListProducts();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (NorthwindContext context = new NorthwindContext())
            {
                var product = new Product
                {
                    ProductName = tbxProductName.Text,
                    CategoryId = (int)cbxCategoryForAdd.SelectedValue,
                    UnitPrice = decimal.Parse(tbxUnitPrice.Text),
                    UnitsInStock = short.Parse(tbxUnitsInStock.Text),
                    QuantityPerUnit = tbxQuantityPerUnit.Text
                };

                context.Products.Add(product);
                context.SaveChanges();
                ClearProductForm();
            }

            ListProducts();
            MessageBox.Show("Ürün eklendi.");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            if (dgwProduct.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek bir ürün seçin.");
                return;
            }

            int id = (int)dgwProduct.CurrentRow.Cells["ProductId"].Value;

            using (NorthwindContext context = new NorthwindContext())

            {
                var product = context.Products.SingleOrDefault(p => p.ProductId == id);

                if (product == null)
                {
                    MessageBox.Show("Ürün bulunamadı.");
                    return;
                }

                product.ProductName = tbxProductName.Text;

                if (cbxCategoryForAdd.SelectedValue != null)
                    product.CategoryId = Convert.ToInt32(cbxCategoryForAdd.SelectedValue);


                if (!decimal.TryParse(tbxUnitPrice.Text, out decimal price))
                {
                    MessageBox.Show("Lütfen geçerli bir fiyat giriniz.");
                    return;
                }

                if (!short.TryParse(tbxUnitsInStock.Text, out short stock))
                {
                    MessageBox.Show("Lütfen geçerli bir stok giriniz.");
                    return;
                }

                product.UnitPrice = price;
                product.UnitsInStock = stock;
                product.QuantityPerUnit = tbxQuantityPerUnit.Text;
                context.SaveChanges();
            }

            ListProducts();
            MessageBox.Show("Ürün başarıyla güncellendi.");
        }


        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgwProduct.CurrentRow == null) return;

            int id = (int)dgwProduct.CurrentRow.Cells["ProductId"].Value;

            var result = MessageBox.Show("Seçili ürünü silmek istiyor musun?",
                                         "Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            using (NorthwindContext context = new NorthwindContext())
            {
                var product = context.Products.SingleOrDefault(p => p.ProductId == id);
                if (product == null) return;

                context.Products.Remove(product);
                context.SaveChanges();
            }

            ListProducts();
            MessageBox.Show("Ürün silindi.");
        }
    }
}
