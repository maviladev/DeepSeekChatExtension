#nullable enable

using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace DeepSeekChatExtension
{
    /// <summary>
    /// Interaction logic for DeepSeekChatToolWindowControl.
    /// </summary>
    public partial class DeepSeekChatToolWindowControl : UserControl
    {
        public ObservableCollection<ChatMessage> Messages { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeepSeekChatToolWindowControl"/> class.
        /// </summary>
        public DeepSeekChatToolWindowControl()
        {
            this.InitializeComponent();
            Messages = new ObservableCollection<ChatMessage>();
            MessagesItemsControl.ItemsSource = Messages;

            // Add welcome message
            AddMessage("Welcome to DeepSeek Chat! How can I help you with your code today?", isUser: false);
        }

        /// <summary>
        /// Handles click on the button by displaying a message box.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The event args.</param>
        //[SuppressMessage("Microsoft.Globalization", "CA1300:SpecifyMessageBoxOptions", Justification = "Sample code")]
        //[SuppressMessage("StyleCop.CSharp.NamingRules", "SA1300:ElementMustBeginWithUpperCaseLetter", Justification = "Default event handler naming pattern")]
        //private void button1_Click(object sender, RoutedEventArgs e)
        //{
        //    MessageBox.Show(
        //        string.Format(System.Globalization.CultureInfo.CurrentUICulture, "Invoked '{0}'", this.ToString()),
        //        "DeepSeekChatToolWindow");
        //}

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            SendMessage();
        }

        private void MessageTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                SendMessage();
                e.Handled = true;
            }
        }

        private void SendMessage()
        {
            var message = MessageTextBox.Text.Trim();
            if (string.IsNullOrEmpty(message))
                return;

            // Add user message
            AddMessage(message, isUser: true);
            MessageTextBox.Clear();

            // Simulate AI response (will be replaced with actual API call later)
            SimulateAIResponse(message);
        }

        private void AddMessage(string message, bool isUser)
        {
            var chatMessage = new ChatMessage
            {
                Message = message,
                BackgroundColor = isUser ? new SolidColorBrush(Color.FromArgb(255, 0, 120, 215)) :
                                         new SolidColorBrush(Color.FromArgb(255, 240, 240, 240)),
                TextColor = isUser ? Brushes.White : Brushes.Black
            };

            Messages.Add(chatMessage);

            // Scroll to bottom
            Dispatcher.BeginInvoke(new Action(() =>
            {
                MessagesScrollViewer.ScrollToBottom();
            }), System.Windows.Threading.DispatcherPriority.Background);
        }

        private async void SimulateAIResponse(string userMessage)
        {
            StatusText.Text = "Thinking...";

            // Simulate API delay
            await System.Threading.Tasks.Task.Delay(1000);

            var response = $"I received your message: \"{userMessage}\". This will be replaced with actual DeepSeek API response in the next phase.";
            AddMessage(response, isUser: false);

            StatusText.Text = "Ready";
        }
    }

    public class ChatMessage
    {
        public string? Message { get; set; }
        public Brush? BackgroundColor { get; set; }
        public Brush? TextColor { get; set; }
    }
}