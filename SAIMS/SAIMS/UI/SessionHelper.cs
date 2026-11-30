using SAIMS.Model;

namespace SAIMS.UI
{
    public static class SessionHelper
    {
        // Call this from any form's Logout button
        public static void Logout(Form current)
        {
            using var dialog = new LogoutConfirmDialog();
            if (dialog.ShowDialog(current) != DialogResult.Yes) return;

            UserSession.Current = null;            // forget who was logged in

            // Reuse the login form that is already open (hidden), or make a new one
            var login = Application.OpenForms.OfType<frmLogin>().FirstOrDefault() ?? new frmLogin();
            login.ResetForm();                     // clear the username and password
            login.Show();

            // Close every other screen. Hidden forms are still open in the background.
            foreach (var f in Application.OpenForms.Cast<Form>().Where(f => f != login).ToList())
                f.Close();
        }

        // Call this in a form's constructor, right after InitializeComponent().
        // If the logged-in user does not have one of the roles, the form closes itself.
        //   SessionHelper.RequireRole(this, "Admin");
        public static void RequireRole(Form form, params string[] roles)
        {
            string? role = UserSession.Current?.Role;
            if (role != null && roles.Contains(role)) return;

            form.Load += (s, e) => form.BeginInvoke(new Action(() =>
            {
                MessageBox.Show("You do not have access to this screen.", "Access denied",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                form.Close();
            }));
        }
    }
}