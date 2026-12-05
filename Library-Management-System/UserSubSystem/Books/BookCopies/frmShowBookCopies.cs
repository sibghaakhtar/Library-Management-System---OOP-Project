using Library_BusinessLayer;
using LibraryManagementSystem.Books.BookCopies;
using LibraryManagementSystem.Members.UserControls;
using LibraryManagementSystem.Reservations;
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
    public partial class frmShowBookCopies : Form
    {
        private int? _BookID = null;

        public frmShowBookCopies(int? bookID)
        {
            InitializeComponent();
            _BookID = bookID;
        }

        private bool _TryGetSelectedBookCopyID(out int bookCopyID)
        {
            bookCopyID = 0;

            if (dgvBookCopiesList.CurrentRow == null || dgvBookCopiesList.CurrentRow.Cells.Count == 0)
                return false;

            object cellValue = dgvBookCopiesList.CurrentRow.Cells[0].Value;
            if (cellValue == null || cellValue == DBNull.Value)
                return false;

            return int.TryParse(cellValue.ToString(), out bookCopyID);
        }

        private void frmShowBookCopies_Load(object sender, EventArgs e)
        {
            if (!clsBook.IsBookExist(_BookID))
            {
                MessageBox.Show($"No book with ID = {_BookID} was found in the system !", "Not Found !", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ucBookCard1.LoadBookData(_BookID);
            dgvBookCopiesList.DataSource = clsBookCopy.GetAllBookCopies(_BookID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!_TryGetSelectedBookCopyID(out int bookCopyID))
                return;

            frmShowBookCopyDetails frm = new frmShowBookCopyDetails(bookCopyID);
            frm.ShowDialog();
        }

        private void dgvBookCopiesList_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvBookCopiesList.Columns == null)
                return;

            foreach (DataGridViewColumn column in dgvBookCopiesList.Columns)
            {
                if (column != null)
                {
                    column.Width = 300;
                }
            }
        }

        private void showCopyBorrowingsHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!_TryGetSelectedBookCopyID(out int bookCopyID))
                return;

            frmShowBookCopyBorrowingsHistory frm = new frmShowBookCopyBorrowingsHistory(bookCopyID);
            frm.ShowDialog();
        }

        private void showCopyReservationsHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!_TryGetSelectedBookCopyID(out int bookCopyID))
                return;

            frmShowBookCopyReservationsHistory frm = new frmShowBookCopyReservationsHistory(bookCopyID);
            frm.ShowDialog();
        }
    }
}