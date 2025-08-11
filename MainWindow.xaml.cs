using FluentFTP;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Path = System.Windows.Shapes.Path;

namespace FTP_Client_V2
{
    
    
    //An object of this class is created when a connection succeeds  
    //This class is supposed to be the UI between the client and server for the User
    //The file-explorer for the client is currently not implemented yet
    //reworking the UI to be more resizeable
    
    public partial class MainWindow : Window
    {
        private Controller MyController { get; set; }


        public MainWindow(Controller parentController)
        {
            MyController = parentController;
            InitializeComponent();
        }
        
        public void Start(FtpListItem[] startingList)
        {
            
            this.dataGrid_left.ItemsSource = startingList;
            //this.dataGrid_right.ItemsSource = ???; FileExplorer oder sowas?
            this.Show();
            Console.WriteLine("Test");
        }
        
        public void InsertItemInGrid(FtpListItem[] listToInsert, DataGrid location)
        {
            location.ItemsSource = listToInsert; //DataGrid ChangedSource oder sowas noch
            Console.WriteLine("InsertedItemInGrid");
            
        }

        
        public bool IsPathValidRootedLocal(String pathString) { //Supposed to check if the String entered in the TextBox has correct syntax to prevent crashing
            if (pathString == "")
            {
                return true;
            }
            try
            {
                bool fullPath = System.IO.Path.Exists(pathString);
                Console.WriteLine("isValid " + fullPath);
                return fullPath;
            }
            catch (Exception e)
            {
                return false;
            }
             
        }
        
        
        private void TextBoxRight_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                //Tu was
                GetListing(Pfad_rechts_box.Text);


            }
        }

        private FtpListItem[] GetListing(string path = "")
        {
            bool status = true;// IsPathValidRootedLocal(path);
            
            if (path == "" || path == "/")
            {
                FtpListItem[] retDirectory = MyController.GetDirectoryListing();
                Console.WriteLine("Ent Default");
                return retDirectory;
            }
            else
            {
                if (status == true)
                { 
                    FtpListItem[] retDirectory = MyController.GetDirectoryListing(path);
                    return retDirectory;
                }
                else
                {
                    Console.WriteLine("Path is incorrect");
                }  
            }
            Console.WriteLine("Null");
            return null;
        }
        private void TextBoxRight_TextChanged(object sender, TextChangedEventArgs e)
        {
            Console.WriteLine(sender.ToString());
            if (sender is DataGrid) //Änderung im Textfeld
            {
                
            }
        }
        
        private void DataGridRight_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Console.WriteLine(e);
        }

        
        private void TextBoxLeft_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                //Tu was
                Console.WriteLine("Enter Links");
                
                InsertItemInGrid(GetListing(Pfad_links_box.Text), dataGrid_left);

            }
        }
        
        private void TextBoxLeft_TextChanged(object sender, TextChangedEventArgs e)
        {
        }
        private void DataGridLeft_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }

        private void DataGrid_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is DataGrid)
            {
                if (this.dataGrid_left.SelectedItem is FtpListItem)
                {
                    FtpListItem selectedItem = (FtpListItem)this.dataGrid_left.SelectedItem;
                    if (selectedItem.Type == FtpObjectType.Directory)
                    {
                        Pfad_links_box.Text = selectedItem.FullName;
                        FtpListItem[] list = GetListing(selectedItem.FullName);
                        if (sender is DataGrid && sender != null)
                        {
                            InsertItemInGrid(list, sender as DataGrid);    
                        }
                        else
                        {
                            Console.WriteLine("Ist NULL");
                        }
                        
                        
                    }
                    else
                    {
                        Console.WriteLine("Enter hier");
                        //Somehow opening the selected file?
                        //Copying it?
                        
                    }
                        
                    Console.WriteLine(selectedItem.FullName);

                }
            }
        }
    }
}
