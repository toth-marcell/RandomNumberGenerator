using System;
using CommunityToolkit.Mvvm.Input;
using RandomNumberGenerator.Model;

namespace RandomNumberGenerator.ViewModel
{
    internal class RandomNumberViewModel : ViewModelBase
    {
        private RandomNumberModel _randomNumberModel;
        public int Number { get => _randomNumberModel.Num; }
        public RelayCommand GenerateCommand { get; private set; }
        public RandomNumberViewModel(RandomNumberModel model)
        {
            _randomNumberModel = model;
            _randomNumberModel.NumberGenerated += _randomNumberModel_NumberGenerated;
            GenerateCommand = new RelayCommand(_randomNumberModel.GenerateNumber);
        }
        private void _randomNumberModel_NumberGenerated(object sender, EventArgs e)
        {
            OnPropertyChanged(nameof(Number));
        }
    }
}
