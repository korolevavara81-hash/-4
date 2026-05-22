using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace лаба4
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }
}
public class StockItem
{
    public string Name { get; set; }
    public int Quantity { get; set; }
    public string Category { get; set; }

    public override string ToString()
    {
        return $"{Name} | {Category} | {Quantity} шт.";
    }
}
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WarehouseApp
{
    public partial class Form1 : Form
    {
        List<StockItem> items = new List<StockItem>();

        public Form1()
        {
            InitializeComponent();

            cbCategory.Items.Add("Еда");
            cbCategory.Items.Add("Техника");
            cbCategory.Items.Add("Одежда");
        }

        void UpdateList(List<StockItem> source)
        {
            listBoxItems.Items.Clear();

            foreach (var item in source)
            {
                listBoxItems.Items.Add(item);
            }

            UpdateStats(source);
        }

        void UpdateStats(List<StockItem> source)
        {
            int total = 0;

            foreach (var item in source)
            {
                total += item.Quantity;
            }

            lblTotal.Text = "Всего товаров: " + total;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            StockItem item = new StockItem();

            item.Name = txtName.Text;
            item.Quantity = Convert.ToInt32(txtQuantity.Text);
            item.Category = cbCategory.SelectedItem?.ToString();

            items.Add(item);

            UpdateList(items);
        }

        private void btnDeficit_Click(object sender, EventArgs e)
        {
            var lowStock = items.Where(x => x.Quantity < 3).ToList();
            UpdateList(lowStock);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text.ToLower();

            var filtered = items
                .Where(x => x.Name.ToLower().Contains(search))
                .ToList();

            UpdateList(filtered);
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            if (listBoxItems.SelectedIndex == -1) return;

            StockItem item = (StockItem)listBoxItems.SelectedItem;
            item.Quantity++;

            UpdateList(items);

            CheckWarning(item);
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            if (listBoxItems.SelectedIndex == -1) return;

            StockItem item = (StockItem)listBoxItems.SelectedItem;

            if (item.Quantity > 0)
                item.Quantity--;

            UpdateList(items);

            CheckWarning(item);
        }

        void CheckWarning(StockItem item)
        {
            if (item.Quantity < 5)
            {
                lblTotal.ForeColor = Color.Red;
                lblTotal.Text = "СРОЧНО ТРЕБУЕТСЯ ЗАКУПКА!";
            }
            else
            {
                lblTotal.ForeColor = Color.Black;
            }
        }
    }
}
