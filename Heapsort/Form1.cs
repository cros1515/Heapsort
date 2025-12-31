using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Heapsort
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnMaxHeap_Click(object sender, EventArgs e)
        {
            int[] arr = txtInput.Text
                .Split(',')
                .Select(x => int.Parse(x.Trim()))
                .ToArray();

            HeapSortMax(arr);

            txtResultado.Text = string.Join(", ", arr);
        }

        private void btnMinHeap_Click(object sender, EventArgs e)
        {
            int[] arr = txtInput.Text
                .Split(',')
                .Select(x => int.Parse(x.Trim()))
                .ToArray();

            HeapSortMin(arr);

            txtResultado.Text = string.Join(", ", arr);
        }
        private void HeapifyMax(int[] arr, int n, int i)
        {
            int largest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < n && arr[left] > arr[largest])
                largest = left;

            if (right < n && arr[right] > arr[largest])
                largest = right;

            if (largest != i)
            {
                int temp = arr[i];
                arr[i] = arr[largest];
                arr[largest] = temp;

                HeapifyMax(arr, n, largest);
            }
        }
        private void HeapSortMax(int[] arr)
        {
            int n = arr.Length;

            for (int i = n / 2 - 1; i >= 0; i--)
                HeapifyMax(arr, n, i);

            for (int i = n - 1; i > 0; i--)
            {
                int temp = arr[0];
                arr[0] = arr[i];
                arr[i] = temp;

                HeapifyMax(arr, i, 0);
            }
        }
        private void HeapifyMin(int[] arr, int n, int i)
        {
            int smallest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < n && arr[left] < arr[smallest])
                smallest = left;

            if (right < n && arr[right] < arr[smallest])
                smallest = right;

            if (smallest != i)
            {
                int temp = arr[i];
                arr[i] = arr[smallest];
                arr[smallest] = temp;

                HeapifyMin(arr, n, smallest);
            }
        }
        private void HeapSortMin(int[] arr)
        {
            int n = arr.Length;

            for (int i = n / 2 - 1; i >= 0; i--)
                HeapifyMin(arr, n, i);

            for (int i = n - 1; i > 0; i--)
            {
                int temp = arr[0];
                arr[0] = arr[i];
                arr[i] = temp;

                HeapifyMin(arr, i, 0);
            }
        }

    }
}
