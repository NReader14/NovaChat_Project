using System;
using System.Collections.Generic;
using System.Text;
using Bunit;
using NovaChat.Views.Components;
using NovaChat.Views.Components.Elements;

namespace NovaTest.ResetPassword
{
    public class SubmitResetEmailViewTest : BunitContext
    {
        [Fact]
        public void SubmitResetEmailView_RendersCorrectly()
        {
            // Arrange
            var cut = Render<SubmitResetEmailView>();
            // Act
            cut.Find("button").Click();
  
            // Assert
            
        }
    }
}