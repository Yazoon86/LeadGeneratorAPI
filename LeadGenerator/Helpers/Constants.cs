namespace LeadGenerator.Helpers
{
    public class Constants
    {
        public const string UNITED_STATES_DOLLAR_SYMBOL = "USD";
        public const string EURO_SYMBOL = "EUR";
        public const string GOLD_METAL_SYMBOL = "XAU";
        public const string GOLD_METAL_NAME = "gold";
        public const string WrongTableCount = "WrongTableCount";
        public const decimal SpotPriceShift = 0.50M;
        public const long WeightUnitIdGram = 1;

        #region General
        public const bool BlError = false;
        public const bool BlSuccess = true;
        public const string Failure = "failure";
        public const string Error = "Error";
        public const string Success = "Success";
        public const string NoTables = "NoTables";
        public const string NoRecords = "NoRecords";
        public const string ZeroRowsAffected = "ZeroRowsAffected";
        public const string ErrorUploadingBusinessVerification = "ErrorUploadingBusinessVerification";
        public const string SaveJsDirectoryNotFound = "SaveJsDirectoryNotFound";
        public const string SaveEmpDirectoryNotFound = "SaveEmpDirectoryNotFound";
        public const string InvalidEmailOrPwd = "ERROR_INVALID_EMAIL_OR_PASSWORD";
        public const string UserNotActive = "UserNotActive";
        public const string UserNotApproved = "UserNotApproved";
        public const string NatId = "NatId";
        public const string WeightUnitGramSymbol = "g";
        #endregion

        #region Database table: user
        public const string UserTableName = "user";
        public const string UserId = "user_id";
        public const string UserName = "user_name";
        public const string UserPassword = "user_password";
        public const string UserActive = "user_active";
        public const string UserFirstName = "user_first_name";
        public const string UserLastName = "user_last_name";
        public const string UserPhoto = "user_photo";
        public const string UserNatIdPhoto = "user_nat_id_photo";
        public const string UserLoginCounter = "user_login_counter";
        public const string UserApproved = "user_approved";
        public const string UserDateCreated = "user_date_created";
        public const string UserTel = "user_tel";
        public const string UserEmail = "user_email";
        #endregion

        #region SignUp
        public const string JSNameRequired = "JEWELRY_SHOP_REGISTERED_NAME_REQUIRED";
        public const string JSNameNotAvailable = "JEWELRY_SHOP_REGISTERED_NAME_NOT_AVAILABLE";
        public const string JSNameNotExist = "JEWELRY_SHOP_REGISTERED_NAME_DOES_NOT_EXIST";
        public const string JSAddressRequired = "JEWELRY_SHOP_ADDRESS_REQUIRED";
        public const string JSRegCertFileRequired = "JEWELRY_SHOP_REGISTRATION_CERTIFICATION_FILE_REQUIRED";
        public const string EmpRoleRequired = "EMPLOYEE_JOB_ROLE_REQUIRED";
        public const string UserNameRequired = "USER_NAME_REQUIRED";
        public const string UserNameNotAvailable = "USER_NAME_NOT_AVAILABLE";
        public const string UserFNameRequired = "USER_FIRST_NAME_REQUIRED";
        public const string UserLNameRequired = "USER_LAST_NAME_REQUIRED";
        public const string UserEmailRequired = "USER_EMAIL_REQUIRED";
        public const string UserEmailNotAvailable = "USER_EMAIL_NOT_AVAILABLE";
        public const string UserTelNotAvailable = "USER_TELEPHONE_NOT_AVAILABLE";
        public const string UserPasswordRequired = "USER_PASSWORD_REQUIRED";
        public const string InvalidPasswordPattern = "INVALID_PASSWORD_PATTERN";
        public const string ErrorValidatingSignUpJS = "ERROR_VALIDATING_SIGN_UP_JEWELRY_SHOP";
        public const string ErrorValidatingSignUpEmp = "ERROR_VALIDATING_SIGN_UP_EMPLOYEE";
        public const string ErrorValidatingJSNameAvailability = "ERROR_VALIDATING_JEWELRY_SHOP_REGISTERED_NAME_AVAILABILITY";
        public const string ErrorValidatingJSShopExists = "ERROR_VALIDATING_JEWELRY_SHOP_EXISTS";
        public const string ErrorValidatingUserNameAvailability = "ERROR_VALIDATING_USER_NAME_AVAILABILITY";
        public const string ErrorValidatingUserTelAvailability = "ERROR_VALIDATING_USER_TELEPHONE_AVAILABILITY";
        public const string ErrorValidatingUserEmailAvailability = "ERROR_VALIDATING_USER_EMAIL_AVAILABILITY";
        #endregion

        #region MetalAPI
        public const string GoldPriceTableName = "gold_price";
        public const string GoldPriceId = "gp_id";
        public const string GoldPriceBidValue = "gp_bid_value";
        public const string GoldPriceAskValue = "gp_ask_value";
        public const string GoldPriceLastUpdated = "gp_last_updated";
        public const string GoldPriceChangeAmount = "gp_change_amt";
        public const string GoldPriceChangePercent = "gp_change_per";
        //public const string GoldPriceIsIncrease = "gp_is_increase";
        public const string CouldNotMapJSON = "COULD_NOT_MAP_JSON";
        #endregion

        #region Database table & Constants: Customer
        public const string CustomerTableName = "customer";
        public const string CustomerId = "customer_id";
        public const string CustomerFullName = "customer_full_name";
        public const string CustomerTel = "customer_tel";
        public const string CustomerGender = "customer_gender";
        public const string CustomerAddress = "customer_address";
        public const string CustomerRemarks = "customer_remarks";
        public const string CustomerJsId = "customer_js_id";

        public const string CustomerNameRequired = "CUSTOMER_NAME_REQUIRED";
        public const int CustomerNameAllowedLength = 50;
        public const string CustomerNameExceedsLength = "CUSTOMER_NAME_EXCEEDS_LENGTH";
        public const string CustomerTelRequired = "CUSTOMER_TEL_REQUIRED";
        public const int CustomerTelAllowedLength = 20;
        public const string CustomerTelExceedsLength = "CUSTOMER_TEL_EXCEEDS_LENGTH";
        public const string CustomerAddressRequired = "CUSTOMER_ADDRESS_REQUIRED";
        public const string CustomerJSRequired = "JEWELRY_SHOP_REQUIRED";
        public const string ErrorValidatingCustomer = "ERROR_VALIDATING_CUSTOMER";
        //public const string CustomerJSAlreadyExists = "CUSTOMER_ALREADY_EXISTS";
        #endregion

        #region Database table & Constants: gold_item_category
        public const string GoldItemCategoryTableName = "gold_item_category";
        public const string GoldItemCategoryId = "gic_id";
        public const string GoldItemCategoryPicName = "gic_pic_name";
        public const string GoldItemCategoryRemarks = "gic_remarks";
        #endregion

        #region Database table & Constants: gold_item_category_translation
        public const string GoldItemCategoryTranslationTableName = "gold_item_category_translation";
        public const string GoldItemCategoryTranslationId = "gict_id";
        public const string GoldItemCategoryTranslationGicId = "gict_gic_id";
        public const string GoldItemCategoryTranslationLanguageId = "gict_language_id";
        public const string GoldItemCategoryTranslationDescription = "gict_desc";
        #endregion

        #region Database table & Constants: language
        public const string LanguageTableName = "language";
        public const string LanguageId = "language_id";
        public const string LanguageName = "lang_name";
        public const string LanguageActive = "lang_active";
        public const string LanguageCode = "lang_code";
        public const string LanguageRTL = "lang_rtl";
        #endregion

        #region Database table & Constants: gold_karat
        public const string GoldKaratTableName = "gold_karat";
        public const string GKId = "gk_id";
        public const string GKName = "gk_name";
        public const string GKPurity = "gk_purity";
        public const string GKRemarks = "gk_remarks";
        public const string GKActive = "gk_active";
        #endregion

        #region Database table & Constants: unit_ratio
        public const string UnitRatioTableName = "unit_ratio";
        public const string UrId = "ur_id";
        public const string UrRatio = "ur_ratio";
        #endregion
    }
}