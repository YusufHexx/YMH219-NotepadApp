using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NotePad
{
    public partial class Form1 : Form
    {
        private List<Not> _tumNotlar = new List<Not>();
        private readonly DosyaYoneticisi _dosyaYonetici = new DosyaYoneticisi();
        private Not _seciliNot = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            
        }
    }
}
