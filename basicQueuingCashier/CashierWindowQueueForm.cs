using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace basicQueuingCashier
{

    public partial class CashierWindowQueueForm : Form
    {
        Timer timer = new Timer();

        private CustomerView updatingForm;
        public  CashierWindowQueueForm()
        {
            InitializeComponent();

            timer.Interval = (1 * 1000);
            timer.Tick += new EventHandler(timer1_Tick); 
            timer.Start();

            updatingForm = new CustomerView();
            updatingForm.Show();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            DisplayCashierQueue(CashierClass.CashierQueue);
        }

        public void DisplayCashierQueue(IEnumerable CashierList)
        {
            listCashierQueue.Items.Clear();
            foreach (Object obj in CashierList)
            {
                listCashierQueue.Items.Add(obj.ToString());
            }

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            
            if (listCashierQueue.Items.Count > 0)
            {
                string remove = CashierClass.CashierQueue.Dequeue();
                updatingForm.UpdateNowServing(remove);
                DisplayCashierQueue(CashierClass.CashierQueue);

            }
            else 
            {
                MessageBox.Show("there's nothing on queue", "Error", MessageBoxButtons.OK);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            DisplayCashierQueue(CashierClass.CashierQueue);
        }
    }
}
