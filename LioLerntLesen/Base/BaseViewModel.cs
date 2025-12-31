using CommunityToolkit.Mvvm.ComponentModel;
using System.Runtime.CompilerServices;
using LioLerntLesen.Helpers;

#nullable enable
namespace LioLerntLesen.Base
{
    public abstract class BaseViewModel : ObservableRecipient
    {
        /// <summary>
        /// Raises the PropertyChanged event for the specified property on the UI thread.
        /// </summary>
        /// <remarks>Use this method to notify listeners of property changes from any thread. The event
        /// will always be raised on the UI thread, ensuring thread safety for UI-bound data bindings.</remarks>
        /// <param name="propertyName">The name of the property that changed. This value is optional and is automatically provided by the compiler
        /// when called from a property setter.</param>
        protected void RaisePropertyChangedOnUI([CallerMemberName] string? propertyName = null)
        {
            DispatcherHelper.CheckBeginInvokeOnUI(() => OnPropertyChanged(propertyName));
        }

        /// <summary>
        /// Raises the PropertyChanged event for the specified property names on the UI thread.
        /// </summary>
        /// <remarks>This method ensures that property change notifications are dispatched on the UI
        /// thread, which is required for data binding scenarios in UI frameworks such as WinUI. Use this method
        /// when property changes may occur on a background thread to avoid cross-thread exceptions.</remarks>
        /// <param name="propertyNames">An array of property names for which to raise the PropertyChanged event. Each name should correspond to a
        /// property on the object.</param>
        protected void RaisePropertyChangedOnUI(params string[] propertyNames)
        {
            DispatcherHelper.CheckBeginInvokeOnUI(() =>
            {
                foreach (var name in propertyNames)
                {
                    OnPropertyChanged(name);
                }
            });
        }
    }
}
