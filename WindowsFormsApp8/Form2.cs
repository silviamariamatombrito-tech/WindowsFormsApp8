using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp8
{
	public partial class Form2 : Form
	{
		public Form2()
		{
			InitializeComponent();
		}

		private void button2_Click(object sender, EventArgs e)
		{
			int num1 = int.Parse(textnum1.Text);
			int num2 = int.Parse(textnum2.Text);
			int num3 = int.Parse(textnum3.Text);
			MessageBox.Show("el resultado de la suma es" + suma)
		}
	}
}
