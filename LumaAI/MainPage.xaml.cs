using System;
using Windows.UI.Xaml.Controls;

namespace LumaAI
{
    public sealed partial class MainPage : Page
    {
        private const string ChatUrl =
            "https://giga50.github.io/LumaAi/";

        public MainPage()
        {
            InitializeComponent();
            ChatWebView.Navigate(new Uri(ChatUrl));
        }
    }
}
