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
    // This is the Add Assignment form - a dialog for creating new assignments
    public partial class AddAssignmentForm : Form
    {
        // Property to hold the newly created assignment (accessed by the main form)
        public Assignment NewAssignment { get; private set; }

        // Constructor - sets up the form and event handlers
        public AddAssignmentForm()
        {
            InitializeComponent();          // Initialize UI controls from designer
            
            // Configure the numeric up/down control for percentage
            nudPercent.Minimum = 0;         // Minimum value is 0%
            nudPercent.Maximum = 100;       // Maximum value is 100%
            
            // Wire up the Save button click event
            btnSave.Click += BtnSave_Click;
        }

        // Event handler for Save button - validates input and creates new assignment
        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Validate required fields
            
            // Check if Name field is empty
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter a Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();    // Put cursor in the Name field
                return;             // Stop processing
            }
            
            // Check if Subject field is empty
            if (string.IsNullOrWhiteSpace(txtSubject.Text))
            {
                MessageBox.Show("Please enter a Subject.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSubject.Focus(); // Put cursor in the Subject field
                return;             // Stop processing
            }

            // All validation passed - create the new assignment
            NewAssignment = new Assignment
            {
                Name = txtName.Text.Trim(),                    // Assignment name (trimmed of whitespace)
                Subject = txtSubject.Text.Trim(),              // Subject/course name (trimmed)
                Due = dtpDue.Value.Date,                       // Due date (from DateTimePicker)
                Description = txtDescription.Text.Trim(),      // Description (trimmed, can be empty)
                PercentCompleted = (int)nudPercent.Value,      // Completion percentage (from NumericUpDown)
                Completed = chkCompleted.Checked               // Completion status (from CheckBox)
            };

            // Set dialog result and close the form
            DialogResult = DialogResult.OK;  // Tells the calling form that user clicked OK
            Close();                         // Close this dialog
        }

       
    }
}
