using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using System;

namespace Calculator
{
    public sealed partial class MainWindow : Window
    {
        private double _firstNumber = 0;
        private string _currentOperation = "";
        private bool _isNewInput = true;
        private string _lastOperation = "";
        private double _lastSecondNumber = 0;

        public MainWindow()
        {
            InitializeComponent();

            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);
            AppWindow.Resize(new Windows.Graphics.SizeInt32(360, 540));

            RootGrid.Loaded += (s, e) => RootGrid.Focus(FocusState.Programmatic);
        }

        private void MainWindow_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            bool shift = Microsoft.UI.Input.InputKeyboardSource
                .GetKeyStateForCurrentThread(Windows.System.VirtualKey.Shift)
                .HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down);

            string input = e.Key switch
            {
                Windows.System.VirtualKey.Number0 or Windows.System.VirtualKey.NumberPad0 => "0",
                Windows.System.VirtualKey.Number1 or Windows.System.VirtualKey.NumberPad1 => "1",
                Windows.System.VirtualKey.Number2 or Windows.System.VirtualKey.NumberPad2 => "2",
                Windows.System.VirtualKey.Number3 or Windows.System.VirtualKey.NumberPad3 => "3",
                Windows.System.VirtualKey.Number4 or Windows.System.VirtualKey.NumberPad4 => "4",
                Windows.System.VirtualKey.Number5 or Windows.System.VirtualKey.NumberPad5 => "5",
                Windows.System.VirtualKey.Number6 or Windows.System.VirtualKey.NumberPad6 => "6",
                Windows.System.VirtualKey.Number7 or Windows.System.VirtualKey.NumberPad7 => "7",
                Windows.System.VirtualKey.Number8 or Windows.System.VirtualKey.NumberPad8 => shift ? "×" : "8",
                Windows.System.VirtualKey.Number9 or Windows.System.VirtualKey.NumberPad9 => "9",

                Windows.System.VirtualKey.Add => "+",
                Windows.System.VirtualKey.Subtract => "−",
                Windows.System.VirtualKey.Multiply => "×",
                Windows.System.VirtualKey.Divide => "÷",

                (Windows.System.VirtualKey)187 => shift ? "+" : "=",
                (Windows.System.VirtualKey)189 => "−",
                (Windows.System.VirtualKey)191 => "÷",
                (Windows.System.VirtualKey)188 => ",",
                (Windows.System.VirtualKey)190 => ",",

                Windows.System.VirtualKey.Enter => "=",
                Windows.System.VirtualKey.Back => "←",
                Windows.System.VirtualKey.Escape => "C",
                Windows.System.VirtualKey.Delete => "CE",
                Windows.System.VirtualKey.Decimal => ",",

                _ => ""
            };

            if (input != "")
            {
                ProcessInput(input);
                e.Handled = true;
            }
        }

        private void OnButtonClick(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn || btn.Content is not string text)
                return;

            ProcessInput(text);
            RootGrid.Focus(FocusState.Programmatic);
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