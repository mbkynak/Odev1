using System;
using Microsoft.Maui.Controls;

namespace Odev1
{
    public partial class CalculatorPage : ContentPage
    {
        private string currentInput = "0";
        private string previousInput = "";
        private string selectedOperator = "";
        private bool isNewInput = true;
        private bool isOperatorJustClicked = false;

        public CalculatorPage()
        {
            InitializeComponent();
            UpdateScreen();
        }

        private void NumClicked(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                string number = button.Text;

                if (isNewInput || currentInput == "0")
                {
                    currentInput = number;
                    isNewInput = false;
                }
                else
                {
                    currentInput += number;
                }

                UpdateScreen();
                isOperatorJustClicked = false;
            }
        }

        private void OperatorClicked(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                string newOperator = button.Text;

                if (!isOperatorJustClicked && !string.IsNullOrEmpty(currentInput))
                {
                    if (!string.IsNullOrEmpty(previousInput) && !string.IsNullOrEmpty(selectedOperator))
                    {
                        CalculateResult();
                    }
                    else
                    {
                        previousInput = currentInput;
                    }
                }

                selectedOperator = newOperator;
                isNewInput = true;
                isOperatorJustClicked = true;

                // Operatörü geçmiþte'de gösterir
                lblHistory.Text = $"{previousInput} {selectedOperator}";
            }
        }

        private void EqualClicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(previousInput) && !string.IsNullOrEmpty(selectedOperator) && !isNewInput)
            {
                CalculateResult();
                selectedOperator = "";
                previousInput = "";
                lblHistory.Text = "";
            }
        }

        private void ClearClicked(object sender, EventArgs e)
        {
            currentInput = "0";
            previousInput = "";
            selectedOperator = "";
            isNewInput = true;
            isOperatorJustClicked = false;
            lblHistory.Text = "";
            UpdateScreen();
        }

        private void ScientificFuncClicked(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                string function = button.Text;

                try
                {
                    double inputValue = double.Parse(currentInput);
                    double result = 0;

                    switch (function)
                    {
                        case "±":
                            result = -inputValue;
                            break;
                        case "%":
                            result = inputValue / 100;
                            break;
                    }

                    currentInput = result.ToString();
                    UpdateScreen();
                    isNewInput = true;
                }
                catch (Exception ex)
                {
                    currentInput = "Error";
                    UpdateScreen();
                }
            }
        }

        private void CalculateResult()
        {
            try
            {
                double firstNum = double.Parse(previousInput);
                double secondNum = double.Parse(currentInput);
                double result = 0;

                switch (selectedOperator)
                {
                    case "+":
                        result = firstNum + secondNum;
                        break;
                    case "?":
                        result = firstNum - secondNum;
                        break;
                    case "×":
                        result = firstNum * secondNum;
                        break;
                    case "÷":
                        if (secondNum == 0)
                        {
                            currentInput = "Error";
                            UpdateScreen();
                            return;
                        }
                        result = firstNum / secondNum;
                        break;
                }

                // geçmiþi günceller
                lblHistory.Text = $"{previousInput} {selectedOperator} {secondNum} =";

                currentInput = result.ToString();
                previousInput = currentInput;
                isNewInput = true;

                UpdateScreen();
            }
            catch (Exception ex)
            {
                currentInput = "Error";
                UpdateScreen();
            }
        }

        private void UpdateScreen()
        {
            // Eðer sayý çok uzunsa font boyutunu küçültür
            if (currentInput.Length > 10)
            {
                cScreen.FontSize = 32;
            }
            else if (currentInput.Length > 8)
            {
                cScreen.FontSize = 36;
            }
            else
            {
                cScreen.FontSize = 42;
            }

            cScreen.Text = currentInput;
        }
    }
}