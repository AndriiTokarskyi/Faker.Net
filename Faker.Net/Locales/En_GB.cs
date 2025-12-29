namespace Faker.Locales
{
    // Base English locale class
    [Locale(LocaleType.en)]
    internal class En
    {
        // Name-related properties
        public virtual string[] Title { get { return new string[] { }; } }
        public virtual string[] FirstName { get { return new string[] { }; } }
        public virtual string[] LastName { get { return new string[] { }; } }
        public virtual string[] NamePrefix { get { return new string[] { }; } }
        public virtual string[] NameFormat { get { return new string[] { }; } }

        // Address-related properties
        public virtual string[] CityPrefix { get { return new string[] { }; } }
        public virtual string[] CitySuffix { get { return new string[] { }; } }
        public virtual string[] Country { get { return new string[] { }; } }
        public virtual string[] BuildingNumberFormat { get { return new string[] { }; } }
        public virtual string[] StreetSuffix { get { return new string[] { }; } }
        public virtual string[] SecondaryStreetNameFormat { get { return new string[] { }; } }
        public virtual string[] PostCode { get { return new string[] { }; } }
        public virtual string[] State { get { return new string[] { }; } }
        public virtual string[] StateAbbr { get { return new string[] { }; } }
        public virtual string[] CityNameFormat { get { return new string[] { }; } }
        public virtual string[] StreetNameFormat { get { return new string[] { }; } }
        public virtual string[] StreetAddressFormat { get { return new string[] { }; } }

        // Company-related properties
        public virtual string[] CompanySuffix { get { return new string[] { }; } }
        public virtual string[] CompanyNoun { get { return new string[] { }; } }
        public virtual string[] CompanyAdjective { get { return new string[] { }; } }

        // Phone number format
        public virtual string[] PhoneNumberFormat
        {
            get
            {
                // Default US/International phone formats
                return new[] {
                    "###-###-####",
                    "(###) ###-####",
                    "1-###-###-####",
                    "###.###.####"
                };
            }
        }
    }

    [Locale(LocaleType.en_GB)]
    internal class En_GB : En
    {
        public override string[] PhoneNumberFormat
        {
            get
            {
                return new[] {
                                    "01#### #####",
                                    "01### ######",
                                    "01#1 ### ####",
                                    "011# ### ####",
                                    "02# #### ####",
                                    "03## ### ####",
                                    "055 #### ####",
                                    "056 #### ####",
                                    "0800 ### ####",
                                    "08## ### ####",
                                    "09## ### ####",
                                    "016977 ####",
                                    "01### #####",
                                    "0500 ######",
                                    "0800 ######"};
            }
        }
    }
}
