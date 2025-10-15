using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace LR3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MemoryStatus status = MemoryStatus.CreateInstance();
            uint MemoryLoad = status.MemoryLoad;
            ulong TotalPhys = status.TotalPhys;
            ulong AvialPhys = status.AvialPhys;
            ulong TotalPageFile = status.TotalPageFile;
            ulong AvialPageFile = status.AvialPageFile;
            ulong TotalVirtual = status.TotalVirtual;
            ulong AvialVirtual = status.AvialVirtual;
            ulong AvialExtendetVirtual = status.AvialExtendetVirtual;
            listBox1.Items.Add("1 Всего физической памяти- " + TotalPhys / 1024 / 1024 + "MB");
            listBox1.Items.Add("2 Объем физической памяти, доступный в данный момент- " + AvialPhys / 1024 / 1024 + "MB");
            listBox1.Items.Add("3 Всего файл подкачки" + TotalPageFile / 1024 / 1024 + "MB");
            listBox1.Items.Add("4 Объем файла подкачки, доступный в данный момент" + AvialPageFile / 1024 / 1024 + "MB");
            listBox1.Items.Add("5 Всего памяти-" + TotalVirtual / 1024 / 1024 + "MB");
            listBox1.Items.Add("6 Объем памяти, доступный в данный момент-" + AvialVirtual / 1024 / 1024 + "MB");
            listBox1.Items.Add("7 Используется памяти данным процессом: " + MemoryLoad + "байт");

            List<ulong> statuses = new List<ulong>() { TotalPhys, TotalPhys, TotalPageFile, AvialPageFile, TotalVirtual, AvialVirtual, MemoryLoad };
            chart1.Series["Series1"].ChartType = SeriesChartType.Pie; 
            chart1.Series["Series1"].Points.DataBindY(statuses);
        }
    }
}
