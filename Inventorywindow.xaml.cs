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

namespace Inventory
{
    /// <summary>
    /// Interaction logic for Inventorywindow.xaml
    /// </summary>
    public partial class Inventorywindow : Window
    {
        public Inventorywindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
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

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            string connectionstring = @"Data Source=MyDatabase.db;Version=3;";
            using(SQLiteConnection conn=new SQLiteConnection(connectionstring))
            {
                conn.Open();
                string querry = "SELECT Lists.Name,Lists.ID,Lists.Category, Lists.Quantity, Lists.Unit,Purchase.Purchase AS Purchase,  Lists.Price,Lists.Supplier,  Lists.Location, Lists.Date FROM Lists JOIN Purchase ON Purchase.PurchaseID = Lists.ID;";
                using(SQLiteCommand com=new SQLiteCommand(querry, conn))
                {
                    com.ExecuteNonQuery();

                    DataTable dt = new DataTable();
                    using(SQLiteDataAdapter adapter=new SQLiteDataAdapter(com))
                    {
                        adapter.Fill(dt);
                        inventorydatagrid.ItemsSource = dt.DefaultView;
                    }
                }
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            string connectionstring = @"Data Source=MyDatabase.db;Version=3;";
            using (SQLiteConnection conn = new SQLiteConnection(connectionstring))
            {
                conn.Open();
                string querry = "SELECT * FROM Lists WHERE Quantity < @num";
                using (SQLiteCommand com = new SQLiteCommand(querry, conn))
                {
                    com.Parameters.AddWithValue("@num",lessthantextbox.Text.Trim());
                    com.ExecuteNonQuery();

                    DataTable dt = new DataTable();
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(com))
                    {
                        adapter.Fill(dt);
                        inventorydatagrid.ItemsSource = dt.DefaultView;
                    }
                }
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {

            string connectionstring = @"Data Source=MyDatabase.db;Version=3;";
            using (SQLiteConnection conn = new SQLiteConnection(connectionstring))
            {
                conn.Open();
                string querry = "SELECT * FROM Lists WHERE Quantity > @num";
                using (SQLiteCommand com = new SQLiteCommand(querry, conn))
                {
                    com.Parameters.AddWithValue("@num", greaterthantextbox.Text.Trim());
                    com.ExecuteNonQuery();

                    DataTable dt = new DataTable();
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(com))
                    {
                        adapter.Fill(dt);
                        inventorydatagrid.ItemsSource = dt.DefaultView;
                    }
                }
            }
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            string connectionstring = @"Data Source=MyDatabase.db;Version=3;";
            using (SQLiteConnection conn = new SQLiteConnection(connectionstring))
            {
                conn.Open();
                string querry = "SELECT * FROM Lists WHERE Quantity = 0";
                using (SQLiteCommand com = new SQLiteCommand(querry, conn))
                {
                  
                    com.ExecuteNonQuery();

                    DataTable dt = new DataTable();
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(com))
                    {
                        adapter.Fill(dt);
                        inventorydatagrid.ItemsSource = dt.DefaultView;
                    }
                }
            }
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            string connectionstring = @"Data Source=MyDatabase.db;Version=3;";
            using (SQLiteConnection conn = new SQLiteConnection(connectionstring))
            {
                conn.Open();
                string querry = "SELECT Sales.ListID, Sales.Name,Sales.ID,Sales.Category, Sales.Quantity, Sales.Unit,IFNULL(SalePurchase.Purchase, 'NO Value Added') AS Purchase,  Sales.Price, Sales.Supplier,  Sales.Location, Sales.Date, Sales.TotalSale FROM Sales LEFT JOIN SalePurchase ON SalePurchase.SalePurchaseID = Sales.ListID;";
                using (SQLiteCommand com = new SQLiteCommand(querry, conn))
                {

                   

                    DataTable dt = new DataTable();
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(com))
                    {
                        adapter.Fill(dt);
                        sellhistorydatagrid.ItemsSource = dt.DefaultView;
                    }
                }
            }
        }

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {
            lessthantextbox.Text = null;
            greaterthantextbox.Text = null;
        }

        private void Button_Click_7(object sender, RoutedEventArgs e)
        {
            if (String.IsNullOrEmpty(saledeleteitemid.Text))
            {
                MessageBox.Show("Please enter Item ID", "Invalid", MessageBoxButton.OK);
                return;
            }
            string connectionstring = @"Data Source=MyDatabase.db;Version=3;";
            using (SQLiteConnection conn = new SQLiteConnection(connectionstring))
            {
                conn.Open();

                string query2 = "DELETE FROM SalePurchase WHERE SalePurchaseID=@id";
                using (SQLiteCommand com2 = new SQLiteCommand(query2, conn))
                {

                    com2.Parameters.AddWithValue("@id", saledeleteitemid.Text.Trim());
                    com2.ExecuteNonQuery();
                    
                }

                string query = "DELETE FROM Sales WHERE ListID=@id";
                using (SQLiteCommand com = new SQLiteCommand(query, conn))
                {
                    
                    com.Parameters.AddWithValue("@id", saledeleteitemid.Text.Trim());
                    int a=com.ExecuteNonQuery();
                    if (a == 0)
                    {
                        MessageBox.Show("No Item Found", "Item not found", MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }
                }

              
                MessageBox.Show("Sales Item deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Button_Click_8(object sender, RoutedEventArgs e)
        {
            if (String.IsNullOrWhiteSpace(discountamount.Text))
            {
                MessageBox.Show("Provide Discount Amount", "Reminder", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            string connectionstring = @"Data Source=MyDatabase.db;Version=3;";
            double discount =double.Parse( discountamount.Text);
            double updatedtotalsale;
            using(SQLiteConnection conn=new SQLiteConnection(connectionstring))
            {
                conn.Open();

                string querry = "SELECT TotalSale FROM Sales WHERE ListID=@id";
                using(SQLiteCommand com=new SQLiteCommand(querry, conn))
                {
                    com.Parameters.AddWithValue("@id",saledeleteitemid.Text);

                    using(SQLiteDataReader reader=com.ExecuteReader())
                    {
                        if (reader.Read())  
                        {
                            double totalSale = reader["TotalSale"] == DBNull.Value ? 0 : Convert.ToDouble(reader["TotalSale"]);
                            updatedtotalsale = totalSale - discount;
                            if (updatedtotalsale < 0) updatedtotalsale = 0; 
                        }
                        else
                        {
                            MessageBox.Show("No sale found with that ListID.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return; 
                        }
                    }
                }

                string querry2 = "UPDATE Sales SET TotalSale=@updated WHERE ListID=@ID";
                using (SQLiteCommand com = new SQLiteCommand(querry2, conn))
                {
                    com.Parameters.AddWithValue("@updated",updatedtotalsale.ToString());
                    com.Parameters.AddWithValue("@ID", saledeleteitemid.Text);

                    com.ExecuteNonQuery();

                    MessageBox.Show("Discound Applied to Sale!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void inventorydatagrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void Button_Click_9(object sender, RoutedEventArgs e)
        {
            string connectionstring = @"Data Source=MyDatabase.db;Version=3;";
            using (SQLiteConnection conn = new SQLiteConnection(connectionstring))
            {
                conn.Open();
                string querry = "SELECT Sales.ListID, Sales.Name,Sales.ID,Sales.Category, Sales.Quantity, Sales.Unit,SalePurchase.Purchase AS Purchase,  Sales.Price, Sales.Supplier,  Sales.Location, Sales.Date, Sales.TotalSale FROM Sales JOIN SalePurchase ON SalePurchase.SalePurchaseID = Sales.ListID WHERE Sales.ID=@id;";
                using (SQLiteCommand com = new SQLiteCommand(querry, conn))
                {
                    com.Parameters.AddWithValue("@id",itemhistorytexbox.Text.Trim());
                   

                    DataTable dt = new DataTable();
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(com))
                    {
                        adapter.Fill(dt);
                        sellhistorydatagrid.ItemsSource = dt.DefaultView;
                    }
                }
            }
        }
    }
}