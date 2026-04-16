using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace prob3.Conn
{
    public partial class Service
    {
        public string FullPhotoPath
        {
            get
            {
                if (MainImagePath != "")

                    return $"\\Images\\{MainImagePath}";

                else return $"\\Images\\picture.png";
            }
        }
        public Visibility Vis
        {
            get
            {
                if (Discount == 0) return Visibility.Collapsed; else return Visibility.Visible;
            }
        }
        public string FullCost
        {
            get
            {
                if (Discount > 0)
                    return $"{(double)Cost - ((double)Cost * Discount)}";
                else return Cost.ToString();
            }
        }
        public double FullCostNumeric
        {
            get
            {
                if (Discount > 0)
                    return (double)Cost - ((double)Cost * (double)Discount);
                else
                    return (double)Cost;
            }
        }
        public string Duration
        {
            get
            {
                return $"рублей за {(double)DurationInSeconds / 60} минут";
            }
        }
        public string Disc
        {
            get
            {
                if (Discount > 0)
                return $"* скидка {Discount * 100} ";
                else return $" ";
            } 
           
        }
        public string Bak
        {
            get
            {
                if (Discount > 0)
                    return $"LightGreen";
                else return $"White";
            }
        }
    }
}
