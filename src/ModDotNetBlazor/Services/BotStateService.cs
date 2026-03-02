using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ModDotNetBlazor.Services
{
    public class BotStateService : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private Dictionary<string, string?> _selectedParts = new();

        public IReadOnlyDictionary<string, string?> SelectedParts => _selectedParts;

        public void SelectPart(string category, string? partId)
        {
            if (_selectedParts.TryGetValue(category, out var current) && current == partId)
                return;

            _selectedParts[category] = partId;
            NotifyPropertyChanged(nameof(SelectedParts));
        }

        public string? GetSelectedPart(string category)
        {
            return _selectedParts.TryGetValue(category, out var partId) ? partId : null;
        }

        protected void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
