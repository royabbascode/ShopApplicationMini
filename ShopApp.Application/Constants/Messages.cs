namespace ShopApp.Application.Constants
{
    public static class Messages
    {
        public const string IdNegative = "Id mənfi ola bilməz.";
        public const string CategoryNotFound ="Id-si {0} olan kateqoriya tapılmadı.";
        public const string CategoryNameEmpty = "Kateqoriya adı boş ola bilməz.";
        public const string CategoryNameContainsDigit = "Kateqoriya adında rəqəm ola bilməz.";
        public const string CategoryNameTooLong = "Kateqoriya adı maksimum {0} simvol ola bilər.";
        public const string CreateCategoryFirst = "Hələ heç bir kateqoriya yoxdur. Məhsul yaratmazdan əvvəl kateqoriya yaradın (menyu 1).";
        public const string CategoryHasProducts = "Bu kateqoriyada {0} məhsul var, ona görə kateqoriya birbaşa silinə bilməz.";
        public const string NoCategories ="Hələ heç bir kateqoriya yoxdur.";
        public const string NoCategorySearchResults = "Axtarışa uyğun kateqoriya tapılmadı.";

        public const string ProductNotFound = "Id-si {0} olan məhsul tapılmadı.";
        public const string ProductNameEmpty = "Məhsul adı boş ola bilməz.";
        public const string ProductNameTooLong = "Məhsul adı maksimum {0} simvol ola bilər.";
        public const string ProductCountNegative = "Məhsulun sayı mənfi ola bilməz.";
        public const string ProductPriceNegative = "Məhsulun qiyməti mənfi ola bilməz.";
        public const string ProductPriceTooManyDecimals = "Qiymət maksimum {0} onluq rəqəmə malik ola bilər.";
        public const string NoProducts = "Hələ heç bir məhsul yoxdur.";
        public const string NoProductSearchResults = "Axtarışa uyğun məhsul tapılmadı.";
        public const string NoProductsInCategory = "\"{0}\" kateqoriyasında məhsul tapılmadı.";

        public const string CategoryCreated = "Kateqoriya uğurla yaradıldı.";
        public const string CategoryUpdated = "Kateqoriya uğurla yeniləndi.";
        public const string CategoryDeleted = "Kateqoriya uğurla silindi.";
        public const string CategoryAndProductsDeleted = "Kateqoriya və içindəki {0} məhsul uğurla silindi.";
        public const string ProductCreated = "Məhsul uğurla yaradıldı.";
        public const string ProductUpdated = "Məhsul uğurla yeniləndi.";
        public const string ProductDeleted = "Məhsul uğurla silindi.";
    }
}
