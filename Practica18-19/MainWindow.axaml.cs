using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using System.Collections.Generic;

namespace Practica18_19
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            UniformGrid uniformGrid = new UniformGrid();
            uniformGrid.Columns = 3;
            for (int i = 0; i <= 9; i++)
            {
                Button button = new Button()
                {
                    Content = $"{i}",
                    Background = Brushes.Chocolate,
                };
                button.Click += Button_ClickNumber;
                uniformGrid.Children.Add(button);
            }
            Number_buttons.Children.Add(uniformGrid);
        }

        private void Button_ClickNumber(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Output.Foreground = Brushes.Black;
            if (Output.Content != null && Output.Content.ToString() == "Îøèáêà!")
            {
                Output.Content = null;
            }
            Output.Content += (sender as Button).Content.ToString();
        }

        private void Button_ClickSpecial(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (Output.Content != null && char.IsNumber(Output.Content.ToString()[Output.Content.ToString().Length - 1]))
            {
                Output.Content += (sender as Button).Content.ToString();
            }
            else
            {
                Output.Content = "Îøèáêà!";
                Output.Foreground = Brushes.Red;
            }
        }

        private void Delete_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (Output.Content != null)
            {
                Output.Content = Output.Content.ToString().Remove(Output.Content.ToString().Length - 1);
            }
        }

        private void Equel_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (Output.Content != null && char.IsDigit(Output.Content.ToString()[Output.Content.ToString().Length - 1]))
            {
                double answer = 0;

                var numbers = Output.Content.ToString().Split('-', '+', '*', '/');
                var symbols = new List<char>();
                foreach (char i in Output.Content.ToString())
                {
                    if (i == '+' || i == '-' || i == '*' || i == '/')
                    {
                        symbols.Add(i);
                    }
                }
                try
                {
                    answer = double.Parse(numbers[0]);
                    for (int i = 1; i < numbers.Length; i++)
                    {
                        if (symbols[i - 1] == '-')
                            answer -= double.Parse(numbers[i]);
                        else if (symbols[i - 1] == '+')
                            answer += double.Parse(numbers[i]);
                        else if (symbols[i - 1] == '/' && numbers[i] != "0")
                            answer /= double.Parse(numbers[i]);
                        else if (symbols[i - 1] == '*')
                            answer *= double.Parse(numbers[i]);
                        else
                        {
                            throw new System.Exception();
                        }
                    }
                    Output.Content = answer;
                }
                catch
                {
                    Output.Content = "Îøèáêà!";
                    Output.Foreground = Brushes.Red;
                }
            }
            else
            {
                Output.Content = "Îøèáêà!";
                Output.Foreground = Brushes.Red;
            }
        }

        private void Clear_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Output.Content = null;
        }
    }
}

