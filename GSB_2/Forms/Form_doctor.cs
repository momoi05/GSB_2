using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GSB_2.DAO;
using GSB_2.Models;

namespace GSB_2.Forms
{
    public partial class Form_doctor : Form
    {
        public Form_doctor()
        {
            InitializeComponent();

            MedicineDAO medicineDAO = new MedicineDAO();
            List<Medicine> medList = medicineDAO.GetAllMedicine();

            this.dataGridView_doctorListMed.DataSource = medList;
        }
    }
}
