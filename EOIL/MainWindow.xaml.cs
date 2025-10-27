using System;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;

namespace EOIL
{
    public partial class MainWindow : Window
    {
        private bool _isCollapsed = false;

        public MainWindow()
        {
            InitializeComponent();
            InitVersion();
            ApplyCollapsedState();
        }

        private void InitVersion()
        {
            var version = Assembly.GetExecutingAssembly().GetName().Version;
            if (VersionText != null && version != null)
                VersionText.Text = $"Version {version.ToString(4)}";
        }

        private void CollapseButton_Click(object sender, RoutedEventArgs e)
        {
            _isCollapsed = !_isCollapsed;
            ApplyCollapsedState();
        }

        private void ApplyCollapsedState()
        {
            if (_isCollapsed)
            {
                // ===== СВЁРНУТОЕ МЕНЮ =====
                SideMenuColumn.Width = new GridLength(50);
                CollapseIcon.Text = "⮞";
                CollapseLabel.Visibility = Visibility.Collapsed;
                CollapseButton.ToolTip = "Развернуть меню";

                foreach (var child in MenuItemsPanel.Children)
                {
                    if (child is Button btn)
                    {
                        // Достаём шаблон кнопки
                        btn.ApplyTemplate();
                        var root = btn.Template.FindName("BtnLayoutRoot", btn) as Grid;
                        var icon = btn.Template.FindName("IconBox", btn) as FrameworkElement;
                        var caption = btn.Template.FindName("CaptionText", btn) as FrameworkElement;

                        if (root != null && icon != null && caption != null)
                        {
                            // 1. Удаляем колонку для текста
                            root.ColumnDefinitions.Clear();
                            root.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Star) });

                            // 2. Центрируем иконку
                            Grid.SetColumn(icon, 0);
                            icon.HorizontalAlignment = HorizontalAlignment.Center;
                            icon.VerticalAlignment = VerticalAlignment.Center;
                            icon.Margin = new Thickness(0);

                            // 3. Скрываем текст
                            caption.Visibility = Visibility.Collapsed;
                        }

                        // Tooltip = имя роли
                        if (btn.ToolTip == null)
                            btn.ToolTip = btn.Content?.ToString();
                    }
                }
            }
            else
            {
                // ===== РАЗВЁРНУТОЕ МЕНЮ =====
                SideMenuColumn.Width = new GridLength(180);
                CollapseIcon.Text = "⮜";
                CollapseLabel.Visibility = Visibility.Visible;
                CollapseButton.ToolTip = "Свернуть меню";

                foreach (var child in MenuItemsPanel.Children)
                {
                    if (child is Button btn)
                    {
                        btn.ApplyTemplate();
                        var root = btn.Template.FindName("BtnLayoutRoot", btn) as Grid;
                        var icon = btn.Template.FindName("IconBox", btn) as FrameworkElement;
                        var caption = btn.Template.FindName("CaptionText", btn) as FrameworkElement;

                        if (root != null && icon != null && caption != null)
                        {
                            // Возвращаем две колонки: иконка + текст
                            root.ColumnDefinitions.Clear();
                            root.ColumnDefinitions.Add(new ColumnDefinition() { Width = GridLength.Auto });
                            root.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Star) });

                            // Иконка слева, выравниваем по левому краю
                            Grid.SetColumn(icon, 0);
                            icon.HorizontalAlignment = HorizontalAlignment.Left;
                            icon.Margin = new Thickness(12, 0, 8, 0);

                            // Текст снова показываем
                            Grid.SetColumn(caption, 1);
                            caption.Visibility = Visibility.Visible;
                        }

                        btn.ToolTip = null;
                    }
                }
            }
        }
    }
}
