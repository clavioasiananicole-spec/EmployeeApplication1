using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeNameSpace;

namespace EmployeeApplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnComputeSalary_Click(object sender, EventArgs e)
        {
            try
            {
                PartTimeEmployee employee =
                    new PartTimeEmployee(
                        txtFirstName.Text,
                        txtLastName.Text,
                        txtDepartment.Text,
                        txtJobTitle.Text);

                int hoursWorked = Convert.ToInt32(txtTotalHoursWorked.Text);

                double ratePerHour = Convert.ToDouble(txtRatePerHour.Text);

                employee.computeSalary (hoursWorked, ratePerHour);


                lblFirstName.Text = employee.FirstName;
                lblLastName.Text = employee.LastName;
                lblBasicSalary.Text = employee.getSalary().ToString("N2");
            }
            catch {
                MessageBox.Show(
                    "Please enter valid inputs.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

            }
        }
    }
}
