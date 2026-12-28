using DVLD_DataAccess;
using System.Data;



namespace DVLD_Business
{
    public class clsCountry
    {
        public int CountryID { get; set; }
        public string CountryName { get; set; }

        //public static DataTable GetAllCountries()
        //{
        //    return clsCountryData.GetAllCountries();

        //}
        
        public static DataTable GetAllCountriesNames()
        {
            return clsCountryData.GetAllCountriesNames();
        }

        public static string Find(int countryID)
        {
            return clsCountryData.Find(countryID);
        }
        
        public static int Find(string countryName)
        {
            return clsCountryData.Find(countryName);
        }
    }
}
