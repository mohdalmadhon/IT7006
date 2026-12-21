using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using App.Data;
using App.Data.Repositories;
using App.Forms.Common;
using App.Helpers;
using App.Models;
using AdminModel = App.Models.Admin;
using AdviserModel = App.Models.Adviser;
using StudentModel = App.Models.Student;

namespace App.Forms.Admin
{
    // Adds or edits a user account
    public class UserDialog : BrutalDialog
    {
        private static readonly string[] DateFormats = { "dd/MM/yyyy", "d/M/yyyy" };

        private readonly User existing;
        private readonly List<User> allUsers;
        private readonly List<Specialization> specializations;
        private readonly List<Department> departments;

        private readonly BrutalTextBox firstNameBox = TextField("e.g. Maryam", 15);
        private readonly BrutalTextBox lastNameBox = TextField("e.g. Ahmed", 15);
        private readonly BrutalTextBox emailBox = TextField("name@bit.edu.bh", 100);
        private readonly BrutalTextBox phoneBox = TextField("+973 3345 1122", 20);
        private readonly BrutalComboBox roleBox = new BrutalComboBox();
        private readonly BrutalComboBox groupBox = new BrutalComboBox();
        private readonly BrutalTextBox idBox = TextField("e.g. 202302210", 9);
        private readonly BrutalTextBox birthBox = TextField("DD/MM/YYYY", 10);
        private readonly BrutalTextBox passwordBox = TextField(string.Empty, 64);

        private readonly FieldSlot firstNameField;
        private readonly FieldSlot lastNameField;
        private readonly FieldSlot emailField;
        private readonly FieldSlot phoneField;
        private readonly FieldSlot roleField;
        private readonly FieldSlot groupField;
        private readonly FieldSlot idField;
        private readonly FieldSlot birthField;
        private readonly FieldSlot passwordField;

        public UserDialog(User existing, List<User> allUsers, List<Specialization> specializations, List<Department> departments)
            : base(existing == null ? "Add user" : "Edit user", existing == null ? "CREATE USER" : "SAVE CHANGES", 860)
        {
            this.existing = existing;
            this.allUsers = allUsers ?? new List<User>();
            this.specializations = specializations ?? new List<Specialization>();
            this.departments = departments ?? new List<Department>();

            roleBox.SetOptions(new[]
            {
                new ListOption("Student", UserType.Student),
                new ListOption("Adviser", UserType.Adviser),
                new ListOption("Administrator", UserType.Admin)
            });
            passwordBox.UsePasswordChar = true;

            firstNameField = AddField("First name", firstNameBox, 0, 0);
            lastNameField = AddField("Last name", lastNameBox, 1, 0);
            emailField = AddField("Email", emailBox, 0, 1);
            phoneField = AddField("Phone", phoneBox, 1, 1);
            roleField = AddField("Role", roleBox, 0, 2);
            groupField = AddField("Specialization", groupBox, 1, 2);
            idField = AddField("Student ID", idBox, 0, 3);
            birthField = AddField("Date of birth", birthBox, 1, 3);
            passwordField = AddField(existing == null ? "Password" : "New password", passwordBox, 0, 4);
            passwordField.Hint = existing == null
                ? "At least 8 characters with upper case, lower case and a number"
                : "Leave empty to keep the current password";

            roleBox.SelectedIndexChanged += (sender, e) => ApplyRole();

            if (existing != null)
            {
                LoadExisting();
            }
            ApplyRole();
        }

        private UserType SelectedRole
        {
            get { return roleBox.SelectedValue is UserType ? (UserType)roleBox.SelectedValue : UserType.Student; }
        }

        // Fills the fields from the user being edited
        private void LoadExisting()
        {
            firstNameBox.Text = existing.FirstName;
            lastNameBox.Text = existing.LastName;
            emailBox.Text = existing.Email;
            phoneBox.Text = existing.Phone;
            birthBox.Text = existing.DateOfBirth.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            roleBox.SelectValue(existing.Type);
            roleBox.Enabled = false;
            roleField.Hint = "The role can't be changed after the account is created";

            StudentModel student = existing as StudentModel;
            AdviserModel adviser = existing as AdviserModel;
            if (student != null)
            {
                idBox.Text = student.StudentId;
            }
            else if (adviser != null)
            {
                idBox.Text = adviser.AdviserId;
            }
            idBox.Enabled = false;
        }

        // Shows the fields that belong to the selected role
        private void ApplyRole()
        {
            UserType role = SelectedRole;
            object keep = groupBox.SelectedValue;

            if (role == UserType.Student)
            {
                groupField.Caption = "Specialization";
                idField.Caption = "Student ID";
                List<ListOption> options = new List<ListOption> { new ListOption("Select specialization", null) };
                options.AddRange(specializations.Select(s => new ListOption(s.Name, s.Id)));
                groupBox.SetOptions(options);
                StudentModel student = existing as StudentModel;
                groupBox.SelectValue(student != null ? (object)student.SpecializationId : keep);
            }
            else if (role == UserType.Adviser)
            {
                groupField.Caption = "Department";
                idField.Caption = "Adviser ID";
                List<ListOption> options = new List<ListOption> { new ListOption("Select department", null) };
                options.AddRange(departments.Select(d => new ListOption(d.Name, d.Id)));
                groupBox.SetOptions(options);
                AdviserModel adviser = existing as AdviserModel;
                groupBox.SelectValue(adviser != null ? (object)adviser.DepartmentId : keep);
            }

            bool needsGroup = role != UserType.Admin;
            groupField.Visible = needsGroup;
            idField.Visible = needsGroup;
            groupField.ClearError();
            idField.ClearError();
        }

        // Validates every field and saves the user
        protected override bool Save()
        {
            UserType role = SelectedRole;
            Guid currentId = existing == null ? Guid.Empty : existing.Id;
            bool valid = true;

            string firstName = firstNameBox.Text.Trim();
            string lastName = lastNameBox.Text.Trim();
            string email = emailBox.Text.Trim();
            string phone = InputValidator.NormalizePhone(phoneBox.Text.Trim());
            string personId = idBox.Text.Trim();
            string password = passwordBox.Text;

            valid &= CheckName(firstNameField, firstName, "First name");
            valid &= CheckName(lastNameField, lastName, "Last name");

            if (InputValidator.IsEmpty(email))
            {
                valid = Fail(emailField, "Email is required");
            }
            else if (!InputValidator.IsValidEmail(email))
            {
                valid = Fail(emailField, "Enter a valid email, e.g. name@bit.edu.bh");
            }
            else if (allUsers.Any(u => u.Id != currentId && string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)))
            {
                valid = Fail(emailField, "This email is already used by another account");
            }
            else
            {
                emailField.ShowValid();
            }

            if (InputValidator.IsEmpty(phone))
            {
                valid = Fail(phoneField, "Phone number is required");
            }
            else if (!InputValidator.IsValidPhone(phone))
            {
                valid = Fail(phoneField, "Enter a valid Bahrain number (+973 then 8 digits)");
            }
            else if (allUsers.Any(u => u.Id != currentId && InputValidator.NormalizePhone(u.Phone) == phone))
            {
                valid = Fail(phoneField, "This phone number is already used by another account");
            }
            else
            {
                phoneField.ShowValid();
            }

            roleField.ShowValid();

            Guid groupId = Guid.Empty;
            if (role != UserType.Admin)
            {
                if (!(groupBox.SelectedValue is Guid))
                {
                    valid = Fail(groupField, role == UserType.Student
                        ? "Students must have a specialization"
                        : "Advisers must belong to a department");
                }
                else
                {
                    groupId = (Guid)groupBox.SelectedValue;
                    groupField.ShowValid();
                }

                if (existing == null)
                {
                    string label = role == UserType.Student ? "Student ID" : "Adviser ID";
                    if (InputValidator.IsEmpty(personId))
                    {
                        valid = Fail(idField, label + " is required");
                    }
                    else if (!InputValidator.IsValidPersonId(personId))
                    {
                        valid = Fail(idField, label + " must be 9 digits, e.g. 202302210");
                    }
                    else if (IdTaken(role, personId))
                    {
                        valid = Fail(idField, "Another account already uses this " + label);
                    }
                    else
                    {
                        idField.ShowValid();
                    }
                }
            }

            DateTime birthDate;
            if (InputValidator.IsEmpty(birthBox.Text))
            {
                valid = Fail(birthField, "Date of birth is required");
            }
            else if (!DateTime.TryParseExact(birthBox.Text.Trim(), DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out birthDate))
            {
                valid = Fail(birthField, "Use the format DD/MM/YYYY");
            }
            else if (!InputValidator.IsValidDateOfBirth(birthDate))
            {
                valid = Fail(birthField, "The user must be at least 15 years old");
            }
            else
            {
                birthField.ShowValid();
            }

            if (existing == null || password.Length > 0)
            {
                if (password.Length == 0)
                {
                    valid = Fail(passwordField, "Password is required");
                }
                else if (!InputValidator.IsStrongPassword(password))
                {
                    valid = Fail(passwordField, "Use 8+ characters with upper case, lower case and a number");
                }
                else
                {
                    passwordField.ShowValid();
                }
            }

            if (!valid)
            {
                return false;
            }

            DateTime.TryParseExact(birthBox.Text.Trim(), DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out birthDate);
            User user = existing ?? CreateUser(role, personId);
            user.FirstName = firstName;
            user.LastName = lastName;
            user.Email = email;
            user.Phone = phone;
            user.DateOfBirth = birthDate.Date;
            if (password.Length > 0)
            {
                user.PasswordHash = PasswordHasher.Hash(password);
            }

            StudentModel student = user as StudentModel;
            if (student != null)
            {
                student.SpecializationId = groupId;
            }
            AdviserModel adviser = user as AdviserModel;
            if (adviser != null)
            {
                adviser.DepartmentId = groupId;
            }

            try
            {
                UserRepository repository = new UserRepository();
                if (existing == null)
                {
                    repository.Add(user);
                }
                else
                {
                    repository.Update(user);
                }
                return true;
            }
            catch (DataAccessException ex)
            {
                return ShowDataError(ex, existing == null ? "Add user" : "Edit user");
            }
        }

        private static User CreateUser(UserType role, string personId)
        {
            switch (role)
            {
                case UserType.Adviser:
                    return new AdviserModel { AdviserId = personId };
                case UserType.Admin:
                    return new AdminModel();
                default:
                    return new StudentModel { StudentId = personId };
            }
        }

        private bool IdTaken(UserType role, string personId)
        {
            if (role == UserType.Student)
            {
                return allUsers.OfType<StudentModel>().Any(s => s.StudentId == personId);
            }
            return allUsers.OfType<AdviserModel>().Any(a => a.AdviserId == personId);
        }

        private static bool CheckName(FieldSlot slot, string value, string label)
        {
            if (InputValidator.IsEmpty(value))
            {
                return Fail(slot, label + " is required");
            }
            if (!InputValidator.IsValidName(value))
            {
                return Fail(slot, "Use letters only, up to 15 characters");
            }
            slot.ShowValid();
            return true;
        }

        private static bool Fail(FieldSlot slot, string message)
        {
            slot.ShowError(message);
            return false;
        }
    }
}
