using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Threading;
using Basalto.Core.Controls;
using BslNotification = Basalto.Wpf.Controls.Notification;

namespace Basalto.Wpf.Tests;

[Collection("WpfApplication")]
public sealed class NotificationTemplateTests
{
    private static void RunSta(Action action)
    {
        Exception? error = null;
        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                error = ex;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (error is not null)
        {
            ExceptionDispatchInfo.Capture(error).Throw();
        }
    }

    private static void EnsureApplication()
    {
        if (Application.Current is null)
        {
            _ = new Application();
        }

        var resources = Application.Current!.Resources;
        if (resources.MergedDictionaries.Count == 0)
        {
            resources.MergedDictionaries.Add(new ResourceDictionary
            {
                Source = new Uri("/Basalto.Wpf;component/Themes/Generated/Light.xaml", UriKind.Relative),
            });
            resources.MergedDictionaries.Add(new ResourceDictionary
            {
                Source = new Uri("/Basalto.Wpf;component/Themes/Controls.xaml", UriKind.Relative),
            });
        }
    }

    private static BslNotification CreateNotification()
    {
        EnsureApplication();

        var notification = new BslNotification();
        notification.ApplyTemplate();
        if (VisualTreeHelper.GetChildrenCount(notification) == 0)
        {
            var dictionary = new ResourceDictionary
            {
                Source = new Uri("/Basalto.Wpf;component/Themes/Controls.xaml", UriKind.Relative),
            };
            if (dictionary[typeof(BslNotification)] is Style style)
            {
                notification.Style = style;
                notification.ApplyTemplate();
            }
        }

        return notification;
    }

    private static FrameworkElement Root(BslNotification notification) =>
        (FrameworkElement)VisualTreeHelper.GetChild(notification, 0);

    private static void Pump(TimeSpan duration)
    {
        var frame = new DispatcherFrame();
        var timer = new DispatcherTimer { Interval = duration };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            frame.Continue = false;
        };
        timer.Start();
        Dispatcher.PushFrame(frame);
    }

    private static List<T> FindVisualChildren<T>(DependencyObject root)
        where T : DependencyObject
    {
        var results = new List<T>();
        int count = VisualTreeHelper.GetChildrenCount(root);
        for (int i = 0; i < count; i++)
        {
            DependencyObject child = VisualTreeHelper.GetChild(root, i);
            if (child is T typed)
            {
                results.Add(typed);
            }

            results.AddRange(FindVisualChildren<T>(child));
        }

        return results;
    }

    [Fact]
    public void Notification_SeverityError_AppliesSeverityIconAndAccent()
    {
        RunSta(() =>
        {
            var notification = CreateNotification();
            notification.Severity = InfoBarSeverity.Error;

            var icon = Root(notification).FindName("PART_Icon") as System.Windows.Shapes.Path;
            var accent = Root(notification).FindName("Accent") as Border;

            Assert.NotNull(icon);
            Assert.NotNull(accent);
            Assert.Same(
                Application.Current!.Resources["BasaltoBrushNotificationErrorOnContainer"],
                icon!.Stroke);
            Assert.Same(
                Application.Current.Resources["BasaltoBrushNotificationErrorAccent"],
                accent!.Background);
        });
    }

    [Fact]
    public void Notification_EmptyActionTexts_CollapseActionsPanel()
    {
        RunSta(() =>
        {
            var notification = CreateNotification();
            Assert.True(notification.HasActions);

            notification.ConfirmText = null;
            notification.CancelText = null;

            var confirm = Root(notification).FindName("PART_ConfirmButton") as Button;
            var cancel = Root(notification).FindName("PART_CancelButton") as Button;

            Assert.False(notification.HasActions);
            Assert.NotNull(confirm);
            Assert.NotNull(cancel);
            Assert.Equal(Visibility.Collapsed, confirm!.Visibility);
            Assert.Equal(Visibility.Collapsed, cancel!.Visibility);
        });
    }

    [Fact]
    public void Notification_Default_LaysOutLikeWinForms()
    {
        RunSta(() =>
        {
            var notification = CreateNotification();
            notification.Width = 380;
            notification.Title = "Título";
            notification.Message = "Mensaje";
            notification.IsOpen = true;
            notification.Measure(new Size(380, double.PositiveInfinity));
            notification.Arrange(new Rect(0, 0, 380, notification.DesiredSize.Height));

            var title = (FrameworkElement)Root(notification).FindName("PART_Title")!;
            var message = (FrameworkElement)Root(notification).FindName("PART_Message")!;
            var confirm = (FrameworkElement)Root(notification).FindName("PART_ConfirmButton")!;
            var cancel = (FrameworkElement)Root(notification).FindName("PART_CancelButton")!;
            var close = (FrameworkElement)Root(notification).FindName("PART_CloseButton")!;
            var icon = (FrameworkElement)Root(notification).FindName("IconBadge")!;

            Assert.Equal(16 + 28 + 10, title.TranslatePoint(new Point(0, 0), notification).X, 3);
            Assert.Equal(14, title.TranslatePoint(new Point(0, 0), notification).Y, 3);
            Assert.True(message.TranslatePoint(new Point(0, 0), notification).Y >= title.TranslatePoint(new Point(0, 0), notification).Y + title.ActualHeight);
            Assert.Equal(34, confirm.ActualHeight, 3);
            Assert.True(confirm.ActualWidth >= 84);
            Assert.True(cancel.TranslatePoint(new Point(0, 0), notification).X < confirm.TranslatePoint(new Point(0, 0), notification).X);
            Assert.Equal(32, close.ActualWidth, 3);
            Assert.Equal(32, close.ActualHeight, 3);
            Assert.Equal(28, icon.ActualWidth, 3);
            Assert.Equal(28, icon.ActualHeight, 3);
        });
    }

    [Fact]
    public void Notification_WithoutContent_HidesIconBadge()
    {
        RunSta(() =>
        {
            var notification = CreateNotification();
            notification.Title = null;
            notification.Message = null;

            var icon = (FrameworkElement)Root(notification).FindName("IconBadge")!;

            Assert.Equal(Visibility.Collapsed, icon.Visibility);
        });
    }

    [Fact]
    public void Notification_NotClosable_HidesCloseButton()
    {
        RunSta(() =>
        {
            var notification = CreateNotification();
            notification.Closable = false;

            var close = Root(notification).FindName("PART_CloseButton") as Button;

            Assert.NotNull(close);
            Assert.Equal(Visibility.Collapsed, close!.Visibility);
        });
    }

    [Fact]
    public void Notification_Closed_OccupiesNoSpace()
    {
        RunSta(() =>
        {
            var notification = CreateNotification();
            notification.Title = "Título";
            notification.Message = "Mensaje";

            notification.Measure(new Size(380, double.PositiveInfinity));
            Assert.Equal(0, notification.DesiredSize.Width);
            Assert.Equal(0, notification.DesiredSize.Height);

            notification.IsOpen = true;
            notification.Measure(new Size(380, double.PositiveInfinity));
            Assert.Equal(380, notification.DesiredSize.Width);
            Assert.True(notification.DesiredSize.Height >= 56);

            notification.IsOpen = false;
            notification.Measure(new Size(380, double.PositiveInfinity));
            Assert.Equal(0, notification.DesiredSize.Height);
        });
    }

    [Fact]
    public void Notification_ConfirmClick_InvokesCallbackAndCloses()
    {
        RunSta(() =>
        {
            var notification = CreateNotification();
            notification.Title = "Título";
            notification.Message = "Mensaje";
            notification.IsOpen = true;
            bool? confirmed = null;
            int openChanged = 0;
            notification.OnConfirm += (_, value) => confirmed = value;
            notification.IsOpenChanged += (_, _) => openChanged++;

            var confirm = (Button)Root(notification).FindName("PART_ConfirmButton")!;
            confirm.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));

            Assert.True(confirmed);
            Assert.False(notification.IsOpen);
            Assert.Equal(1, openChanged);
        });
    }

    [Fact]
    public void Notification_Disabled_UsesDisabledSurfaceAndText()
    {
        RunSta(() =>
        {
            var notification = CreateNotification();
            notification.IsEnabled = false;

            var card = (Border)Root(notification).FindName("Card")!;
            var title = (TextBlock)Root(notification).FindName("PART_Title")!;

            Assert.Same(Application.Current!.Resources["BasaltoBrushSurfaceSunken"], card.Background);
            Assert.Same(Application.Current.Resources["BasaltoBrushOnSurfaceDisabled"], title.Foreground);
        });
    }

    [Fact]
    public void Service_Notify_ShowsStackedToastsInWindowAdornerAndRemovesThem()
    {
        RunSta(() =>
        {
            EnsureApplication();
            var root = new Grid { Background = Brushes.White };
            var window = new Window
            {
                Content = root,
                Width = 640,
                Height = 400,
                WindowStyle = WindowStyle.None,
                ShowInTaskbar = false,
            };
            window.Show();
            window.UpdateLayout();
            try
            {
                using var service = new Basalto.Wpf.Controls.NotificationService(window);
                service.Notify(new Basalto.Wpf.Controls.NotificationMessage
                {
                    Title = "Primero",
                    Severity = InfoBarSeverity.Success,
                    Timeout = 0,
                });
                service.Notify(new Basalto.Wpf.Controls.NotificationMessage
                {
                    Title = "Segundo",
                    Severity = InfoBarSeverity.Error,
                    Timeout = 0,
                    ConfirmText = "Aceptar",
                });
                window.UpdateLayout();

                List<BslNotification> toasts = FindVisualChildren<BslNotification>(window);
                Assert.Equal(2, toasts.Count);
                Assert.Equal("Primero", toasts[0].Title);
                Assert.Equal("Segundo", toasts[1].Title);
                Assert.True(toasts[0].ActualHeight > 0);
                Assert.True(toasts[1].TranslatePoint(new Point(0, 0), window).Y >=
                    toasts[0].TranslatePoint(new Point(0, 0), window).Y + toasts[0].ActualHeight);

                service.CloseAll();
                window.UpdateLayout();

                Assert.Empty(FindVisualChildren<BslNotification>(window));
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void Notification_AutoDismiss_ClosesAfterTimeoutUnlessTimeoutIsZero()
    {
        RunSta(() =>
        {
            var withTimeout = CreateNotification();
            withTimeout.Timeout = 100;
            withTimeout.IsOpen = true;
            Pump(TimeSpan.FromMilliseconds(350));
            Assert.False(withTimeout.IsOpen);

            var persistent = CreateNotification();
            persistent.Timeout = 0;
            persistent.IsOpen = true;
            Pump(TimeSpan.FromMilliseconds(350));
            Assert.True(persistent.IsOpen);

            persistent.IsOpen = false;
        });
    }

    [Fact]
    public void Notification_InWindow_LaysOutPartsAndReceivesHitTest()
    {
        RunSta(() =>
        {
            EnsureApplication();
            var root = new Grid { Background = Brushes.White };
            var notification = CreateNotification();
            notification.Title = "Título";
            notification.Message = "Mensaje";
            notification.ConfirmText = "Aceptar";
            notification.CancelText = "Cancelar";
            notification.IsOpen = true;
            root.Children.Add(notification);
            var window = new Window
            {
                Content = root,
                Width = 640,
                Height = 400,
                WindowStyle = WindowStyle.None,
                ShowInTaskbar = false,
            };
            window.Show();
            window.UpdateLayout();
            try
            {
                var card = (Border)Root(notification).FindName("Card")!;
                var title = (TextBlock)Root(notification).FindName("PART_Title")!;
                var confirm = (Button)Root(notification).FindName("PART_ConfirmButton")!;

                Assert.Equal(380, card.ActualWidth);
                Assert.True(card.ActualHeight >= 56);
                Assert.True(title.ActualWidth > 0);
                Assert.True(title.ActualHeight > 0);
                Assert.True(confirm.ActualWidth >= 84);
                Assert.True(confirm.ActualHeight > 0);

                Point center = confirm.TranslatePoint(
                    new Point(confirm.ActualWidth / 2, confirm.ActualHeight / 2),
                    window);
                HitTestResult? hit = VisualTreeHelper.HitTest(window, center);
                Assert.NotNull(hit);
                DependencyObject? current = hit!.VisualHit;
                bool insideConfirm = false;
                while (current is not null)
                {
                    if (ReferenceEquals(current, confirm))
                    {
                        insideConfirm = true;
                        break;
                    }

                    current = VisualTreeHelper.GetParent(current)
                        ?? LogicalTreeHelper.GetParent(current) as DependencyObject;
                }

                Assert.True(insideConfirm);
            }
            finally
            {
                window.Close();
            }
        });
    }
}
