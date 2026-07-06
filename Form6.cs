using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ITECMANAGEMENT
{
    public partial class Form6 : Form
    {
        private ImageList imageList; // Image list for icons

        public Form6()
        {
            InitializeComponent();
            InitializeComboBox();
        }

        private void InitializeComboBox()
        {
            // Add items
            comboBox1.Items.Add("Competition 1");
            comboBox1.Items.Add("Competition 2");
            comboBox1.Items.Add("Competition 3");

            // Set placeholder
            comboBox1.Text = "Enter Competition Name";
            comboBox1.ForeColor = Color.Gray;

            // Improve styling
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Font = new Font("Poppins", 12, FontStyle.Regular);
            comboBox1.BackColor = Color.White;
            comboBox1.FlatStyle = FlatStyle.Popup;

            // Set DrawMode for custom drawing
            comboBox1.DrawMode = DrawMode.OwnerDrawFixed;
            comboBox1.ItemHeight = 30; // Increase height for icons

            // Load icons
            imageList = new ImageList();
            imageList.Images.Add(Image.FromFile("medal.png"));  // First icon
            imageList.Images.Add(Image.FromFile("trophy.png")); // Second icon
            imageList.Images.Add(Image.FromFile("star.png"));   // Third icon

            // Assign DrawItem event
            comboBox1.DrawItem += ComboBox1_DrawItem;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox1.ForeColor = Color.Black; // Change color on selection
        }

        private void ComboBox1_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            e.DrawBackground();

            // Select an icon from the image list
            Image icon = imageList.Images[e.Index % imageList.Images.Count];

            // Draw the icon and text
            e.Graphics.DrawImage(icon, e.Bounds.Left, e.Bounds.Top, 20, 20);
            e.Graphics.DrawString(comboBox1.Items[e.Index].ToString(),
                comboBox1.Font, Brushes.Black, e.Bounds.Left + 25, e.Bounds.Top);

            e.DrawFocusRectangle();
        }
    }
}
