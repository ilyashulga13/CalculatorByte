using System;
using Microsoft.Maui.Controls;

namespace Calculator
{
    public partial class MainPage : ContentPage
    {
        private double _firstNumber = 0;
        private string _currentOperation = "";
        private bool _isNewInput = true;
        private string _lastOperation = "";
        private double _lastSecondNumber = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnButtonClick(object sender, EventArgs e)
        {
            if (sender is not Button btn || btn.Text is not string text)
                return;

            ProcessInput(text);
        }

        private void UpdateDisplay(double value)
        {
            string s = value.ToString("G10").Replace(".", ",");
            if (s.Length > 10)
                s = s[..10];
            DisplayText.Text = s;
        }

        private void ProcessInput(string text)
        {
            if (double.TryParse(text, out _) || text == ",")
            {
                if (_isNewInput)
                {
                    DisplayText.Text = text;
                    _isNewInput = false;
                }
                else
                {
                    if (text == "," && DisplayText.Text.Contains(","))
                        return;

                    if (DisplayText.Text.Length >= 10)
                        return;

                    DisplayText.Text = DisplayText.Text == "0" ? text : DisplayText.Text + text;
                }
            }
            else if (text == "+" || text == "−" || text == "×" || text == "÷")
            {
                if (double.TryParse(DisplayText.Text.Replace(",", "."), out double currentNumber))
                {
                    _firstNumber = currentNumber;
                    _currentOperation = text;
                    _isNewInput = true;
                    HistoryText.Text = $"{_firstNumber} {text}";
                }
            }
            else
            {
                switch (text)
                {
                    case "C":
                        _firstNumber = 0;
                        _currentOperation = "";
                        _lastOperation = "";
                        _lastSecondNumber = 0;
                        _isNewInput = true;
                        DisplayText.Text = "0";
                        HistoryText.Text = "";
                        break;

                    case "CE":
                        DisplayText.Text = "0";
                        _isNewInput = true;
                        break;

                    case "←":
                        if (DisplayText.Text.Length > 1)
                            DisplayText.Text = DisplayText.Text[..^1];
                        else
                            DisplayText.Text = "0";
                        break;

                    case "=":
                        double result = 0;
                        if (_currentOperation != "")
                        {
                            double.TryParse(DisplayText.Text.Replace(",", "."), out double secondNumber);
                            switch (_currentOperation)
                            {
                                case "+":
                                    result = _firstNumber + secondNumber;
                                    break;
                                case "−":
                                    result = _firstNumber - secondNumber;
                                    break;
                                case "×":
                                    result = _firstNumber * secondNumber;
                                    break;
                                case "÷":
                                    result = secondNumber != 0 ? _firstNumber / secondNumber : 0;
                                    break;
                            }
                            _lastOperation = _currentOperation;
                            _lastSecondNumber = secondNumber;

                            UpdateDisplay(result);
                            HistoryText.Text = $"{_firstNumber} {_currentOperation} {secondNumber} =";
                            _currentOperation = "";
                            _firstNumber = result;
                            _isNewInput = true;
                        }
                        else if (_lastOperation != "")
                        {
                            double result2 = 0;
                            switch (_lastOperation)
                            {
                                case "+":
                                    result2 = _firstNumber + _lastSecondNumber;
                                    break;
                                case "−":
                                    result2 = _firstNumber - _lastSecondNumber;
                                    break;
                                case "×":
                                    result2 = _firstNumber * _lastSecondNumber;
                                    break;
                                case "÷":
                                    result2 = _lastSecondNumber != 0 ? _firstNumber / _lastSecondNumber : 0;
                                    break;
                            }
                            _firstNumber = result2;
                            UpdateDisplay(result2);
                            HistoryText.Text = $"{_firstNumber} {_lastOperation} {_lastSecondNumber} =";
                        }
                        break;

                    case "%":
                        {
                            if (double.TryParse(DisplayText.Text.Replace(",", "."), out double value))
                            {
                                value = value / 100;
                                UpdateDisplay(value);
                                _isNewInput = true;
                            }
                            break;
                        }

                    case "1/x":
                        {
                            if (double.TryParse(DisplayText.Text.Replace(",", "."), out double value))
                            {
                                if (value != 0)
                                {
                                    value = 1 / value;
                                }
                                UpdateDisplay(value);
                                _isNewInput = true;
                            }
                            break;
                        }

                    case "x²":
                        {
                            if (double.TryParse(DisplayText.Text.Replace(",", "."), out double value))
                            {
                                value = value * value;
                                UpdateDisplay(value);
                                _isNewInput = true;
                            }
                            break;
                        }

                    case "√x":
                        {
                            if (double.TryParse(DisplayText.Text.Replace(",", "."), out double value))
                            {
                                if (value >= 0)
                                {
                                    value = Math.Sqrt(value);
                                }
                                UpdateDisplay(value);
                                _isNewInput = true;
                            }
                            break;
                        }
                }
            }
        }
    }
}