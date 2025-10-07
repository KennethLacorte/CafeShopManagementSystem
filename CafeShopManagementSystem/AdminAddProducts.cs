using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Diagnostics.Eventing.Reader;

namespace CafeShopManagementSystem
{
    public partial class AdminAddProducts: UserControl

    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\John Kenneth Lacorte\OneDrive\Documents\cafe.mdf;Integrated Security=True;Connect Timeout=30");
        public AdminAddProducts()
        {
            InitializeComponent();
            displayData();

        }

        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;

                

            }
            displayData();
        }
        public bool emptyFields()
        {
            if (adminAddProducts_id.Text == "" || adminAddProducts_name.Text == ""
                || adminAddProducts_type.SelectedIndex == -1 || adminAddProducts_stock.Text == ""
                || adminAddProducts_price.Text == "" || adminAddProducts_status.SelectedIndex == -1)
            {
                return true;
            }
            else
            {
                return false;
            }             
        }

        public void displayData()
        {
            AdminAddProductsData prodData = new AdminAddProductsData();
            List<AdminAddProductsData> listData = prodData.productListData();

            dataGridView1.DataSource = listData;
        }

        private void adminAddProducts_stock_TextChanged(object sender, EventArgs e)
        {
            // Only act if the textbox isn't empty
            if (!string.IsNullOrWhiteSpace(adminAddProducts_stock.Text))
            {
                // Check if the input is a valid integer
                if (int.TryParse(adminAddProducts_stock.Text.Trim(), out int stockValue))
                {
                    // ✅ Automatically update status depending on stock
                    if (stockValue > 0)
                    {
                        adminAddProducts_status.SelectedItem = "Available";
                    }
                    else
                    {
                        adminAddProducts_status.SelectedItem = "Unavailable";
                    }
                }
                else
                {
                    // ❌ Not a valid number — show a message and clear the textbox
                    MessageBox.Show("Stock must be a valid whole number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    adminAddProducts_stock.Text = "";
                }
            }
        }

        private void adminAddProducts_addBtn_Click(object sender, EventArgs e)

        {
            if (emptyFields())
            {
                MessageBox.Show("All fields are required to be filled.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if(connect.State == ConnectionState.Closed)
                {
                    try
                    {
                        //Checking if the Product ID is existing already.
                        connect.Open();
                        string selectProdID = "SELECT * FROM products where prod_id = @prodID";

                        using (SqlCommand selectPID = new SqlCommand(selectProdID, connect))
                        {
                            selectPID.Parameters.AddWithValue("@prodID", adminAddProducts_id.Text.Trim());

                            SqlDataAdapter adapter = new SqlDataAdapter(selectPID);
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            if (table.Rows.Count >= 1)
                            {
                                MessageBox.Show("Product ID " + adminAddProducts_id.Text.Trim() + "is taken already.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                string insertData = "INSERT INTO products (prod_id, prod_name, prod_type, prod_stock, prod_price, prod_status, prod_image, date_insert) " +
                                    "VALUES (@prodID, @prodName, @prodType, @prodStock, @prodPrice, @prodStatus, @prodImage, @dateInsert)";

                                DateTime today = DateTime.Today;

                                // Define the directory where images will be stored
                                string directoryPath = @"C:\Cafe Shop Management System\CafeShopManagementSystem\CafeShopManagementSystem\Product_Directory\";

                                // Create the directory if it doesn’t exist
                                if (!Directory.Exists(directoryPath))
                                {
                                    Directory.CreateDirectory(directoryPath);
                                }

                                // Create a unique image filename (using Product ID + timestamp)
                                string fileName = $"{adminAddProducts_id.Text.Trim()}_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
                                string path = Path.Combine(directoryPath, fileName);

                                // Load image into memory and save safely (avoids file lock error)
                                using (Image img = Image.FromFile(adminAddProducts_imageView.ImageLocation))
                                {
                                    img.Save(path, System.Drawing.Imaging.ImageFormat.Jpeg);
                                }



                                using (SqlCommand cmd = new SqlCommand(insertData, connect))

                                    
                                {
                                    cmd.Parameters.AddWithValue("@prodID", adminAddProducts_id.Text.Trim());
                                    cmd.Parameters.AddWithValue("@prodName", adminAddProducts_name.Text.Trim());
                                    cmd.Parameters.AddWithValue("@prodType", adminAddProducts_type.Text.Trim());
                                    cmd.Parameters.AddWithValue("@prodStock", adminAddProducts_stock.Text.Trim());
                                    cmd.Parameters.AddWithValue("@prodPrice", adminAddProducts_price.Text.Trim());
                                    cmd.Parameters.AddWithValue("@prodStatus", adminAddProducts_status.Text.Trim());
                                    cmd.Parameters.AddWithValue("@prodImage", path);
                                    cmd.Parameters.AddWithValue("@dateInsert", today);

                                    cmd.ExecuteNonQuery();
                                    clearFields();


                                    MessageBox.Show("Product " + adminAddProducts_name.Text.Trim() + " added successfully.", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    displayData();

                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                         MessageBox.Show("Failed connection: " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        connect.Close();
                    }
                }
                

            }

        }

        public void clearFields()
        {
            adminAddProducts_id.Text = "";
            adminAddProducts_name.Text = "";
            adminAddProducts_type.SelectedIndex = -1;
            adminAddProducts_stock.Text = "";
            adminAddProducts_price.Text = "";
            adminAddProducts_status.SelectedIndex = -1 ;
            adminAddProducts_imageView.Image = null;


                
        }

        private void adminAddUsers_importBtn_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Filter = "Image Files (*.jpg; *.png;)|*.jpg; *.png;";
                string imagePath = "";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    {
                        imagePath = dialog.FileName;
                        adminAddProducts_imageView.ImageLocation = imagePath;

                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void adminAddProducts_clearBtn_Click(object sender, EventArgs e)
        {
            clearFields();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex != -1)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                adminAddProducts_id.Text = row.Cells[1].Value.ToString();
                adminAddProducts_name.Text = row.Cells[2].Value.ToString();
                adminAddProducts_type.Text = row.Cells[3].Value.ToString();
                adminAddProducts_stock.Text = row.Cells[4].Value.ToString();
                adminAddProducts_price.Text = row.Cells[5].Value.ToString();
                adminAddProducts_status.Text = row.Cells[6].Value.ToString();

                

                string imagepath = row.Cells[7].Value.ToString();
                try
                {
                    if (imagepath != null)
                    {
                        adminAddProducts_imageView.Image = Image.FromFile(imagepath);
                    }
                    else
                    {
                        adminAddProducts_imageView.Image = null;

                    }
                    // 🟢 Make Product ID read-only when selecting an existing product
                    adminAddProducts_id.ReadOnly = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error image: " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                
               

            }
        }

        private void adminAddProducts_updateBtn_Click(object sender, EventArgs e)
        {
            if (emptyFields())
            {
                MessageBox.Show("All fields are required to be filled.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // ✅ Validate that Stock is an integer
            if (!int.TryParse(adminAddProducts_stock.Text.Trim(), out int stockValue))
            {
                MessageBox.Show("Stock value must be a valid whole number (integer).", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ✅ Validate that Price is a number (decimal)
            if (!decimal.TryParse(adminAddProducts_price.Text.Trim(), out decimal priceValue))
            {
                MessageBox.Show("Price value must be a valid number (e.g., 100 or 99.99).", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                DialogResult result = MessageBox.Show("Are you sure you want to update Product: " + adminAddProducts_id.Text.Trim() + " (" + adminAddProducts_name.Text.Trim()
                    + ") ?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {

                }
                if (connect.State != ConnectionState.Open)
                {
                    try
                    {
                        connect.Open();

                        // ✅ Automatically set status based on stock before updating
                        if (stockValue > 0)
                        {
                            adminAddProducts_status.SelectedItem = "Available";
                        }
                        else
                        {
                            adminAddProducts_status.SelectedItem = "Unavailable";
                        }

                        string updateData = "UPDATE products SET prod_name = @prodName, prod_type = @prodType, prod_stock = @prodStock, prod_price = @prodPrice, prod_status = @prodStatus, prod_image = @prodImage, date_update = @dateUpdate WHERE prod_id = @prodID";


                        DateTime today = DateTime.Today;
                        
                        using (SqlCommand updateD = new SqlCommand(updateData, connect))
                        {

                            // ✅ If a new image is imported, save it and update the path
                            string newImagePath = "";

                            if (!string.IsNullOrEmpty(adminAddProducts_imageView.ImageLocation))
                            {
                                string directoryPath = @"C:\Cafe Shop Management System\CafeShopManagementSystem\CafeShopManagementSystem\Product_Directory\";

                                if (!Directory.Exists(directoryPath))
                                {
                                    Directory.CreateDirectory(directoryPath);
                                }

                                // Unique filename
                                string fileName = $"{adminAddProducts_id.Text.Trim()}_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
                                newImagePath = Path.Combine(directoryPath, fileName);

                                // Save a copy of the imported image
                                using (Image img = Image.FromFile(adminAddProducts_imageView.ImageLocation))
                                {
                                    img.Save(newImagePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                                }
                            }
                            else
                            {
                                // If no new image, keep the current one in database
                                // (Get the image path from selected row in DataGridView)
                                newImagePath = dataGridView1.CurrentRow?.Cells[7].Value?.ToString() ?? "";
                            }

                            updateD.Parameters.AddWithValue("@prodImage", newImagePath);
                            updateD.Parameters.AddWithValue("@prodName", adminAddProducts_name.Text.Trim());
                            updateD.Parameters.AddWithValue("@prodType", adminAddProducts_type.Text.Trim());
                            updateD.Parameters.AddWithValue("@prodStock", adminAddProducts_stock.Text.Trim());
                            updateD.Parameters.AddWithValue("@prodPrice", adminAddProducts_price.Text.Trim());
                            updateD.Parameters.AddWithValue("@prodStatus", adminAddProducts_status.Text.Trim());
                            updateD.Parameters.AddWithValue("@dateUpdate", today);
                            updateD.Parameters.AddWithValue("@prodID", adminAddProducts_id.Text.Trim());

                            updateD.ExecuteNonQuery();
                            displayData();
                            clearFields();

                            MessageBox.Show("Product " + adminAddProducts_id.Text.Trim() + " (" + adminAddProducts_name.Text.Trim()
                            + ") updated successfully.", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);



                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Connection failed:" + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        connect.Close();
                    }
                }
            }
        }

        private void adminAddProducts_deleteBtn_Click(object sender, EventArgs e)
        {
            if (emptyFields())
            {
                MessageBox.Show("All fields are required to be filled.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DialogResult result = MessageBox.Show("Are you sure you want to delete Product ID: " + adminAddProducts_id.Text.Trim() + " (" + adminAddProducts_name.Text.Trim()
                    + ") ?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {

                }
                if (connect.State != ConnectionState.Open)
                {
                    try
                    {
                        connect.Open();

                        string updateData = "UPDATE products SET date_delete = @dateDelete WHERE prod_id = @prodID";

                        DateTime today = DateTime.Today;

                        using (SqlCommand updateD = new SqlCommand(updateData, connect))
                        {
                            updateD.Parameters.AddWithValue("@dateDelete",today);
                            updateD.Parameters.AddWithValue("@prodID", adminAddProducts_id.Text.Trim());

                            updateD.ExecuteNonQuery();
                            displayData();
                            clearFields();

                            MessageBox.Show("Product " + adminAddProducts_name.Text.Trim() + " deleted successfully.", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);



                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Connection failed:" + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        connect.Close();
                    }
                }
            }
        }
    }
}
