using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace StudentAS
{
   // This is the Assignment model class that represents a student assignment
   // It implements ICloneable to allow copying assignments
   public class Assignment : ICloneable
    {
        // Properties that define an assignment
        public string Name { get; set; }           // Assignment name/title
        public string Subject { get; set; }        // Subject/course the assignment belongs to
        public DateTime Due { get; set; }          // Due date for the assignment
        public string Description { get; set; }    // Detailed description of the assignment
        public int PercentCompleted { get; set; }  // Progress percentage (0-100)
        public bool Completed { get; set; }        // Whether the assignment is marked as completed

        // This property seems unused - might be leftover from development
        public Assignment NewAssignment { get; private set; }

        // Default constructor - creates empty assignment
        public Assignment() { }

        // Parameterized constructor - creates assignment with all properties
        public Assignment(string name, string subject, DateTime due, string description, int percentCompleted, bool completed)
        {
            Name = name;
            Subject = subject;
            Due = due;
            Description = description;
            PercentCompleted = percentCompleted;
            Completed = completed;
        }

        // Implementation of ICloneable - creates a shallow copy of the assignment
        // Used when copying assignments in the UI
        public object Clone() => MemberwiseClone();
    }
}

