using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Data.SQLite;
using System.Data;
using System.Diagnostics;

namespace Inventory
{
    /// <summary>
    /// Interaction logic for Modify.xaml
    /// </summary>
    public partial class Modify : Window
    {
        public Modify()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Inventorywindow inventorywindow = new Inventorywindow();

            inventorywindow.WindowState = this.WindowState;
            inventorywindow.Height = this.Height;
            inventorywindow.Width = this.Width;
            inventorywindow.Top = this.Top;
            inventorywindow.Left = this.Left;

           
            inventorywindow.Show();

           

            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();

            mainWindow.WindowState = this.WindowState;

            mainWindow.Height = this.Height;
            mainWindow.Width = this.Width;
            mainWindow.Top = this.Top;
            mainWindow.Left = this.Left;

           
            mainWindow.Show();

          

            this.Close();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            string connectionstring = @"Data Source=MyDatabase.db;Version=3;";
            using (SQLiteConnection conn = new SQLiteConnection(connectionstring))
            {
                conn.Open();
                string querry = " SELECT Purchase.Purchase, Lists.Name, Lists.ID, Lists.Category, Lists.Quantity, Lists.Unit, Lists.Price, Lists.Supplier, Lists.Location, Lists.Date FROM Purchase JOIN Lists ON Purchase.PurchaseID = Lists.ID  WHERE Lists.ID = @id;";
                using (SQLiteCommand com = new SQLiteCommand(querry, conn))
                {
                    com.Parameters.AddWithValue("@id",lookupitemid.Text);
                    com.ExecuteNonQuery();

                    DataTable dt = new DataTable();
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(com))
                    {
                        adapter.Fill(dt);
                        modifydatagrid.ItemsSource = dt.DefaultView;
                    }
                }
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            string itemId = lookupitemid.Text.Trim();
            if (string.IsNullOrWhiteSpace(itemId))
            {
                MessageBox.Show("Item ID is required for updating.");
                return;
            }

            if (!string.IsNullOrEmpty(modifyquantity.Text))
            {
                string inputquantity = modifyquantity.Text;
                int num;
                Boolean check = int.TryParse(inputquantity, out num);
                if (!check)
                {
                    MessageBox.Show("Quanity must be a number", "Error", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
            }

            if (!string.IsNullOrEmpty(modifyprice.Text))
            {
                string inputprice = modifyprice.Text;
                double num3;
                Boolean check3 = double.TryParse(inputprice, out num3);
                if (!check3)
                {
                    MessageBox.Show("Price is not valid. Use number or fraction", "Error", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
            }

            if (!string.IsNullOrEmpty(modifypurchaseprice.Text))
            {
                string inputprice = modifypurchaseprice.Text;
                double num3;
                Boolean check3 = double.TryParse(inputprice, out num3);
                if (!check3)
                {
                    MessageBox.Show("Purchase Price is not valid. Use number or fraction", "Error", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
            }

            string connectionString = @"Data Source=MyDatabase.db;Version=3;";
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                var setClauses = new List<string>();
                var parameters = new List<SQLiteParameter>();

                if (!string.IsNullOrWhiteSpace(modifyitemname.Text))
                {
                    setClauses.Add("Name = @name");
                    parameters.Add(new SQLiteParameter("@name", modifyitemname.Text.Trim()));
                }
                if (!string.IsNullOrWhiteSpace(modifycategory.Text))
                {
                    setClauses.Add("Category = @category");
                    parameters.Add(new SQLiteParameter("@category", modifycategory.Text.Trim()));
                }
                if (!string.IsNullOrWhiteSpace(modifyquantity.Text))
                {
                    if (int.TryParse(modifyquantity.Text, out int quantity))
                    {
                        setClauses.Add("Quantity = @quantity");
                        parameters.Add(new SQLiteParameter("@quantity", quantity));
                    }
                    else
                    {
                        MessageBox.Show("Quantity must be a valid number.");
                        return;
                    }
                }
                if (!string.IsNullOrWhiteSpace(modifymeasurementunit.Text))
                {
                    setClauses.Add("Unit = @unit");
                    parameters.Add(new SQLiteParameter("@unit", modifymeasurementunit.Text.Trim()));
                }
                if (!string.IsNullOrWhiteSpace(modifyprice.Text))
                {
                    if (decimal.TryParse(modifyprice.Text, out decimal price))
                    {
                        setClauses.Add("Price = @price");
                        parameters.Add(new SQLiteParameter("@price", price));
                    }
                    else
                    {
                        MessageBox.Show("Price must be a valid decimal number.");
                        return;
                    }
                }
                if (!string.IsNullOrWhiteSpace(modifysupplier.Text))
                {
                    setClauses.Add("Supplier = @supplier");
                    parameters.Add(new SQLiteParameter("@supplier", modifysupplier.Text.Trim()));
                }
                if (!string.IsNullOrWhiteSpace(modifylocation.Text))
                {
                    setClauses.Add("Location = @location");
                    parameters.Add(new SQLiteParameter("@location", modifylocation.Text.Trim()));
                }

                if (!String.IsNullOrEmpty(modifypurchaseprice.Text))
                {
                    string purchasequerry = "UPDATE Purchase SET Purchase=@newvalue WHERE PurchaseID=@id";
                    {
                        using (SQLiteCommand com2 = new SQLiteCommand(purchasequerry, conn))
                        {
                            com2.Parameters.AddWithValue("@newvalue", modifypurchaseprice.Text);
                            com2.Parameters.AddWithValue("@id", lookupitemid.Text);
                            int n = com2.ExecuteNonQuery();
                            if (n == 0)
                            {
                                MessageBox.Show("Error Updating Purchase Price", "Error", MessageBoxButton.OK, MessageBoxImage.Information);
                                return;
                            }

                        }
                    }
                }
                if (setClauses.Count == 0)
                {
                    return;
                }


            


                string query = $"UPDATE Lists SET {string.Join(", ", setClauses)} WHERE ID = @id";
                parameters.Add(new SQLiteParameter("@id", itemId));

                using (var com = new SQLiteCommand(query, conn))
                {
                    com.Parameters.AddRange(parameters.ToArray());
                    int rowsUpdated = com.ExecuteNonQuery();

                    if (rowsUpdated > 0)
                    {
                        MessageBox.Show("Record updated successfully.");
                       
                        modifyitemname.Text = "";
                        modifycategory.Text = "";
                        modifyquantity.Text = "";
                        modifymeasurementunit.Text = "";
                        modifyprice.Text = "";
                        modifysupplier.Text = "";
                        modifylocation.Text = "";
                        
                    }
                    else
                    {
                        MessageBox.Show("No record found with that ID.");
                    }
                }
            }
        }
    
    }
}
