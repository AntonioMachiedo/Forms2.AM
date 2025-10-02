using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace Forms2.AM
{
    public class FormPrijava : Form
    {
        Button FirstButton = new Button();
        TextBox FirstTextBox = new TextBox();
        TextBox SecondTextBox = new TextBox();
        public FormPrijava()
        {
            this.Text = "Prijava";
            this.Size = new System.Drawing.Size(640, 480);
            FirstButton.Text = "Prijava";
            FirstButton.Location = new System.Drawing.Point(100, 100);
            FirstTextBox.Location = new System.Drawing.Point(20, 30);
            FirstTextBox.Text = "Upiši korisničko ime";
            SecondTextBox.Location = new System.Drawing.Point(20, 60);
            SecondTextBox.Text = "Upiši lozinku";
            this.Controls.Add(FirstButton);
            this.Controls.Add(FirstTextBox);
            this.Controls.Add(SecondTextBox);

            FirstButton.Click += FirstButton_Click;
        }

        private void FirstButton_Click(object sender, EventArgs e)
        {
            if (FirstTextBox.Text == "antonio.machiedo" && SecondTextBox.Text == "1234")
            {
                MessageBox.Show("Prijava Uspješna");
            }
            else
            {
                MessageBox.Show("Prijava Neuspješna");
            }
}
    }
}