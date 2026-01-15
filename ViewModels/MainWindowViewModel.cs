using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Calculator.Models;
using System.Linq;

namespace Calculator.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    //ViewModel object
    ValuesVM _values = new ValuesVM();
    
    //first value
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CalculateCommand))]
    private string? _First;

    //second value
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CalculateCommand))]
    private string? _Second;

    //Operations
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CalculateCommand))]
    private bool _Addition;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CalculateCommand))]
    private bool _Substraction;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CalculateCommand))]
    private bool _Multiplication;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CalculateCommand))]
    private bool _Division;

    //Check if the values are not empty.
    private bool CanCalculate() => !string.IsNullOrWhiteSpace(First) && !string.IsNullOrWhiteSpace(Second) &&
    (Addition || Substraction || Multiplication || Division);

    //stores the result
    [ObservableProperty]
    string result = " ";

    //Calculate
    [RelayCommand(CanExecute = nameof(CanCalculate))]
    private void Calculate()
    {
        //set values
        _values = new ValuesVM(new Values() {first_value = First, second_value= Second});
        
        //get values
        Values v = _values.GetValues();

        //temporary string to check if the values are numbers
        string[] temporary = new string[2];

        temporary[0] = v.first_value;
        temporary[1] = v.second_value;
        
        //if its floating point value remove the "." in order to check for symbols
        if(v.first_value.Contains('.') || v.second_value.Contains('.'))
        {
                //get the index of '.'
                int[] index = new int[2];

                index[0] = v.first_value.IndexOf('.');
                index[1] = v.second_value.IndexOf('.');

                //remove "."
                if(index[0] > -1)
                {
                    temporary[0] = v.first_value.Remove(index[0]);
                }
                
                if(index[1] > -1)
                {
                    temporary[1] = v.second_value.Remove(index[1]);
                }
        }

        //check whether the strings contains only numbers
        if(temporary[0].All(char.IsDigit) && temporary[1].All(char.IsDigit))
        {
            double sum = 0;
            Result = " ";

            //Addition
            if(Addition) {sum = double.Parse(v.first_value) + double.Parse(v.second_value);}

            //Subtraction
            if(Substraction)  {sum = double.Parse(v.first_value) - double.Parse(v.second_value);}
    
            //Multiplication
            if(Multiplication) {sum = double.Parse(v.first_value) * double.Parse(v.second_value);}

            //Division
            if(Division) {sum = double.Parse(v.first_value) / double.Parse(v.second_value);}

            Result = sum.ToString();

            First = null;
            Second = null;
        }
        //if the strings contain non-numeric values 
        else
        {
            Result = "Error";
        }
    }
}
