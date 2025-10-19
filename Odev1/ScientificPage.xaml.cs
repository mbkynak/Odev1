using Microsoft.Maui.Controls;
using System;
using System.Globalization;

namespace Odev1
{
    public partial class ScientificPage : ContentPage
    {
        double number1 = 0;
        double number2 = 0;
        string operatorSymbol = "";
        bool isOperationClicked = false;

        public ScientificPage()
        {
            InitializeComponent();
        }

        private void NumClicked(object sender, EventArgs e)
        {
            var btn = (Button)sender;

            if (cScreen.Text == "0" || isOperationClicked)
            {
                cScreen.Text = "";
                isOperationClicked = false;
            }

            cScreen.Text += btn.Text;
        }

        private void OperatorClicked(object sender, EventArgs e)
        {
            number1 = double.Parse(cScreen.Text);
            operatorSymbol = ((Button)sender).Text;
            lblHistory.Text = $"{number1} {operatorSymbol}";
            isOperationClicked = true;
        }

        private void EqualClicked(object sender, EventArgs e)
        {
            try
            {
                number2 = double.Parse(cScreen.Text);
                double result = 0;

                switch (operatorSymbol)
                {
                    case "+": result = number1 + number2; break;
                    case "−": result = number1 - number2; break;
                    case "×": result = number1 * number2; break;
                    case "÷":
                        if (number2 == 0)
                        {
                            cScreen.Text = "Hata: Sıfıra Bölme";
                            return;
                        }
                        result = number1 / number2; break;
                    case "^": result = Math.Pow(number1, number2); break;
                }

                lblHistory.Text = $"{number1} {operatorSymbol} {number2} =";
                cScreen.Text = result.ToString();
                number1 = result;
                isOperationClicked = true;
            }
            catch (Exception)
            {
                cScreen.Text = "Hata";
            }
        }

        private void ClearClicked(object sender, EventArgs e)
        {
            cScreen.Text = "0";
            lblHistory.Text = "";
            number1 = 0;
            number2 = 0;
            operatorSymbol = "";
        }

        private void LogClicked(object sender, EventArgs e)
        {
            if (hataDurumu) return;

            var button = (Button)sender;
            var logFonksiyonu = button.Text; // "log" veya "ln"

            try
            {
                if (double.TryParse(mevcutGiris, NumberStyles.Any, CultureInfo.InvariantCulture, out double deger))
                {
                    double sonuc = 0;
                    string fonksiyonAdi = "";

                    switch (logFonksiyonu)
                    {
                        case "log":
                            // 10 tabanında logaritma
                            if (deger <= 0)
                            {
                                HataGoster("Logaritma için pozitif sayı gerekli");
                                return;
                            }
                            sonuc = Math.Log10(deger);
                            fonksiyonAdi = "log";
                            break;

                        case "ln":
                            // e tabanında logaritma (doğal logaritma)
                            if (deger <= 0)
                            {
                                HataGoster("Doğal logaritma için pozitif sayı gerekli");
                                return;
                            }
                            sonuc = Math.Log(deger); // Math.Log() doğal logaritma verir
                            fonksiyonAdi = "ln";
                            break;

                        default:
                            HataGoster("Geçersiz logaritma fonksiyonu");
                            return;
                    }

                    // Sonucu formatla ve ekrana yaz
                    mevcutGiris = SonucuFormatla(sonuc);
                    sonrakiGiristeSifirla = true;

                    // Geçmişi güncelle
                    lblBilimselGecmis.Text = $"{fonksiyonAdi}({deger}) = {mevcutGiris}";

                    EkraniGuncelle();
                }
                else
                {
                    HataGoster("Geçersiz sayı formatı");
                }
            }
            catch (Exception ex)
            {
                HataGoster($"Logaritma hatası: {ex.Message}");
            }
        }

        private void ScientificFuncClicked(object sender, EventArgs e)
        {
            try
            {
                double value = double.Parse(cScreen.Text);
                var btn = (Button)sender;
                string func = btn.Text;
                double result = 0;

                switch (func)
                {
                    case "sin": result = Math.Sin(value * Math.PI / 180); break;
                    case "cos": result = Math.Cos(value * Math.PI / 180); break;
                    case "tan": result = Math.Tan(value * Math.PI / 180); break;
                    case "√": result = Math.Sqrt(value); break;
                }

                lblHistory.Text = $"{func}({value})";
                cScreen.Text = result.ToString();
                isOperationClicked = true;
            }
            catch (Exception)
            {
                cScreen.Text = "Hata";
            }
        }
    }
}
