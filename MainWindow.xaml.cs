using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Web.WebView2.Wpf;

namespace Klever;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        AddTab("https://www.google.com");
    }

    private WebView2? CurrentBrowser =>
        (Tabs.SelectedItem as TabItem)?.Content as WebView2;

    private void AddTab(string address)
    {
        var browser = new WebView2();

        var title = new TextBlock
        {
            Text = "Новая вкладка",
            MaxWidth = 160,
            TextTrimming = TextTrimming.CharacterEllipsis,
            VerticalAlignment = VerticalAlignment.Center
        };

        var closeButton = new Button
        {
            Content = "×",
            Padding = new Thickness(5, 0, 5, 0),
            Margin = new Thickness(8, 0, 0, 0),
            ToolTip = "Закрыть вкладку"
        };

        var header = new StackPanel
        {
            Orientation = Orientation.Horizontal
        };

        header.Children.Add(title);
        header.Children.Add(closeButton);

        var tab = new TabItem
        {
            Header = header,
            Content = browser
        };

        closeButton.Click += (_, e) =>
        {
            e.Handled = true;
            Tabs.Items.Remove(tab);
            browser.Dispose();

            if (Tabs.Items.Count == 0)
                AddTab("https://www.google.com");
        };

        browser.SourceChanged += (_, _) =>
        {
            if (Tabs.SelectedItem == tab)
                AddressBox.Text = browser.Source?.ToString() ?? "";
        };

        browser.NavigationCompleted += (_, _) =>
        {
            var pageTitle = browser.CoreWebView2?.DocumentTitle;
            title.Text = string.IsNullOrWhiteSpace(pageTitle)
                ? "Вкладка"
                : pageTitle;
        };

        Tabs.Items.Add(tab);
        Tabs.SelectedItem = tab;
        browser.Source = new Uri(address);
    }

    private void Navigate(string input)
    {
        input = input.Trim();
        if (string.IsNullOrEmpty(input) || CurrentBrowser is null)
            return;

        string address;

        if (Uri.TryCreate(input, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp
                || uri.Scheme == Uri.UriSchemeHttps))
        {
            address = uri.ToString();
        }
        else if (!input.Contains(' ') && input.Contains('.'))
        {
            address = "https://" + input;
        }
        else
        {
            address = "https://www.google.com/search?q="
                + Uri.EscapeDataString(input);
        }

        if (Uri.TryCreate(address, UriKind.Absolute, out var result))
            CurrentBrowser.Source = result;
    }

    private void AddressBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            Navigate(AddressBox.Text);
            e.Handled = true;
        }
    }

    private void NewTab_Click(object sender, RoutedEventArgs e) =>
        AddTab("https://www.google.com");

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        if (CurrentBrowser?.CanGoBack == true)
            CurrentBrowser.GoBack();
    }

    private void Forward_Click(object sender, RoutedEventArgs e)
    {
        if (CurrentBrowser?.CanGoForward == true)
            CurrentBrowser.GoForward();
    }

    private void Reload_Click(object sender, RoutedEventArgs e) =>
        CurrentBrowser?.Reload();

    private void Tabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.Source == Tabs && AddressBox != null)
            AddressBox.Text = CurrentBrowser?.Source?.ToString() ?? "";
    }

    private void Theme_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (Header is null || ThemeBox is null)
            return;

        var colors = ThemeBox.SelectedIndex switch
        {
            1 => ("#592B40", "#B85845"),
            2 => ("#123B59", "#225F77"),
            _ => ("#163B37", "#292049")
        };

        Header.Background = new LinearGradientBrush(
            (Color)ColorConverter.ConvertFromString(colors.Item1),
            (Color)ColorConverter.ConvertFromString(colors.Item2),
            45);
    }
}
