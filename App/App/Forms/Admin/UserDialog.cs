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
    /// <summary>
    /// Adds or edits a user account. The fields shown depend on the role.
    /// </summary>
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

        private readonly FieldSlot firstNameSlot;
        private readonly FieldSlot lastNameSlot;
        private readonly FieldSlot emailSlot;
        private readonly FieldSlot phoneSlot;
        private readonly FieldSlot roleSlot;
        private readonly FieldSlot groupSlot;
        private readonly FieldSlot idSlot;
        private readonly FieldSlot birthSlot;
        private readonly FieldSlot passwordSlot;

        /// <summary>
        /// Creates the dialog. existing is null when adding a new user.
        /// </summary>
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

            firstNameSlot = AddField("First name", firstNameBox, 0, 0);
            lastNameSlot = AddField("Last name", lastNameBox, 1, 0);
            emailSlot = AddField("Email", emailBox, 0, 1);
            phoneSlot = AddField("Phone", phoneBox, 1, 1);
            roleSlot = AddField("Role", roleBox, 0, 2);
            groupSlot = AddField("Specialization", groupBox, 1, 2);
            idSlot = AddField("Student ID", idBox, 0, 3);
            birthSlot = AddField("Date of birth", birthBox, 1, 3);
            passwordSlot = AddField(existing == null ? "Password" : "New password", passwordBox, 0, 4);
            passwordSlot.Hint = existing == null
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

        /// <summary>
        /// Fills the fields from the user being edited.
        /// </summary>
        private void LoadExisting()
        {
            firstNameBox.Text = existing.FirstName;
            lastNameBox.Text = existing.LastName;
            emailBox.Text = existing.Email;
            phoneBox.Text = existing.Phone;
            birthBox.Text = existing.DateOfBirth.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            roleBox.SelectValue(existing.Type);
            roleBox.Enabled = false;
            roleSlot.Hint = "The role can't be changed after the account is created";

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

        /// <summary>
        /// Shows the fields that belong to the selected role.
        /// </summary>
        private void ApplyRole()
        {
            UserType role = SelectedRole;
            object keep = groupBox.SelectedValue;

            if (role == UserType.Student)
            {
                groupSlot.Caption = "Specialization";
                idSlot.Caption = "Student ID";
                List<ListOption> options = new List<ListOption> { new ListOption("Select specialization", null) };
                options.AddRange(specializations.Select(s => new ListOption(s.Name, s.Id)));
                groupBox.SetOptions(options);
                StudentModel student = existing as StudentModel;
                groupBox.SelectValue(student != null ? (object)student.SpecializationId : keep);
            }
            else if (role == UserType.Adviser)
            {
                groupSlot.Caption = "Department";
                idSlot.Caption = "Adviser ID";
                List<ListOption> options = new List<ListOption> { new ListOption("Select department", null) };
                options.AddRange(departments.Select(d => new ListOption(d.Name, d.Id)));
                groupBox.SetOptions(options);
                AdviserModel adviser = existing as AdviserModel;
                groupBox.SelectValue(adviser != null ? (object)adviser.DepartmentId : keep);
            }

            bool needsGroup = role != UserType.Admin;
            groupSlot.Visible = needsGroup;
            idSlot.Visible = needsGroup;
            groupSlot.ClearError();
            idSlot.ClearError();
        }

        /// <summary>
        /// Validates every field and saves the user.
        /// </summary>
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

            valid &= CheckName(firstNameSlot, firstName, "First name");
            valid &= CheckName(lastNameSlot, lastName, "Last name");

            if (InputValidator.IsEmpty(email))
            {
                valid = Fail(emailSlot, "Email is required");
            }
            else if (!InputValidator.IsValidEmail(email))
            {
                valid = Fail(emailSlot, "Enter a valid email, e.g. name@bit.edu.bh");
            }
            else if (allUsers.Any(u => u.Id != currentId && string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)))
            {
                valid = Fail(emailSlot, "This email is already used by another account");
            }
            else
            {
                emailSlot.ShowValid();
            }

            if (InputValidator.IsEmpty(phone))
            {
                valid = Fail(phoneSlot, "Phone number is required");
            }
            else if (!InputValidator.IsValidPhone(phone))
            {
                valid = Fail(phoneSlot, "Enter a valid Bahrain number (+973 then 8 digits)");
            }
            else if (allUsers.Any(u => u.Id != currentId && InputValidator.NormalizePhone(u.Phone) == phone))
            {
                valid = Fail(phoneSlot, "This phone number is already used by another account");
            }
            else
            {
                phoneSlot.ShowValid();
            }

            roleSlot.ShowValid();

            Guid groupId = Guid.Empty;
            if (role != UserType.Admin)
            {
                if (!(groupBox.SelectedValue is Guid))
                {
                    valid = Fail(groupSlot, role == UserType.Student
                        ? "Students must have a specialization"
                        : "Advisers must belong to a department");
                }
                else
                {
                    groupId = (Guid)groupBox.SelectedValue;
                    groupSlot.ShowValid();
                }

                if (existing == null)
                {
                    string label = role == UserType.Student ? "Student ID" : "Adviser ID";
                    if (InputValidator.IsEmpty(personId))
                    {
                        valid = Fail(idSlot, label + " is required");
                    }
                    else if (!InputValidator.IsValidPersonId(personId))
                    {
                        valid = Fail(idSlot, label + " must be 9 digits, e.g. 202302210");
                    }
                    else if (IdTaken(role, personId))
                    {
                        valid = Fail(idSlot, "Another account already uses this " + label);
                    }
                    else
                    {
                        idSlot.ShowValid();
                    }
                }
            }

            DateTime birthDate;
            if (InputValidator.IsEmpty(birthBox.Text))
            {
                valid = Fail(birthSlot, "Date of birth is required");
            }
            else if (!DateTime.TryParseExact(birthBox.Text.Trim(), DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out birthDate))
            {
                valid = Fail(birthSlot, "Use the format DD/MM/YYYY");
            }
            else if (!InputValidator.IsValidDateOfBirth(birthDate))
            {
                valid = Fail(birthSlot, "The user must be at least 15 years old");
            }
            else
            {
                birthSlot.ShowValid();
            }

            if (existing == null || password.Length > 0)
            {
                if (password.Length == 0)
                {
                    valid = Fail(passwordSlot, "Password is required");
                }
                else if (!InputValidator.IsStrongPassword(password))
                {
                    valid = Fail(passwordSlot, "Use 8+ characters with upper case, lower case and a number");
                }
                else
                {
                    passwordSlot.ShowValid();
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

        /// <summary>
        /// Creates the right User subclass for the chosen role.
        /// </summary>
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

        /// <summary>
        /// Returns true if another user already has this student or adviser ID.
        /// </summary>
        private bool IdTaken(UserType role, string personId)
        {
            if (role == UserType.Student)
            {
                return allUsers.OfType<StudentModel>().Any(s => s.StudentId == personId);
            }
            return allUsers.OfType<AdviserModel>().Any(a => a.AdviserId == personId);
        }

        /// <summary>
        /// Checks a name field and shows an error if it is not valid.
        /// </summary>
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

        /// <summary>
        /// Shows an error under a field and keeps the dialog open.
        /// </summary>
        private static bool Fail(FieldSlot slot, string message)
        {
            slot.ShowError(message);
            return false;
        }
    }
}
