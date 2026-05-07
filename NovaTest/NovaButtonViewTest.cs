// Author: Connor Hay
using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Moq;
using NovaChat.Views.Components.Elements;

namespace NovaTest;

public class NovaButtonViewTest : BunitContext
{
    [Fact]
    public void OnClick()
    {
        // Arrange
        JSInterop.Setup<object>("matBlazor.matButton.init", _ => true);
        Mock<Action<MouseEventArgs>> mockAction = new Mock<Action<MouseEventArgs>>();
        IRenderedComponent<NovaButtonView> component =
            Render<NovaButtonView>(parameterBuilder: builder =>
                builder.Add(p => p.OnClick, mockAction.Object).AddChildContent("Test"));

        // Act
        component.Find("button").Click();

        // Assert
        mockAction.Verify(action => action(It.IsAny<MouseEventArgs>()), Times.Once);
    }
}