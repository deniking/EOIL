using System;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Controls.Primitives;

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
                // панель узкая
                SideMenuColumn.Width = new GridLength(50);
                CollapseIcon.Text = "⮞";
                CollapseLabel.Visibility = Visibility.Collapsed;
                CollapseButton.ToolTip = "Развернуть меню";

                foreach (var child in MenuItemsPanel.Children)
                {
                    if (child is Button btn)
                    {
                        // 1. сохранить текст если не сохраняли
                        if (btn.Tag == null)
                            btn.Tag = btn.Content;

                        // 2. убрать текст
                        btn.Content = null;

                        // 3. тултип = роль
                        if (btn.Tag is string roleName)
                            btn.ToolTip = roleName;

                        // 4. Перестроить внутреннюю сетку шаблона, чтобы квадрат стал по центру
                        btn.ApplyTemplate();

                        var root = btn.Template.FindName("BtnLayoutRoot", btn) as Grid;
                        var icon = btn.Template.FindName("IconBox", btn) as FrameworkElement;
                        var caption = btn.Template.FindName("CaptionText", btn) as FrameworkElement;

                        if (root != null && icon != null && caption != null)
                        {
                            // делаем одну колонку (вся ширина под иконку)
                            root.ColumnDefinitions.Clear();
                            root.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Star) });

                            Grid.SetColumn(icon, 0);
                            icon.Margin = new Thickness(0, 0, 0, 0);
                            icon.HorizontalAlignment = HorizontalAlignment.Center;

                            // текст вообще прячем
                            caption.Visibility = Visibility.Collapsed;
                        }

                        // ещё чуть-чуть визуального выравнивания кнопки
                        btn.Padding = new Thickness(0);
                        btn.HorizontalContentAlignment = HorizontalAlignment.Stretch;
                    }
                }
            }
            else
            {
                // панель широкая
                SideMenuColumn.Width = new GridLength(180);
                CollapseIcon.Text = "⮜";
                CollapseLabel.Visibility = Visibility.Visible;
                CollapseButton.ToolTip = "Свернуть меню";

                foreach (var child in MenuItemsPanel.Children)
                {
                    if (child is Button btn)
                    {
                        // вернуть текст
                        if (btn.Tag is string savedText)
                            btn.Content = savedText;

                        btn.ToolTip = null;

                        // вернуть шаблонную сетку в режим "иконка слева + текст справа"
                        btn.ApplyTemplate();

                        var root = btn.Template.FindName("BtnLayoutRoot", btn) as Grid;
                        var icon = btn.Template.FindName("IconBox", btn) as FrameworkElement;
                        var caption = btn.Template.FindName("CaptionText", btn) as FrameworkElement;

                        if (root != null && icon != null && caption != null)
                        {
                            root.ColumnDefinitions.Clear();
                            root.ColumnDefinitions.Add(new ColumnDefinition() { Width = GridLength.Auto });
                            root.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Star) });

                            Grid.SetColumn(icon, 0);
                            icon.Margin = new Thickness(14, 0, 10, 0);
                            icon.HorizontalAlignment = HorizontalAlignment.Left;

                            Grid.SetColumn(caption, 1);
                            caption.Visibility = Visibility.Visible;
                        }

                        // вернуть отступы и выравнивание как было
                        btn.Padding = new Thickness(12, 6, 12, 6);
                        btn.HorizontalContentAlignment = HorizontalAlignment.Left;
                    }
                }
            }
        }
    }
}
