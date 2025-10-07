using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CafeShopManagementSystem
{
    public partial class CashierCustomerForm: UserControl
    {

        public CashierCustomerForm()
        {
            InitializeComponent();

            displayCustomerData();

        }

        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;



            }
            displayCustomerData();
        }

        public void displayCustomerData()
        {
            CustomerData cData = new CustomerData();

            List<CustomerData> listData = cData.allCustomersData();

            datGridView1.DataSource = listData;
        }


        private void cashierOrderForm_menuTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

    }
}
