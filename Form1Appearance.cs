using System.Drawing;
using System.Windows.Forms;

namespace Дипломочка
{
    public partial class Form1
    {
        private void ApplyStyles()
        {
            // Main backgrounds
            BackColor = Color.FromArgb(243, 246, 250);

            panelMenu.BackColor = Color.FromArgb(27, 39, 56);
            panelMain.BackColor = Color.FromArgb(243, 246, 250);
            panelIncome.BackColor = Color.FromArgb(243, 246, 250);
            panelExpense.BackColor = Color.FromArgb(243, 246, 250);
            panelCategories.BackColor = Color.FromArgb(243, 246, 250);

            // Sidebar buttons
            foreach (Control control in panelMenu.Controls)
            {
                if (control is Button button)
                {
                    StyleMenuButton(button);
                }
            }

            // Page titles
            StyleTitle(lblMain);
            StyleTitle(lblProducts);
            StyleTitle(lblIncome);
            StyleTitle(lblExpense);
            StyleTitle(lblHistory);

            // Dashboard cards
            StyleCard(frameProducts);
            StyleCard(frameCategories);
            StyleCard(frameStock);

            // Dashboard statistics
            StyleCount(lblProductsCount);
            StyleCount(lblCategoriesCount);
            StyleCount(lblLowStockCount);

            // Card descriptions
            lblProductsText.ForeColor = Color.FromArgb(107, 114, 128);
            lblCategoriesText.ForeColor = Color.FromArgb(107, 114, 128);
            lblLowStockText.ForeColor = Color.FromArgb(107, 114, 128);

            // DataGridViews
            StyleGrid(dgvProducts);
            StyleGrid(dgvOperations);
            StyleGrid(dgvHistory);
            StyleGrid(dgvCategories);

            // Income and Expense cards
            StyleFormPanel(frameRegIncome);
            StyleFormPanel(frameRegExpense);

            // Income and Expense section titles
            StyleTitle(lblIncomeTitle);
            StyleTitle(lblExpenseTitle);

            // Income and Expense labels
            StyleFormLabel(lblIncomeProduct);
            StyleFormLabel(lblIncomeQuantity);

            StyleFormLabel(lblExpenseProduct);
            StyleFormLabel(lblExpenseQuantity);

            // Income and Expense inputs
            StyleComboBox(cmbIncomeProduct);
            StyleComboBox(cmbExpenseProduct);

            StyleNumericUpDown(numIncomeQuantity);
            StyleNumericUpDown(numExpenseQuantity);

            // Registration buttons
            StyleActionButton(btnRegisterIncome, false);
            StyleActionButton(btnRegisterExpense, true);

            // Categories buttons
            StyleActionButton(btnAddCategory, false);
            StyleActionButton(btnDeleteCategory, true);
        }

        // Sidebar button style
        private void StyleMenuButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;

            button.BackColor = Color.FromArgb(27, 39, 56);
            button.ForeColor = Color.White;

            button.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(47, 65, 88);

            button.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(59, 130, 246);

            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(12, 0, 0, 0);

            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;
        }

        // Page title colors
        private void StyleTitle(Label label)
        {
            label.ForeColor = Color.FromArgb(30, 41, 59);
        }

        // Dashboard statistics colors
        private void StyleCount(Label label)
        {
            label.ForeColor = Color.FromArgb(37, 99, 235);
        }

        // Dashboard card style
        private void StyleCard(Panel panel)
        {
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Padding = new Padding(8);
        }

        // Income and Expense card style
        private void StyleFormPanel(Panel panel)
        {
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.FixedSingle;
        }

        // Form label colors
        private void StyleFormLabel(Label label)
        {
            label.ForeColor = Color.FromArgb(71, 85, 105);
        }

        // ComboBox style
        private void StyleComboBox(ComboBox comboBox)
        {
            comboBox.BackColor = Color.White;
            comboBox.ForeColor = Color.FromArgb(30, 41, 59);
            comboBox.FlatStyle = FlatStyle.Flat;
        }

        // NumericUpDown style
        private void StyleNumericUpDown(NumericUpDown numeric)
        {
            numeric.BackColor = Color.White;
            numeric.ForeColor = Color.FromArgb(30, 41, 59);
            numeric.BorderStyle = BorderStyle.FixedSingle;
        }

        // Action buttons
        // false = blue, true = red
        private void StyleActionButton(Button button, bool isDelete)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;

            if (isDelete)
            {
                button.BackColor = Color.FromArgb(220, 38, 38);

                button.FlatAppearance.MouseOverBackColor =
                    Color.FromArgb(185, 28, 28);

                button.FlatAppearance.MouseDownBackColor =
                    Color.FromArgb(153, 27, 27);
            }
            else
            {
                button.BackColor = Color.FromArgb(37, 99, 235);

                button.FlatAppearance.MouseOverBackColor =
                    Color.FromArgb(29, 78, 216);

                button.FlatAppearance.MouseDownBackColor =
                    Color.FromArgb(30, 64, 175);
            }

            button.ForeColor = Color.White;
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;
        }

        // Universal DataGridView style
        private void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;

            grid.GridColor = Color.FromArgb(226, 232, 240);

            grid.EnableHeadersVisualStyles = false;

            // Column headers
            grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(37, 52, 72);

            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            grid.ColumnHeadersHeight = 44;

            grid.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Cells
            grid.DefaultCellStyle.ForeColor =
                Color.FromArgb(30, 41, 59);

            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            grid.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(30, 41, 59);

            grid.DefaultCellStyle.Padding =
                new Padding(8, 4, 8, 4);

            // Alternating rows
            grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);

            // Row settings
            grid.RowTemplate.Height = 42;
            grid.RowHeadersVisible = false;

            grid.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            // Selection
            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.MultiSelect = false;

            // Columns
            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Editing
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;

            grid.Cursor = Cursors.Default;
        }

        // Compatibility method for Categories
        private void StyleCategoriesGrid()
        {
            StyleGrid(dgvCategories);
        }
    }
}


