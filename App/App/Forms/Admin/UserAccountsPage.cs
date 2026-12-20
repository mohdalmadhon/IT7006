using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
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
    /// Lists user accounts and lets the administrator add, edit and delete them.
    /// </summary>
    public class UserAccountsPage : DashboardPage
    {
        private static readonly UserType?[] RoleFilters = { null, UserType.Student, UserType.Adviser, UserType.Admin };

        private readonly AdminModel currentAdmin;
        private readonly BrutalTextBox searchBox;
        private readonly ToggleGroup roleToggle;
        private readonly DataGridView grid;
        private List<User> users = new List<User>();
        private List<Specialization> specializations = new List<Specialization>();
        private List<Department> departments = new List<Department>();

        /// <summary>
        /// Builds the page. currentAdmin is used to stop administrators deleting their own account.
        /// </summary>
        public UserAccountsPage(AdminModel currentAdmin)
        {
            this.currentAdmin = currentAdmin;

            searchBox = SearchBox("Search name or email");
            roleToggle = new ToggleGroup(new[] { "All", "Students", "Advisers", "Admins" });
            BrutalButton addButton = PrimaryButton("+  ADD USER");
            addButton.Click += (sender, e) => OpenDialog(null);

            ToolbarPanel toolbar = new ToolbarPanel();
            toolbar.AddLeft(searchBox, 400);
            toolbar.AddLeft(roleToggle, 0);
            toolbar.AddRight(addButton, 0);
            AddToolbar(toolbar);

            grid = GridStyle.Create("Name", "Email", "Role", "Track / Department");
            grid.RowTemplate.Height = 48;
            GridStyle.UseMonoFont(grid, 1);
            GridStyle.UsePills(grid, 2);
            grid.Columns[0].FillWeight = 110;
            grid.Columns[1].FillWeight = 150;
            grid.Columns[2].FillWeight = 70;
            grid.Columns[3].FillWeight = 90;
            GridStyle.AddAction(grid, "EDIT", Theme.Surface, Theme.Main, 84, row =>
            {
                User user = GridStyle.TagOf<User>(row);
                if (user != null)
                {
                    BeginInvoke((Action)(() => OpenDialog(user)));
                }
            });
            GridStyle.AddAction(grid, "DELETE", Theme.Danger, System.Drawing.Color.White, 100, row =>
            {
                User user = GridStyle.TagOf<User>(row);
                if (user != null)
                {
                    BeginInvoke((Action)(() => DeleteUser(user)));
                }
            });
            GridStyle.ShowWhenEmpty(grid, () => "No accounts match your search");
            grid.CellDoubleClick += (sender, e) =>
            {
                User user = e.RowIndex >= 0 ? GridStyle.TagOf<User>(grid.Rows[e.RowIndex]) : null;
                if (user != null)
                {
                    BeginInvoke((Action)(() => OpenDialog(user)));
                }
            };
            AddFill(Card(null, grid));

            searchBox.TextChanged += (sender, e) => Refill();
            roleToggle.SelectionChanged += (sender, e) => Refill();
            Reload();
        }

        /// <summary>
        /// Reloads users, specializations and departments from the database.
        /// </summary>
        private void Reload()
        {
            users = new UserRepository().GetAll();
            specializations = new SpecializationRepository().GetAll();
            departments = new DepartmentRepository().GetAll();
            Refill();
        }

        /// <summary>
        /// Refills the user grid using the current search and role filter.
        /// </summary>
        private void Refill()
        {
            UserType? role = RoleFilters[Math.Max(0, roleToggle.SelectedIndex)];
            Dictionary<Guid, string> tracks = specializations.ToDictionary(s => s.Id, s => s.Name);
            Dictionary<Guid, string> groups = departments.ToDictionary(d => d.Id, d => d.Name);

            grid.Rows.Clear();
            foreach (User user in users.Where(u =>
                (role == null || u.Type == role.Value)
                && Matches(searchBox.Text, u.GetFullName(), u.Email)))
            {
                int index = grid.Rows.Add(user.GetFullName(), user.Email, RoleText(user.Type), GroupText(user, tracks, groups));
                grid.Rows[index].Tag = user;
            }
        }

        /// <summary>
        /// Opens the dialog to add a new user or edit an existing one.
        /// </summary>
        private void OpenDialog(User user)
        {
            using (UserDialog dialog = new UserDialog(user, users, specializations, departments))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    TryRun("Reload users", Reload);
                    Toast(user == null ? "User created" : "Changes saved",
                        user == null ? "The new account can log in now." : user.GetFullName() + "'s account was updated.");
                }
            }
        }

        /// <summary>
        /// Asks for confirmation and deletes a user account.
        /// </summary>
        private void DeleteUser(User user)
        {
            if (currentAdmin != null && user.Id == currentAdmin.Id)
            {
                MessageBox.Show(FindForm(), "You can't delete your own account while you're logged in.",
                    "SCAIS - Delete user", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string details;
            if (user is StudentModel)
            {
                details = "Their course plans and enrollment records will also be removed.";
            }
            else if (user is AdviserModel)
            {
                details = "Their advisees will be left without an adviser until you assign a new one.";
            }
            else
            {
                details = "They will no longer be able to log in.";
            }

            string message = "Delete " + user.GetFullName() + " (" + user.Email + ")?" + Environment.NewLine + details;
            if (!ConfirmDialog.Ask(FindForm(), "Delete user?", message, "This can't be undone.", "DELETE USER"))
            {
                return;
            }

            if (TryRun("Delete user", () => new UserRepository().Delete(user.Id)))
            {
                TryRun("Reload users", Reload);
                Toast("User deleted", user.GetFullName() + " was removed.");
            }
        }

        /// <summary>
        /// Returns the readable name of a role.
        /// </summary>
        private static string RoleText(UserType type)
        {
            switch (type)
            {
                case UserType.Admin:
                    return "ADMIN";
                case UserType.Adviser:
                    return "ADVISER";
                default:
                    return "STUDENT";
            }
        }

        /// <summary>
        /// Returns the track or department shown next to a user.
        /// </summary>
        private static string GroupText(User user, Dictionary<Guid, string> tracks, Dictionary<Guid, string> groups)
        {
            string name;
            StudentModel student = user as StudentModel;
            if (student != null)
            {
                return tracks.TryGetValue(student.SpecializationId, out name) ? name : "-";
            }
            AdviserModel adviser = user as AdviserModel;
            if (adviser != null)
            {
                return groups.TryGetValue(adviser.DepartmentId, out name) ? name : "-";
            }
            return "—";
        }
    }
}
