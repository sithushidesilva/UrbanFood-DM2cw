
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    // Class to represent a cart item
    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public Image ProductImage { get; set; }

        public CartItem(int productId, string productName, decimal price, int quantity, Image productImage)
        {
            ProductId = productId;
            ProductName = productName;
            Price = price;
            Quantity = quantity;
            ProductImage = productImage;
        }

        public override string ToString()
        {
            return $"ProductId: {ProductId}, ProductName: {ProductName}, Price: {Price:C}, Quantity: {Quantity}";
        }
    }

    // Static class to hold the centralized cart
    public static class Cart
    {
        // Static list to store cart items
        public static List<CartItem> Items { get; set; } = new List<CartItem>();
    }

    static class Program
    {
        
        [STAThread]
        static void Main()
        {
            // Demonstrate accessing the cart
            Console.WriteLine("Initial cart:");
            PrintCart();

            PrintCart();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SignUpForm());
        }

        static void PrintCart()
        {
            if (Cart.Items.Count == 0)
            {
                Console.WriteLine("Cart is empty.");
            }
            else
            {
                foreach (var item in Cart.Items)
                {
                    Console.WriteLine(item);
                }
            }
        }
    }
}
