namespace Faker.Locales
{
    [Locale(LocaleType.en_CA)]
    internal class En_CA
    {
        public virtual string[] PostCode
        {
            get
            {
                // C# doesn't offer an elegant way to use regex generating the random data.
                // Need to find an nice way to do that without referring to 3rd party library
                // Provide a default implementation for Canadian postal codes
                // Format: A1A 1A1 where A is a letter and 1 is a digit
                return new[] { "A#A #A#" };
            }
        }

        public virtual string[] State
        {
            get
            {
                return new[] {
                                "Alberta",
                                "British Columbia",
                                "Manitoba",
                                "New Brunswick",
                                "Newfoundland and Labrador",
                                "Nova Scotia",
                                "Northwest Territories",
                                "Nunavut",
                                "Ontario",
                                "Prince Edward Island",
                                "Quebec",
                                "Saskatchewan",
                                "Yukon"};
            }
        }

        public virtual string[] StateAbbr
        {
            get
            {
                return new[] {
                                    "AB",
                                    "BC",
                                    "MB",
                                    "NB",
                                    "NL",
                                    "NS",
                                    "NU",
                                    "NT",
                                    "ON",
                                    "PE",
                                    "QC",
                                    "SK",
                                    "YK"};
            }
        }

        public virtual string[] DomainSuffix
        {
            get
            {
                return new[] {
                                "ca",
                                "com",
                                "biz",
                                "info",
                                "name",
                                "net",
                                "org"};
            }
        }

        public virtual string[] PhoneNumberFormat
        {
            get
            {
                return new[] {
                                "###-###-####",
                                "(###)###-####",
                                "###.###.####",
                                "1-###-###-####",
                                "###-###-#### x###",
                                "(###)###-#### x###",
                                "1-###-###-#### x###",
                                "###.###.#### x###",
                                "###-###-#### x####",
                                "(###)###-#### x####",
                                "1-###-###-#### x####",
                                "###.###.#### x####",
                                "###-###-#### x#####",
                                "(###)###-#### x#####",
                                "1-###-###-#### x#####",
                                "###.###.#### x#####"};
            }
        }
    }
}
