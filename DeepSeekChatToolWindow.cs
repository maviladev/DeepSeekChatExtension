using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using Microsoft.VisualStudio.Shell;

namespace DeepSeekChatExtension
{
    /// <summary>
    /// This class implements the tool window exposed by this package and hosts a user control.
    /// </summary>
    /// <remarks>
    /// In Visual Studio tool windows are composed of a frame (implemented by the shell) and a pane,
    /// usually implemented by the package implementer.
    /// <para>
    /// This class derives from the ToolWindowPane class provided from the MPF in order to use its
    /// implementation of the IVsUIElementPane interface.
    /// </para>
    /// </remarks>
    [Guid("7d0fdf42-880a-49b1-b5ae-d1843f6f7f31")]
    public class DeepSeekChatToolWindow : ToolWindowPane
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeepSeekChatToolWindow"/> class.
        /// </summary>
        public DeepSeekChatToolWindow() : base(null)
        {
            this.Caption = "DeepSeek Chat";

            // Create the WPF control that will host our chat UI
            var chatControl = new DeepSeekChatToolWindowControl();
            this.Content = chatControl;
        }
    }
}
