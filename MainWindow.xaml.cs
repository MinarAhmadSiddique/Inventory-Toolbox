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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data.SQLite;
using System.Data;
using System.Collections;

namespace Inventory
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            string connectionString = "Data Source=MyDatabase.db;Version=3;";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string createListsTable = @"
    CREATE TABLE IF NOT EXISTS Lists (
        ListID INTEGER PRIMARY KEY AUTOINCREMENT,
        Name TEXT NOT NULL,
        ID TEXT,
        Category TEXT,
        Quantity INTEGER,
        Unit TEXT,
        Price REAL,
        Supplier TEXT,
        Location TEXT,
        Date TEXT
    );";

                string createSalesTable = @"
                CREATE TABLE IF NOT EXISTS Sales (
                    ListID INTEGER PRIMARY KEY AUTOINCREMENT,
        Name TEXT NOT NULL,
        ID TEXT,
        Category TEXT,
        Quantity INTEGER,
        Unit TEXT,
        Price REAL,
        Supplier TEXT,
        Location TEXT,
        TotalSale Real,
        Date TEXT DEFAULT CURRENT_TIMESTAMP
                );";

                string createpurchasetable = @"CREATE TABLE IF NOT EXISTS Purchase(
                 Purchase TEXT DEFAULT 'NO Value Added',
                 PurchaseID TEXT);";


                string createsalepurchasetable = @"CREATE TABLE IF NOT EXISTS SalePurchase(
                  Purchase Text DEFAULT 'NO Value Added',
                  SalePurchaseID TEXT);";
                using (var cmd = new SQLiteCommand(createListsTable, connection))
                    cmd.ExecuteNonQuery();

                using (var cmd = new SQLiteCommand(createSalesTable, connection))
                    cmd.ExecuteNonQuery();

                using (var cmd = new SQLiteCommand(createpurchasetable, connection))
                    cmd.ExecuteNonQuery();
                using (var cmd = new SQLiteCommand(createsalepurchasetable, connection))
                    cmd.ExecuteNonQuery();
                
            }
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
            itemname.Text = "";
            itemid.Text = "";
            category.Text = "";
            quantity.Text = "";
            measurementunit.Text = "";
            price.Text = "";
            supplier.Text = "";
            location.Text = "";
            date.Text = "";
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            Modify modify = new Modify();

            modify.WindowState = this.WindowState;

            modify.Height = this.Height;
            modify.Width = this.Width;
            modify.Top = this.Top;
            modify.Left = this.Left;

            
            modify.Show();

           

            this.Close();
        }

        private void additem_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(itemname.Text) || string.IsNullOrWhiteSpace(itemid.Text) ||
                string.IsNullOrWhiteSpace(category.Text) || string.IsNullOrWhiteSpace(quantity.Text) ||
                string.IsNullOrWhiteSpace(measurementunit.Text) || string.IsNullOrWhiteSpace(price.Text) ||
                string.IsNullOrWhiteSpace(supplier.Text) || string.IsNullOrWhiteSpace(location.Text) ||
                string.IsNullOrWhiteSpace(date.Text) || string.IsNullOrWhiteSpace(purchaseprice.Text)) 
            {
                MessageBox.Show("Please fill all fields", "Reminder!", MessageBoxButton.OK,MessageBoxImage.Information);
                return;
            }

            string inputquantity = quantity.Text;
            int num;
            Boolean check = int.TryParse(inputquantity,out num);
            if (!check)
            {
                MessageBox.Show("Quanity must be a number", "Error", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            string inputid = itemid.Text;
            int num2;

            Boolean check2 = int.TryParse(inputid, out num2);

            if (!check2)
            {
                MessageBox.Show("Item ID must be a number", "Error", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string inputprice = price.Text;
            double num3;
            Boolean check3 = double.TryParse(inputprice, out num3);
            if (!check3)
            {
                MessageBox.Show("Price is not valid. Use number or fraction", "Error", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string inputpurchaseprice = purchaseprice.Text;
            double num4;
            Boolean check4 = double.TryParse(inputpurchaseprice, out num4);
            if (!check4)
            {
                MessageBox.Show("Purchase Price is not valid. Use number or fraction", "Error", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }


            string connectionString = "Data Source=MyDatabase.db;Version=3;";

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();


                string checkQuery = "SELECT COUNT(*) FROM Lists WHERE ID = @id";
                using (SQLiteCommand checkCmd = new SQLiteCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@id", itemid.Text.Trim());
                    long exists = (long)checkCmd.ExecuteScalar();

                    if (exists > 0)
                    {
                        MessageBox.Show("Item with this ID already exists!", "Error");
                        return;
                    }
                }

                string countQuery = "SELECT COUNT(*) FROM Lists";
                long rowCount;
                using (SQLiteCommand countCom = new SQLiteCommand(countQuery, conn))
                {
                    rowCount = (long)countCom.ExecuteScalar();
                }


                if (rowCount >= 500)
                {

                    string deletepurchase = "DELETE FROM Purchase WHERE PurchaseID=(SELECT ListID FROM Lists ORDER BY ListID ASC LIMIT 1)";
                    using (SQLiteCommand deletepurchaeCom = new SQLiteCommand(deletepurchase, conn))
                    {
                        deletepurchaeCom.ExecuteNonQuery();
                    }
                    string deleteQuery = "DELETE FROM Lists WHERE ListID = (SELECT ListID FROM Lists ORDER BY ListID ASC LIMIT 1)";
                    using (SQLiteCommand deleteCom = new SQLiteCommand(deleteQuery, conn))
                    {
                        deleteCom.ExecuteNonQuery();
                    }
                    
                }


                string insertQuery = @"INSERT INTO Lists(Name, ID, Category, Quantity, Unit, Price, Supplier, Location, Date) 
                               VALUES (@name, @id, @category, @quantity, @unit, @price, @supplier, @location, @date)";
                using (SQLiteCommand com = new SQLiteCommand(insertQuery, conn))
                {
                    com.Parameters.AddWithValue("@name", itemname.Text.Trim());
                    com.Parameters.AddWithValue("@id", itemid.Text.Trim());
                    com.Parameters.AddWithValue("@category", category.Text);
                    com.Parameters.AddWithValue("@quantity", quantity.Text.Trim());
                    com.Parameters.AddWithValue("@unit", measurementunit.Text);
                    com.Parameters.AddWithValue("@price", price.Text);
                    com.Parameters.AddWithValue("@supplier", supplier.Text);
                    com.Parameters.AddWithValue("@location", location.Text);
                    com.Parameters.AddWithValue("@date", date.Text);
                    com.ExecuteNonQuery();
                }

                string insertpurchasequerry = @"INSERT INTO Purchase(Purchase,PurchaseID) VALUES(@price,@id)";

                using(SQLiteCommand com2=new SQLiteCommand(insertpurchasequerry, conn))
                {
                    com2.Parameters.AddWithValue("@price", purchaseprice.Text.Trim());
                    com2.Parameters.AddWithValue("@id", itemid.Text.Trim());
                    com2.ExecuteNonQuery();
                }

                MessageBox.Show("Item saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }


        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            try
            {
                string connectionstring = @"Data Source=MyDatabase.db;Version=3;";
                using (SQLiteConnection conn = new SQLiteConnection(connectionstring))
                {
                    conn.Open();
                    string query = @"
                SELECT Purchase.Purchase, Lists.Name, Lists.ID, Lists.Category, Lists.Quantity, 
                       Lists.Unit, Lists.Price, Lists.Supplier, Lists.Location, Lists.Date 
                FROM Purchase 
                JOIN Lists ON Purchase.PurchaseID = Lists.ID 
                WHERE Lists.Name = @name OR Lists.ID = @id;";

                    using (SQLiteCommand com = new SQLiteCommand(query, conn))
                    {
                        string name = itemnamesearch.Text.Trim();
                        string id = itemidsearch.Text.Trim();

                        // If both empty, show message and return
                        if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(id))
                        {
                            MessageBox.Show("Please enter a Name or ID to search.");
                            return;
                        }

                        com.Parameters.AddWithValue("@name", name); // ✅ Exact match
                        com.Parameters.AddWithValue("@id", id);     // ✅ Exact match

                        using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(com))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            if (dt.Rows.Count == 0)
                            {
                                MessageBox.Show("No results found.");
                            }
                            homedatagrid.ItemsSource = null;
                            homedatagrid.ItemsSource = dt.DefaultView;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(itemidsearch.Text))
            {
                MessageBox.Show("Please enter an Item ID to delete", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string connectionString = @"Data Source=MyDatabase.db;Version=3;";

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

               
                using (SQLiteTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                       
                        string deletePurchaseQuery = "DELETE FROM Purchase WHERE PurchaseID = @id";
                        using (SQLiteCommand deletePurchaseCmd = new SQLiteCommand(deletePurchaseQuery, conn, transaction))
                        {
                            deletePurchaseCmd.Parameters.AddWithValue("@id", itemidsearch.Text.Trim());
                            int purchaseRowsAffected = deletePurchaseCmd.ExecuteNonQuery();

                            if (purchaseRowsAffected == 0)
                            {
                               
                                MessageBox.Show("No matching purchase record found", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                        }

                       
                        string deleteListQuery = "DELETE FROM Lists WHERE ID = @id";
                        using (SQLiteCommand deleteListCmd = new SQLiteCommand(deleteListQuery, conn, transaction))
                        {
                            deleteListCmd.Parameters.AddWithValue("@id", itemidsearch.Text.Trim());
                            int listRowsAffected = deleteListCmd.ExecuteNonQuery();

                            if (listRowsAffected == 0)
                            {
                                MessageBox.Show("No item found with that ID", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                                transaction.Rollback();
                                return;
                            }
                        }

                      
                        transaction.Commit();
                        MessageBox.Show("Item successfully deleted from both inventory and purchase records", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                        
                        Button_Click_1(sender, e); 
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show($"Error deleting item: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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

                int saleQty;
                if (!int.TryParse(salequantity.Text, out saleQty) || saleQty <= 0)
                {
                    MessageBox.Show("Please enter a valid sale quantity.");
                    return;
                }

                
                string query1 = "SELECT Quantity FROM Lists WHERE Name = @name OR ID = @id";
                int currentQuantity = 0;
                using (SQLiteCommand com = new SQLiteCommand(query1, conn))
                {
                    com.Parameters.AddWithValue("@name", itemnamesearch.Text.Trim());
                    com.Parameters.AddWithValue("@id", itemidsearch.Text.Trim());

                    object result = com.ExecuteScalar();
                    if (result == null || !int.TryParse(result.ToString(), out currentQuantity))
                    {
                        MessageBox.Show("Item not found.");
                        return;
                    }
                }

                
                int newQuantity = currentQuantity - saleQty;
                if (newQuantity < 0)
                {
                    MessageBox.Show("Not enough quantity available.");
                    return;
                }

                
                string updateQuery = "UPDATE Lists SET Quantity = @newQty WHERE Name = @name OR ID = @id";
                using (SQLiteCommand updateCmd = new SQLiteCommand(updateQuery, conn))
                {
                    updateCmd.Parameters.AddWithValue("@newQty", newQuantity);
                    updateCmd.Parameters.AddWithValue("@name", itemnamesearch.Text.Trim());
                    updateCmd.Parameters.AddWithValue("@id", itemidsearch.Text.Trim());

                    updateCmd.ExecuteNonQuery();
                }

                
                string countQuery = "SELECT COUNT(*) FROM Sales";
                using (SQLiteCommand countCom = new SQLiteCommand(countQuery, conn))
                {
                    long salesCount = (long)countCom.ExecuteScalar();
                    if (salesCount >= 1000)
                    {
                        string deleteQuery = @"
                    DELETE FROM Sales 
                    WHERE ListID = (
                        SELECT ListID FROM Sales ORDER BY Date ASC LIMIT 1
                    )";
                        using (SQLiteCommand deleteCom = new SQLiteCommand(deleteQuery, conn))
                        {
                            deleteCom.ExecuteNonQuery();
                        }
                    }
                }

          

                
                string selectQuery = "SELECT Name, ID, Category, Unit, Price, Supplier, Location FROM Lists WHERE Name = @name OR ID = @id";
                using (SQLiteCommand selectCom = new SQLiteCommand(selectQuery, conn))
                {
                    selectCom.Parameters.AddWithValue("@name", itemnamesearch.Text.Trim());
                    selectCom.Parameters.AddWithValue("@id", itemidsearch.Text.Trim());

                    using (SQLiteDataReader reader = selectCom.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string name = reader["Name"].ToString();
                            string id = reader["ID"].ToString();
                            string category = reader["Category"].ToString();
                            string unit = reader["Unit"].ToString();

                            double price = 0.0;
                            if (reader["Price"] != DBNull.Value)
                            {
                                price = Convert.ToDouble(reader["Price"]);
                            }

                            string supplier = reader["Supplier"].ToString();
                            string location = reader["Location"].ToString();

                            double totalsale = saleQty * price;
                            string totalsales = totalsale.ToString();
                            string insertQuery = @"
                        INSERT INTO Sales (Name, ID, Category, Quantity, Unit, Price, Supplier, Location,TotalSale)
                        VALUES (@name, @id, @category, @quantity, @unit, @price, @supplier, @location,@totalsales)";
                            using (SQLiteCommand insertCom = new SQLiteCommand(insertQuery, conn))
                            {
                                insertCom.Parameters.AddWithValue("@name", name);
                                insertCom.Parameters.AddWithValue("@id", id);
                                insertCom.Parameters.AddWithValue("@category", category);
                                insertCom.Parameters.AddWithValue("@quantity", saleQty);
                                insertCom.Parameters.AddWithValue("@unit", unit);
                                insertCom.Parameters.AddWithValue("@price", price);
                                insertCom.Parameters.AddWithValue("@supplier", supplier);
                                insertCom.Parameters.AddWithValue("@location", location);
                                insertCom.Parameters.AddWithValue("@totalsales",totalsales);
                                insertCom.ExecuteNonQuery();
                            }

                            //SalePurchase
                            string salepurchasequerry = "SELECT Purchase from Purchase WHERE PurchaseID=@id";
                            using (SQLiteCommand com = new SQLiteCommand(salepurchasequerry, conn))
                            {
                                com.Parameters.AddWithValue("@id", itemidsearch.Text.Trim());
                                using (SQLiteDataReader reader1 = com.ExecuteReader())
                                {
                                    while (reader1.Read())
                                    {
                                        string value = reader1["Purchase"].ToString();
                                        string listid=null;
                                        string listidquery = "SELECT ListID FROM Sales ORDER BY ListID DESC LIMIT 1;";
                                        using (SQLiteCommand com3 = new SQLiteCommand(listidquery, conn))
                                        {
                                            
                                          using(SQLiteDataReader reader3 = com3.ExecuteReader())
                                            {
                                                while (reader3.Read())
                                                {
                                                    listid = reader3["ListID"].ToString();
                                                    string insertquerry = "INSERT INTO SalePurchase(Purchase, SalePurchaseID) VALUES(@purchase, @id)";

                                                    using (SQLiteCommand com2 = new SQLiteCommand(insertquerry, conn))
                                                    {
                                                        com2.Parameters.AddWithValue("@purchase", value);
                                                        com2.Parameters.AddWithValue("@id", listid);
                                                        com2.ExecuteNonQuery();
                                                    }
                                                }
                                            }
                                        }


                                        

                                    }
                                }
                            }

                            MessageBox.Show("Sale recorded and quantity updated successfully.","Success",MessageBoxButton.OK,MessageBoxImage.Information);
                        }
                        else
                        {
                            MessageBox.Show("Item not found when inserting sale.");
                        }
                    }
                }
            }
        }

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {

            if (String.IsNullOrEmpty(itemidsearch.Text))
            {
                MessageBox.Show("Please Insert Item ID", "Reminder", MessageBoxButton.OK,MessageBoxImage.Information);
                return;
            }
            string connectionstring = @"Data Source=MyDatabase.db;Version=3;";

            using(SQLiteConnection con=new SQLiteConnection(connectionstring))
            {
                con.Open();
                int quantity=0;
                string querry1 = "SELECT Quantity FROM Lists WHERE ID=@id";

                using(SQLiteCommand com=new SQLiteCommand(querry1, con))
                {
                    com.Parameters.AddWithValue("@id",itemidsearch.Text);
                    
                    using(SQLiteDataReader reader = com.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            quantity = Convert.ToInt32(reader["Quantity"]);
                        }
                    }
                }

                int update = Convert.ToInt32(addquantity.Text);

                int total = quantity + update;

                string querry2 = " UPDATE Lists SET Quantity=@total WHERE ID=@id";
                using(SQLiteCommand com2=new SQLiteCommand(querry2,con))
                {
                    com2.Parameters.AddWithValue("@total",total);
                    com2.Parameters.AddWithValue("@id", itemidsearch.Text);

                    int n=com2.ExecuteNonQuery();
                    if (n == 0)
                    {
                        MessageBox.Show("Item ID not found!", "Alert", MessageBoxButton.OK,MessageBoxImage.Error);
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Quantity updated", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    
                }
            }
        }
    }
}
