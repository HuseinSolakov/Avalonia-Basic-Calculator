using CommunityToolkit.Mvvm.ComponentModel;
using Calculator.Models;

namespace Calculator.ViewModels;

public partial class ValuesVM : ViewModelBase
{
    [ObservableProperty]
    private string? first_value;
    [ObservableProperty]
    private string? second_value;

   // [ObservableProperty]
 //   private bool[] _operations = new bool[5];

    public ValuesVM() {}
    
    //set
    public ValuesVM(Values values) 
    {
        this.first_value = values.first_value;
        this.second_value = values.second_value;
    }

    //get
    public Values GetValues()
    {
        return new Values() {first_value = this.First_value, second_value = this.Second_value};
    }
}