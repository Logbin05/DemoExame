using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace FullDemo2.Models
{
    public partial class Product {
        public string ImageFullPath
        {
            get
            {
                var basePath = AppDomain.CurrentDomain.BaseDirectory;
                var defaultPath = Path.Combine(basePath, "Resources", "picture.png");

                if (string.IsNullOrWhiteSpace(Image))
                    return defaultPath;

                string imagePath = Path.Combine(basePath, "Resources", Image);
                if (!File.Exists(imagePath))
                    return defaultPath;

                return imagePath;
            }
        }

        public string FullName
        {
            get
            {
                var _fullName = $"{Category.Name} | {Name}";
                return _fullName;
            }
        }

        public string RowColor
        {
            get
            {
                if (Amount == 0)
                    return "lightblue";
                else if (Discount > 15)
                    return "#2E8B57";
                else return "#FFFFFF";
            }
        }

        public Visibility PriceVisiblity
        {
            get
            {
                if (Discount > 0)
                    return Visibility.Collapsed;
                else return Visibility.Visible;
            }
        }

        public Visibility DiscountPriceVisibility
        {
            get
            {
                if (Discount > 15)
                    return Visibility.Visible;
                else return Visibility.Collapsed;
            }
        }

        public decimal? DiscountPrice
        {
            get
            {
                return Price - (Price * Discount / 100);
            }
        }
    }
}
