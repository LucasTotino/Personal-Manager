using Microsoft.Maui.Controls;
using System.Globalization;
using System.Linq;

namespace Gerenciador_Pessoal.Behaviors
{
    public class MascaraValores : Behavior<Entry>
    {
        private bool _isUpdating;

        protected override void OnAttachedTo(Entry entry)
        {
            base.OnAttachedTo(entry);
            entry.TextChanged += OnTextChanged;
            entry.Keyboard = Keyboard.Numeric;
            if (string.IsNullOrWhiteSpace(entry.Text))
                entry.Text = "R$ 0,00";
        }

        protected override void OnDetachingFrom(Entry entry)
        {
            base.OnDetachingFrom(entry);
            entry.TextChanged -= OnTextChanged;
        }

        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isUpdating)
                return;

            var entry = (Entry)sender;
            var novoTexto = e.NewTextValue ?? string.Empty;

            // pega só dígitos do que o usuário digitou
            var digits = new string(novoTexto.Where(char.IsDigit).ToArray());

            if (string.IsNullOrEmpty(digits))
            {
                _isUpdating = true;
                try
                {
                    entry.Text = "R$ 0,00";
                    entry.CursorPosition = entry.Text.Length;
                }
                finally { _isUpdating = false; }
                return;
            }

            // suporta valores absurdos (usa long, se quiser mais use BigInteger)
            if (!long.TryParse(digits, out var valorLong))
                return;

            decimal valor = valorLong / 100m;
            string textoFormatado = valor.ToString("C", new CultureInfo("pt-BR"));

            if (entry.Text == textoFormatado)
                return;

            _isUpdating = true;
            try
            {
                entry.Text = textoFormatado;

#if ANDROID
                // WORKAROUND do bug do Android/Maui para setSelection
                var handler = entry.Handler as Microsoft.Maui.Handlers.EntryHandler;
                var editText = handler?.PlatformView as AndroidX.AppCompat.Widget.AppCompatEditText;
                if (editText != null)
                {
                    editText.EmojiCompatEnabled = false;
                    editText.SetTextKeepState(entry.Text);
                }
#endif
                entry.CursorPosition = entry.Text.Length;
            }
            finally
            {
                _isUpdating = false;
            }
        }
    }
}
