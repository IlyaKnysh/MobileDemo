using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Interfaces;
using OpenQA.Selenium.Interactions;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace MobileDemo.Core.Utils
{
    /// <summary>
    /// Helper class for common mobile gestures like swipe, scroll, tap, etc.
    /// </summary>
    public static class MobileGestureHelpers
    {
        /// <summary>
        /// Swipe from one point to another with custom duration
        /// </summary>
        public static void Swipe(this AppiumDriver driver, Point start, Point end, int durationMs = 1000)
        {
            // Use W3C Actions API for Appium 8.0+
            var pointer = new PointerInputDevice(PointerKind.Touch);
            var sequence = new ActionSequence(pointer);
            
            sequence.AddAction(pointer.CreatePointerMove(CoordinateOrigin.Viewport, start.X, start.Y, TimeSpan.Zero));
            sequence.AddAction(pointer.CreatePointerDown(MouseButton.Left));
            sequence.AddAction(pointer.CreatePause(TimeSpan.FromMilliseconds(100)));
            sequence.AddAction(pointer.CreatePointerMove(CoordinateOrigin.Viewport, end.X, end.Y, TimeSpan.FromMilliseconds(durationMs)));
            sequence.AddAction(pointer.CreatePointerUp(MouseButton.Left));
            
            driver.PerformActions(new List<ActionSequence> { sequence });
        }

        /// <summary>
        /// Swipe up on the screen
        /// </summary>
        public static void SwipeUp(this AppiumDriver driver, double startPercentage = 0.8, double endPercentage = 0.2, int durationMs = 1000)
        {
            var size = driver.Manage().Window.Size;
            var startX = size.Width / 2;
            var startY = (int)(size.Height * startPercentage);
            var endY = (int)(size.Height * endPercentage);

            Swipe(driver, new Point(startX, startY), new Point(startX, endY), durationMs);
        }

        /// <summary>
        /// Swipe down on the screen
        /// </summary>
        public static void SwipeDown(this AppiumDriver driver, double startPercentage = 0.2, double endPercentage = 0.8, int durationMs = 1000)
        {
            var size = driver.Manage().Window.Size;
            var startX = size.Width / 2;
            var startY = (int)(size.Height * startPercentage);
            var endY = (int)(size.Height * endPercentage);

            Swipe(driver, new Point(startX, startY), new Point(startX, endY), durationMs);
        }

        /// <summary>
        /// Swipe left on the screen
        /// </summary>
        public static void SwipeLeft(this AppiumDriver driver, double startPercentage = 0.8, double endPercentage = 0.2, int durationMs = 1000)
        {
            var size = driver.Manage().Window.Size;
            var startX = (int)(size.Width * startPercentage);
            var endX = (int)(size.Width * endPercentage);
            var y = size.Height / 2;

            Swipe(driver, new Point(startX, y), new Point(endX, y), durationMs);
        }

        /// <summary>
        /// Swipe right on the screen
        /// </summary>
        public static void SwipeRight(this AppiumDriver driver, double startPercentage = 0.2, double endPercentage = 0.8, int durationMs = 1000)
        {
            var size = driver.Manage().Window.Size;
            var startX = (int)(size.Width * startPercentage);
            var endX = (int)(size.Width * endPercentage);
            var y = size.Height / 2;

            Swipe(driver, new Point(startX, y), new Point(endX, y), durationMs);
        }

        /// <summary>
        /// Scroll to element by text (Android/iOS compatible)
        /// </summary>
        public static IWebElement ScrollToElement(this AppiumDriver driver, string text, int maxScrolls = 10)
        {
            for (int i = 0; i < maxScrolls; i++)
            {
                try
                {
                    // Try to find element using XPath (works for both Android and iOS)
                    var element = driver.FindElement(By.XPath($"//*[contains(@text, '{text}') or contains(@label, '{text}') or contains(@content-desc, '{text}')]"));
                    if (element.Displayed)
                        return element;
                }
                catch (NoSuchElementException)
                {
                    // Element not found, continue scrolling
                }

                SwipeUp(driver, durationMs: 800);
            }

            throw new NoSuchElementException($"Element with text '{text}' not found after {maxScrolls} scrolls");
        }

        /// <summary>
        /// Tap on specific coordinates
        /// </summary>
        public static void TapAt(this AppiumDriver driver, int x, int y)
        {
            var pointer = new PointerInputDevice(PointerKind.Touch);
            var sequence = new ActionSequence(pointer);
            
            sequence.AddAction(pointer.CreatePointerMove(CoordinateOrigin.Viewport, x, y, TimeSpan.Zero));
            sequence.AddAction(pointer.CreatePointerDown(MouseButton.Left));
            sequence.AddAction(pointer.CreatePause(TimeSpan.FromMilliseconds(100)));
            sequence.AddAction(pointer.CreatePointerUp(MouseButton.Left));
            
            driver.PerformActions(new List<ActionSequence> { sequence });
        }

        /// <summary>
        /// Long press on element
        /// </summary>
        public static void LongPress(this AppiumDriver driver, IWebElement element, int durationMs = 2000)
        {
            var pointer = new PointerInputDevice(PointerKind.Touch);
            var sequence = new ActionSequence(pointer);
            
            var location = element.Location;
            var size = element.Size;
            var centerX = location.X + (size.Width / 2);
            var centerY = location.Y + (size.Height / 2);
            
            sequence.AddAction(pointer.CreatePointerMove(CoordinateOrigin.Viewport, centerX, centerY, TimeSpan.Zero));
            sequence.AddAction(pointer.CreatePointerDown(MouseButton.Left));
            sequence.AddAction(pointer.CreatePause(TimeSpan.FromMilliseconds(durationMs)));
            sequence.AddAction(pointer.CreatePointerUp(MouseButton.Left));
            
            driver.PerformActions(new List<ActionSequence> { sequence });
        }

        /// <summary>
        /// Hide keyboard if visible
        /// </summary>
        public static void HideKeyboard(this AppiumDriver driver)
        {
            try
            {
                if (driver is IHidesKeyboard keyboardDriver)
                {
                    keyboardDriver.HideKeyboard();
                }
            }
            catch (Exception)
            {
                // Keyboard might not be visible, ignore
            }
        }

        /// <summary>
        /// Check if keyboard is displayed
        /// </summary>
        public static bool IsKeyboardShown(this AppiumDriver driver)
        {
            try
            {
                var result = driver.ExecuteScript("mobile: isKeyboardShown");
                return result is bool shown && shown;
            }
            catch (Exception)
            {
                // Could not determine keyboard state, assume false
                return false;
            }
        }
    }
}
