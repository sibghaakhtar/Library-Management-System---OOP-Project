using Library_BusinessLayer;
using LibraryManagementSystem.Members;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagementSystem.Books
{
    public partial class frmListBooks : Form
    {
        private DataView _BooksDataView;

        public frmListBooks()
        {
            InitializeComponent();
        }

        private async void _FillGenresInComboBoxAsync()
        {
            DataTable dtGenres = await Task.Run(() => clsGenre.GetAllGenres());

            if (dtGenres == null || dtGenres.Rows.Count == 0 || cbGenre.IsDisposed)
                return;

            foreach (DataRow row in dtGenres.Rows)
            {
                if (row["Genre Name"] != DBNull.Value)
                {
                    string genreName = row["Genre Name"].ToString();
                    if (!cbGenre.IsDisposed)
                    {
                        cbGenre.Invoke((Action)(() => cbGenre.Items.Add(genreName)));
                    }
                }
            }
        }

        private void _RefreshBooksList()
        {
            DataTable dtBooks = clsBook.GetAllBooks();
            _BooksDataView = (dtBooks != null) ? dtBooks.DefaultView : null;
            dgvBooksList.DataSource = _BooksDataView;

            if (cbFilterByOptions.Items.Count > 0 && cbFilterByOptions.SelectedIndex < 0)
            {
                cbFilterByOptions.SelectedIndex = 0;
            }
        }

        private void _FilterBooksList()
        {
            if (_BooksDataView == null)
                return;

            if (string.IsNullOrEmpty(txtFilterValue.Text))
            {
                _BooksDataView.RowFilter = null;
                return;
            }

            if (!_BooksDataView.Table.Columns.Contains(cbFilterByOptions.Text))
            {
                _BooksDataView.RowFilter = null;
                return;
            }

            if (cbFilterByOptions.Text == "Book ID" || cbFilterByOptions.Text == "Quantity")
            {
                if (int.TryParse(txtFilterValue.Text.Trim(), out int numValue))
                {
                    _BooksDataView.RowFilter = string.Format("[{0}] = {1}", cbFilterByOptions.Text, numValue);
                }
                else
                {
                    _BooksDataView.RowFilter = null;
                }
            }
            else
            {
                string safeText = txtFilterValue.Text.Trim().Replace("'", "''");
                _BooksDataView.RowFilter = string.Format("[{0}] LIKE '%{1}%'", cbFilterByOptions.Text, safeText);
            }
        }

        private void frmListBooks_Load(object sender, EventArgs e)
        {
            _FillGenresInComboBoxAsync();

            _RefreshBooksList();
        }

        private void dgvBooksList_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvBooksList.Columns == null || dgvBooksList.ColumnCount == 0)
                return;

            foreach (DataGridViewColumn column in dgvBooksList.Columns)
            {
                if (column != null)
                {
                    column.Width = 150;
                }
            }

            if (dgvBooksList.Columns.Contains("Title") && dgvBooksList.Columns["Title"] != null)
            {
                dgvBooksList.Columns["Title"].Width = 200;
            }

            DataGridViewColumn lastColumn = dgvBooksList.Columns[dgvBooksList.ColumnCount - 1];
            if (lastColumn != null)
            {
                lastColumn.Width = 500;
            }
        }

        private void cbFilterByOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterByOptions.Text == "Genre")
            {
                txtFilterValue.Visible = false;
                cbGenre.Visible = true;
                if (cbGenre.Items.Count > 0 && cbGenre.SelectedIndex < 0)
                {
                    cbGenre.SelectedIndex = 0;
                }
            }
            else
            {
                txtFilterValue.Visible = (cbFilterByOptions.Text != "None");
                txtFilterValue.ResetText();
                txtFilterValue.Focus();
                cbGenre.Visible = false;
                txtFilterValue_TextChanged(null, null);
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _FilterBooksList();
        }

        private void cbGenre_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_BooksDataView == null)
                return;

            switch (cbGenre.Text)
            {
                case "All":
                    _BooksDataView.RowFilter = null;
                    return;
                default:
                    if (_BooksDataView.Table != null && _BooksDataView.Table.Columns.Contains(cbFilterByOptions.Text))
                    {
                        string safeGenre = cbGenre.Text.Replace("'", "''");
                        _BooksDataView.RowFilter =
                            string.Format("[{0}] = '{1}'", cbFilterByOptions.Text, safeGenre);
                    }
                    break;
            }
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterByOptions.Text == "Book ID" || cbFilterByOptions.Text == "Quantity")
                e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar);
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            frmAddUpdateBook frm = new frmAddUpdateBook();
            frm.ShowDialog();
            _RefreshBooksList();
        }

        private void AddBooktoolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAddBook.PerformClick();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvBooksList.CurrentRow == null || dgvBooksList.CurrentRow.Cells[0].Value == null)
                return;

            frmShowBookDetails frm = new frmShowBookDetails(Convert.ToInt32(dgvBooksList.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvBooksList.CurrentRow == null || dgvBooksList.CurrentRow.Cells[0].Value == null)
                return;

            if (MessageBox.Show("Are you sure you want to delete this book ?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            int BookID = Convert.ToInt32(dgvBooksList.CurrentRow.Cells[0].Value);

            if (!clsBook.IsBookExist(BookID))
            {
                MessageBox.Show($"No book with ID = {BookID} was found in the system !", "Not Found !", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (clsBook.DeleteBook(BookID))
            {
                MessageBox.Show("Book has been deleted successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _RefreshBooksList();
            }
            else
                MessageBox.Show("Book is not deleted due to data connected to it.", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvBooksList.CurrentRow == null || dgvBooksList.CurrentRow.Cells[0].Value == null)
                return;

            frmAddUpdateBook frm = new frmAddUpdateBook(Convert.ToInt32(dgvBooksList.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            _RefreshBooksList();
        }

        private void addNewCopyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvBooksList.CurrentRow == null || dgvBooksList.CurrentRow.Cells[0].Value == null)
                return;

            if (MessageBox.Show("Are you sure you want to add new copy of this book ?", "Confirm",
               MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            int bookId = Convert.ToInt32(dgvBooksList.CurrentRow.Cells[0].Value);
            clsBook book = clsBook.Find(bookId);

            if (book == null || !clsBook.IsBookExist(book.BookID))
            {
                MessageBox.Show($"No book with ID = {bookId} was found in the system !", "Not Found !", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int? copyID = book.AddCopy();

            if (copyID.HasValue)
            {
                MessageBox.Show($"A new copy of this book has been added successfully with copyID : {copyID}", "Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _RefreshBooksList();
            }
            else
                MessageBox.Show("Error occured during this operation", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void showBookCopiesListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvBooksList.CurrentRow == null || dgvBooksList.CurrentRow.Cells[0].Value == null)
                return;

            frmShowBookCopies frm = new frmShowBookCopies(Convert.ToInt32(dgvBooksList.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            _RefreshBooksList();
        }
    }
}