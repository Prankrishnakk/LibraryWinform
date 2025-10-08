using LibrarayWindowsForm.Interface;
using LibrarayWindowsForm.Models;
using LibrarayWindowsForm.Repositories;
using LibrarayWindowsForm.Services;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibrarayWindowsForm
{
    public partial class Form1 : Form
    {
        private readonly IBookService _bookService;

        public Form1()
        {
            InitializeComponent();
            var repo = new BookRepository();
            _bookService = new BookService(repo);

            // Optional: Fill textboxes when selecting a row
            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await ReloadGrid();
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            var book = new Book
            {
                Title = txtTitle.Text,
                Author = txtAuthor.Text,
                Year = int.Parse(txtYear.Text)
            };

            await _bookService.AddBookAsync(book);
            MessageBox.Show("Book added!");
            await ReloadGrid();
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a book to update.");
                return;
            }

            int id = (int)dataGridView1.SelectedRows[0].Cells["Id"].Value;

            var book = new Book
            {
                Id = id,
                Title = txtTitle.Text,
                Author = txtAuthor.Text,
                Year = int.Parse(txtYear.Text)
            };

            await _bookService.UpdateBookAsync(book);
            MessageBox.Show("Book updated!");
            await ReloadGrid();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a book to delete.");
                return;
            }

            int id = (int)dataGridView1.SelectedRows[0].Cells["Id"].Value;

            await _bookService.DeleteBookAsync(id);
            MessageBox.Show("Book deleted!");
            await ReloadGrid();
        }

        private async Task ReloadGrid()
        {
            var books = await _bookService.GetAllBooksAsync();
            dataGridView1.DataSource = books;
        }

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                txtTitle.Text = dataGridView1.SelectedRows[0].Cells["Title"].Value.ToString();
                txtAuthor.Text = dataGridView1.SelectedRows[0].Cells["Author"].Value.ToString();
                txtYear.Text = dataGridView1.SelectedRows[0].Cells["Year"].Value.ToString();
            }
        }
    }
}
