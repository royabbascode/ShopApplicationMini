namespace ShopApp.ConsoleUI.Constants
{
    public static class UiMessages
    {
        // Menu
        public const string MenuTitle = "===== SHOP APPLICATION =====";
        public const string MenuCategoriesHeader = "--- Kateqoriyalar ---";
        public const string MenuProductsHeader = "--- Məhsullar ---";
        public const string MenuCreateCategory = "1.  Kateqoriya yarat";
        public const string MenuUpdateCategory = "2.  Kateqoriyanı yenilə";
        public const string MenuDeleteCategory = "3.  Kateqoriyanı Id ilə sil";
        public const string MenuGetCategoryById = "4.  Kateqoriyanı Id ilə göstər";
        public const string MenuSortCategories = "5.  Kateqoriyaları ada görə sırala";
        public const string MenuSearchCategories = "6.  Kateqoriyaları ada görə axtar";
        public const string MenuGetAllCategories = "7.  Bütün kateqoriyaları göstər";
        public const string MenuCreateProduct = "8.  Məhsul yarat";
        public const string MenuUpdateProduct = "9.  Məhsulu yenilə";
        public const string MenuDeleteProduct = "10. Məhsulu Id ilə sil";
        public const string MenuGetProductById = "11. Məhsulu Id ilə göstər";
        public const string MenuSearchProducts = "12. Məhsulları ada görə axtar";
        public const string MenuFilterProducts = "13. Məhsulları kateqoriya adına görə filtrlə";
        public const string MenuSortProducts = "14. Məhsulları qiymətə görə sırala";
        public const string MenuGetAllProducts = "15. Bütün məhsulları göstər";
        public const string MenuExit = "0.  Çıxış";
        public const string MenuChoicePrompt = "Seçiminiz (0-15): ";

        // Prompts
        public const string PromptId = "Id daxil edin: ";
        public const string PromptCategoryName = "Kateqoriya adı: ";
        public const string PromptNewCategoryName = "Yeni kateqoriya adı: ";
        public const string PromptProductName = "Məhsul adı: ";
        public const string PromptProductCount = "Məhsulun sayı: ";
        public const string PromptProductPrice = "Məhsulun qiyməti: ";
        public const string PromptCategoryId = "Kateqoriya Id: ";
        public const string PromptSearchText = "Axtarış mətni: ";
        public const string PromptCategoryNameFilter = "Kateqoriya adı (tam uyğunluq): ";
        public const string PromptContinue = "Davam etmək üçün Enter basın...";

        // Input format errors
        public const string InvalidMenuChoice = "Yanlış seçim. 0 ilə 15 arasında ədəd daxil edin.";
        public const string InvalidInteger = "Yanlış format. Tam ədəd daxil edin.";
        public const string InvalidDecimal = "Yanlış format. Qiymət daxil edin (məsələn 12.5 və ya 12,5).";

        // General
        public const string UnexpectedError = "Gözlənilməz xəta baş verdi. Zəhmət olmasa yenidən cəhd edin.";
        public const string InputEnded = "Giriş bağlandı. Proqram sonlandırılır.";
        public const string Goodbye = "Sağ olun!";

        // Display labels
        public const string LabelId = "Id";
        public const string LabelName = "Ad";
        public const string LabelCount = "Say";
        public const string LabelPrice = "Qiymət";
        public const string LabelCategory = "Kateqoriya";
        public const string LabelCreatedDate = "Yaradılma tarixi";
    }
}
