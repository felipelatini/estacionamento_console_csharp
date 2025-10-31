using Xunit.Abstractions;

public class ClassOrderer : ITestCollectionOrderer
{
    public IEnumerable<ITestCollection> OrderTestCollections(IEnumerable<ITestCollection> testCollections)
    {
        return testCollections.OrderBy(tc => tc.DisplayName switch
        {
            string s when s.Contains("CompanyTest") => 1,
            string s when s.Contains("UserTest") => 2,
            string s when s.Contains("VehicleTypeTest") => 3,
            string s when s.Contains("PriceTableTest") => 4,
            string s when s.Contains("MonthlyPayerTest") => 5,
            string s when s.Contains("RegistrationTest") => 9,
            _ => 99
        });
    }
}
