using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Escuela.Interface;
using Escuela.Model;
using Escuela.Repository;
using System.Collections.ObjectModel;

namespace Escuela.ViewModel
{
    public partial class CardViewModel : ObservableObject
    {
        private IClasesRepository _as = new ClasesRepositoy();

        [ObservableProperty]
        private ObservableCollection<Asignaturas> asignaturas;

        public CardViewModel()
        {
            Asignaturas = new ObservableCollection<Asignaturas>();
        }

        [RelayCommand]
        public void GetAllAsignaturas()
        {
            Asignaturas.Clear();

            foreach (var item in _as.GetAllAsignaturas())
            {
                Asignaturas.Add(item);
            }
        }
    }
}