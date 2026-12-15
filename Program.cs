using SafeA.Data;

namespace SafeA
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // SQLite veritabanını ve tabloları hazırla
            try
            {
                PatientService.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı başlatılamadı:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Önce giriş ekranı açılır, başarılı olursa ana form gelir
            frmLogin login = new frmLogin();
            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new frmMain());
            }
        }
    }
}
