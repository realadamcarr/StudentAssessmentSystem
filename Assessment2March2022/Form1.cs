using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentAS
{
    // This is the main form of the application - the Assignment System UI
    public partial class Form1 : Form
    {
        // Data storage and binding fields
        private readonly List<Assignment> _all = new List<Assignment>();      // Master list - stores all assignments
        private readonly BindingList<Assignment> _view = new BindingList<Assignment>(); // Filtered view - what's shown in grid
        private readonly BindingSource _bs = new BindingSource();            // Data binding helper for DataGridView

        // Constructor - sets up the form and wires up event handlers
        public Form1()
        {
            InitializeComponent();           // Initialize UI controls (from designer)
            Load += Form1_Load;             // Wire up form load event
            btnAdd.Click += BtnAdd_Click;   // Wire up Add button click event
            btnShow.Click += BtnShow_Click; // Wire up Show button click event
        }

        // Event handler for "Show" button - filters assignments by due date
        private void BtnShow_Click(object sender, EventArgs e)
        {
            // Validate user input for number of days
            if (!int.TryParse(txtNextDays.Text.Trim(), out int days) || days < 0)
            {
                MessageBox.Show("Please enter a valid non-negative number of days.",
                    "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNextDays.Focus();
                txtNextDays.SelectAll();
                return;
            }

            // Show assignments due within the specified number of days
            ShowDueWithinDays(days);
        }

        // Filters and displays assignments due within the specified number of days
        private void ShowDueWithinDays(int days)
        {
            var start = DateTime.Today;              // Start from today
            var end = start.AddDays(days);          // End date = today + specified days

            // Filter assignments that are due within the date range
            var range = _all.Where(a => a.Due.Date >= start && a.Due.Date <= end);
            ApplyFilters(range); // Apply the filter and refresh the grid
        }

        // Event handler for "Add Assignment" button - opens the add assignment dialog
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            // Create and show the add assignment form as a modal dialog
            using (var dlg = new AddAssignmentForm())
            {
                // If user clicks OK and creates a new assignment
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.NewAssignment != null)
                {
                    _all.Add(dlg.NewAssignment);    // Add to master list
                    ApplyFilters();                 // Refresh the grid
                }
            }
        }

        // Helper method to get the assignment object from a DataGridView row
        private Assignment GetAssignmentAtRow(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= DGVAssignments.Rows.Count) return null;
            return DGVAssignments.Rows[rowIndex].DataBoundItem as Assignment;
        }

        // Creates a unique name for copied assignments
        private string MakeCopyName(string baseName)
        {
            // Start with "baseName (Copy)"
            string candidate = baseName + " (Copy)";
            int i = 2;
            // Get all existing assignment names for comparison
            var existing = new HashSet<string>(_all.Select(a => a.Name), StringComparer.OrdinalIgnoreCase);
            
            // If name already exists, try "baseName (Copy 2)", "baseName (Copy 3)", etc.
            while (existing.Contains(candidate))
            {
                candidate = $"{baseName} (Copy {i})";
                i++;
            }
            return candidate;
        }

        // Creates a duplicate of an assignment with a unique name
        private Assignment DuplicateAssignment(Assignment original)
        {
            // Use the Clone method from Assignment class
            var clone = (Assignment)original.Clone();
            clone.Name = MakeCopyName(original.Name);  // Give it a unique name
            return clone;
        }

        // Selects a specific assignment row in the DataGridView
        private void SelectRowByAssignment(Assignment target)
        {
            // Loop through all rows to find the one with the target assignment
            foreach (DataGridViewRow r in DGVAssignments.Rows)
            {
                if (ReferenceEquals(r.DataBoundItem, target))
                {
                    r.Selected = true;                                      // Select the row
                    DGVAssignments.CurrentCell = r.Cells[0];               // Set current cell
                    DGVAssignments.FirstDisplayedScrollingRowIndex = r.Index; // Scroll to make it visible
                    break;
                }
            }
        }

        // Form Load event - sets up the DataGridView and loads initial data
        private void Form1_Load(object sender, EventArgs e)
        {
            // Configure DataGridView basic settings FIRST
            DGVAssignments.AutoGenerateColumns = false;                    // We'll define columns manually
            DGVAssignments.AllowUserToAddRows = false;                    // Don't allow adding rows directly
            DGVAssignments.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Select entire rows
            DGVAssignments.MultiSelect = false;                          // Only one row at a time

            // Clear any existing columns
            DGVAssignments.Columns.Clear();

            // Define columns manually to match Assignment properties
            DGVAssignments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Assignment.Name),    // Binds to Assignment.Name property
                HeaderText = "Name",
                Width = 150
            });
            DGVAssignments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Assignment.Subject), // Binds to Assignment.Subject property
                HeaderText = "Subject",
                Width = 120
            });
            DGVAssignments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Assignment.Due),     // Binds to Assignment.Due property
                HeaderText = "Due",
                Width = 100,
                DefaultCellStyle = { Format = "d" }            // Format as short date
            });
            DGVAssignments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Assignment.Description), // Binds to Assignment.Description property
                HeaderText = "Description",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill // Takes remaining space
            });
            DGVAssignments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Assignment.PercentCompleted), // Binds to Assignment.PercentCompleted property
                HeaderText = "% Complete",
                Width = 90
            });
            DGVAssignments.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = nameof(Assignment.Completed), // Binds to Assignment.Completed property
                HeaderText = "Completed",
                Width = 90
            });

            // Add button columns for actions
            var colCopy = new DataGridViewButtonColumn
            {
                Name = "colCopy",                           // Name used to identify this column in click events
                HeaderText = "",                           // No header text
                Text = "Copy",                            // Button text
                UseColumnTextForButtonValue = true,       // Use "Copy" text for all buttons in this column
                Width = 70
            };
            DGVAssignments.Columns.Add(colCopy);

            var colDelete = new DataGridViewButtonColumn
            {
                Name = "colDelete",                        // Name used to identify this column in click events
                HeaderText = "",                          // No header text
                Text = "Delete",                          // Button text
                UseColumnTextForButtonValue = true,       // Use "Delete" text for all buttons in this column
                Width = 70
            };
            DGVAssignments.Columns.Add(colDelete);

            // Set up proper data binding ONLY to the BindingSource
            _bs.DataSource = _view;              // BindingSource points to the filtered view
            DGVAssignments.DataSource = _bs;     // DataGridView uses the BindingSource

            // Load sample data into the master list
            LoadData(_all);                     // Add sample assignments to master list
            ApplyFilters();                     // Apply initial filter and populate the view

            // Wire up additional events
            chkCompleted.CheckedChanged += (s, e2) => ApplyFilters(); // Refresh when show/hide completed changes
            DGVAssignments.CellFormatting += DGVAssignments_CellFormatting; // Custom cell formatting
            // Note: CellContentClick is already wired up in the designer
        }

        // Applies filters to show/hide assignments and refreshes the DataGridView
        private void ApplyFilters(IEnumerable<Assignment> source = null)
        {
            // Start with either the provided source or all assignments
            var items = (source ?? _all)
                .Where(a => chkCompleted.Checked || !a.Completed)  // Filter by completion status
                .OrderBy(a => a.Due)                               // Sort by due date
                .ToList();

            // Update the filtered view (this refreshes the DataGridView)
            _view.RaiseListChangedEvents = false;  // Temporarily disable events for performance
            _view.Clear();                         // Clear current view
            foreach (var a in items) _view.Add(a); // Add filtered items
            _view.RaiseListChangedEvents = true;   // Re-enable events
            _view.ResetBindings();                 // Force refresh
        }

        // Handles custom formatting for DataGridView cells
        private void DGVAssignments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return; // Skip header row
            
            var row = DGVAssignments.Rows[e.RowIndex];
            var a = row.DataBoundItem as Assignment;
            if (a == null) return;

            // Color coding: Green background for assignments with progress, white for no progress
            row.DefaultCellStyle.BackColor =
                (a.PercentCompleted > 0) ? System.Drawing.Color.LightGreen : System.Drawing.Color.White;
        }

        // Loads sample assignment data for testing
        private void LoadData(List<Assignment> assList)
        {
            // Create sample assignments with different due dates and completion status
            Assignment a = new Assignment("lab 1", "Applications Development", DateTime.Now.AddDays(-30), "mostly done in class - go to class", 100, true);
            Assignment a1 = new Assignment("Group Project", "Applications Development", DateTime.Now.AddDays(30), "book club", 40, false);
            Assignment a2 = new Assignment("lab 1", "Software Development", DateTime.Now.AddDays(8), "mostly done in class - go to class", 60, false);
            Assignment a3 = new Assignment("Assignment 1", "Database Module", DateTime.Now.AddDays(10), "create a database etc", 10, false);
            
            // Add all sample assignments to the target list
            assList.Add(a);
            assList.Add(a1);
            assList.Add(a2);
            assList.Add(a3);
        }

        // Handles clicks on DataGridView button columns (Copy and Delete)
        private void DGVAssignments_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Ignore header clicks
            
            // Get the column name to determine which button was clicked
            var colName = DGVAssignments.Columns[e.ColumnIndex].Name;
            var a = GetAssignmentAtRow(e.RowIndex);  // Get the assignment for this row
            if (a == null) return;

            // Handle Delete button click
            if (colName == "colDelete")
            {
                // Show confirmation dialog
                var confirm = MessageBox.Show(
                    $"Delete assignment \"{a.Name}\"?",
                    "Confirm deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    _all.Remove(a);     // Remove from master list
                    ApplyFilters();     // Refresh the view
                }
            }
            // Handle Copy button click
            else if (colName == "colCopy")
            {
                var copy = DuplicateAssignment(a);  // Create a copy with unique name
                _all.Add(copy);                     // Add to master list
                ApplyFilters();                     // Refresh the view
                SelectRowByAssignment(copy);        // Select the new copy
            }
        }

        // Empty event handler - placeholder for Add button (actual handler is BtnAdd_Click)
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // This appears to be an unused duplicate event handler
        }
    }
}
