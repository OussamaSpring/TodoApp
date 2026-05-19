using MyApp.Core.Enums;
using MyApp.Presentation.Views.Interfaces;
using MyApp.UseCases.TodoItems.DTOs;
using MyApp.UseCases.TodoItems.Interfaces;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using TodoApp.Presentation.Presenters;

namespace MyApp.Presentation.Views.Forms
{
    public partial class TodoForm : Form, ITodoView
    {
        #region Fields
        private readonly TodoPresenter _presenter;
        #endregion

        #region Constructor
        public TodoForm(ITodoService service)
        {
            InitializeComponent();

            _presenter = new TodoPresenter(this, service);

            btn_discard.Click += btnDiscard_Click;
            tsmiUpdate.Click += tsmiUpdate_Click;
            btn_discard.Text = "Discard";
            MouseDown += TodoForm_MouseDown;
            label1.MouseDown += TodoForm_MouseDown;
            flowLayoutPanel1.MouseDown += TodoForm_MouseDown;

            SetAddMode();
        }

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        public event EventHandler LoadTodos;

        public event EventHandler<int> TodoSelected;

        public event EventHandler AddTodo;

        public event EventHandler UpdateTodo;

        public event EventHandler DeleteTodo;
        #endregion

        #region View Properties
        public int TodoId
        {
            get
            {
                return int.Parse(lbId.Text);
            }
        }
        public string TodoTitle => txtTitle.Text;

        public string TodoDescription => txtDescription.Text;

        public PriorityLevel Priority { 
            get
            {
                if (Enum.TryParse<PriorityLevel>(cbPriority.SelectedItem?.ToString(), out var priority))
                {
                    return priority;
                }
                return PriorityLevel.Low; // Default value
            }
        }

        public bool IsCompleted => chbCompleted.Checked;

        public DateTime? DueDate => dtpDueDate.Value;

        private void TodoForm_Load(object sender, EventArgs e)
        {
            LoadTodos?.Invoke(this, EventArgs.Empty);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddTodo?.Invoke(this, EventArgs.Empty);
            ClearInputFields();
            SetAddMode();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            UpdateTodo?.Invoke(this, EventArgs.Empty);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteTodo?.Invoke(this, EventArgs.Empty);
            ClearInputFields();
            SetAddMode();
        }

        private void tsmiUpdate_Click(object sender, EventArgs e)
        {
            var selectedId = GetSelectedTodoId();
            if (!selectedId.HasValue)
                return;

            TodoSelected?.Invoke(this, selectedId.Value);
            SetEditMode();
        }

        private void btnDiscard_Click(object sender, EventArgs e)
        {
            ClearInputFields();
            SetAddMode();
        }


        private void pb_close_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void pb_minimize_Click(object sender, EventArgs e)
        {
            MinimizeBox = true;
            WindowState = FormWindowState.Minimized;
        }
        #endregion

        #region View Methods
        public void DisplayTodos(IEnumerable<TodoItemDto> todos)
        {
            dgvTodos.Rows.Clear();

            foreach (var item in todos)
            {
                dgvTodos.Rows.Add(
                    item.Id,
                    item.Title,
                    item.Priority.ToString(),
                    item.IsCompleted
                );
            }
        }

        public void FillInputFields(UpdateTodoItemDto todo)
        {
            if (todo == null)
                return;
            lbId.Text = todo.Id.ToString();
            txtTitle.Text = todo.Title;
            txtDescription.Text = todo.Description;
            cbPriority.SelectedItem = todo.Priority.ToString();
            chbCompleted.Checked = todo.IsCompleted;
            dtpDueDate.Value = todo.DueDate ?? DateTime.Now;
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }
        #endregion

        #region Drag Handling
        private void TodoForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            ReleaseCapture();
            SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
        }
        #endregion

        #region Helpers
        private void SetAddMode()
        {
            btn_add.Visible = true;
            btn_update.Visible = false;
            btn_delete.Visible = false;
        }

        private void SetEditMode()
        {
            btn_add.Visible = false;
            btn_update.Visible = true;
            btn_delete.Visible = true;
        }

        private int? GetSelectedTodoId()
        {
            var row = dgvTodos.SelectedRows.Count > 0 ? dgvTodos.SelectedRows[0] : null;
            if (row == null || row.Cells.Count == 0)
                return null;

            var value = row.Cells[0].Value;
            if (value == null)
                return null;

            if (int.TryParse(value.ToString(), out var id))
                return id;

            return null;
        }

        private void ClearInputFields()
        {
            lbId.Text = "??";
            txtTitle.Text = string.Empty;
            txtDescription.Text = string.Empty;
            cbPriority.SelectedIndex = cbPriority.Items.Count > 0 ? 0 : -1;
            chbCompleted.Checked = false;
            dtpDueDate.Value = DateTime.Now;
        }
        #endregion
    }
}