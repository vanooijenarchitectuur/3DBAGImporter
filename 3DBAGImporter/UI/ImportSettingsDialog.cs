using System.Drawing;
using System.Windows.Forms;

namespace BAGImporter.UI
{
    internal sealed class ImportSettingsDialog : Form
    {
        private readonly ComboBox lodComboBox;

        public ImportSettingsDialog()
        {
            Text = "3DBAG importinstellingen";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(350, 142);

            Label label = new Label { AutoSize = true, Location = new Point(18, 18), Text = "Detailniveau (LoD):" };
            lodComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(18, 43), Size = new Size(312, 23) };
            lodComboBox.Items.AddRange(new object[] { "0", "1.2", "1.3", "2.2" });
            lodComboBox.SelectedItem = "2.2";

            Label hint = new Label { AutoSize = true, ForeColor = SystemColors.GrayText, Location = new Point(18, 74), Text = "LoD 2.2 bevat doorgaans de meest gedetailleerde daken." };
            Button cancelButton = new Button { DialogResult = DialogResult.Cancel, Location = new Point(174, 105), Size = new Size(75, 25), Text = "Annuleren" };
            Button importButton = new Button { DialogResult = DialogResult.OK, Location = new Point(255, 105), Size = new Size(75, 25), Text = "Importeren" };

            AcceptButton = importButton;
            CancelButton = cancelButton;
            Controls.AddRange(new Control[] { label, lodComboBox, hint, cancelButton, importButton });
        }

        public string SelectedLod => lodComboBox.SelectedItem as string ?? "2.2";
    }
}
