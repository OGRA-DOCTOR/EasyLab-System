using System;
using System.Globalization;
using System.Windows.Data;

namespace EasyLab.Client.Desktop.Converters
{
    public class BooleanToTextConverter : IValueConverter
    {
        // ConverterParameter format: "TrueText,FalseText"
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var texts = (parameter as string)?.Split(',');
            var trueText = texts != null && texts.Length > 0 ? texts[0] : "Busy";
            var falseText = texts != null && texts.Length > 1 ? texts[1] : "Ready";
            var b = value is bool bv && bv;
            return b ? trueText : falseText;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}


