using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtbox_TextChanged(object sender, EventArgs e)
        {


        }

        private void button1_Click(object sender, EventArgs e)
        {
            var name = txtbox.Text;
            lstbox.Items.Add(name);
            txtbox.Text = string.Empty;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            var index = lstbox.SelectedIndex;
            lstbox.Items.RemoveAt(index);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            lstbox.Items.Clear();
        }

        private void lstbox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}