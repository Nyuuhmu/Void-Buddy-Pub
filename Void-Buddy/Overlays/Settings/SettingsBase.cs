using System.Text.RegularExpressions;
using System.Windows.Input;
using TextBox = System.Windows.Controls.TextBox;
using UserControl = System.Windows.Controls.UserControl;

namespace Void_Buddy.Overlays.Settings {

    public class SettingsBase : UserControl {

        public virtual void FetchValuesFromSettings() { }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        protected void HandleTextboxInput(object sender, System.Windows.Input.KeyEventArgs e) {
            if (e.Key == Key.Enter) {
                Keyboard.ClearFocus();
                FocusManager.SetFocusedElement(FocusManager.GetFocusScope(sender as TextBox), null);
            }
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        protected void NumericValidation(object sender, TextCompositionEventArgs e) {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        protected void AlphabeticalCharacterValidation(object sender, TextCompositionEventArgs e) {
            Regex regex = new Regex("/^[a-zA-Z]+$/");
            e.Handled = regex.IsMatch(e.Text);
        }

    }
}
