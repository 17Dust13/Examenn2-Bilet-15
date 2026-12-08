using System;
using System.Globalization;
using System.Windows.Forms;

public class Examen : Form
{
    TextBox text = new();
    ListBox list = new();
    Label sum = new();

    public Examen()
    {
        Text = "Валідація введення";
        Width = 350;
        Height = 300;

        text.SetBounds(20, 20, 200, 25);
        Button button = new() { Text = "Додати", Left = 230, Top = 18, Width = 90 };
        list.SetBounds(20, 60, 300, 150);
        sum.SetBounds(20, 220, 300, 25);

        button.Click += Button_Click;

        Controls.Add(text);
        Controls.Add(button);
        Controls.Add(list);
        Controls.Add(sum);

        decimal[] prices = { 100m, 200m, 350m };
        decimal total = 0;

        foreach (decimal price in prices)
        {
            list.Items.Add(price);
            total += price;
        }

        sum.Text = $"Сума: {total}";
    }

    void Button_Click(object? sender, EventArgs e)
    {
        if (!decimal.TryParse(text.Text, NumberStyles.Any,
            CultureInfo.InvariantCulture, out decimal price) || price <= 0)
        {
            MessageBox.Show("Введіть коректне додатне число");
            return;
        }

        list.Items.Add(price);

        decimal total = 0;
        foreach (decimal item in list.Items)
            total += item;

        sum.Text = $"Сума: {total}";
        text.Clear();
    }

    [STAThread]
    static void Main()
    {
        Application.Run(new Examen());
    }
}
