using EstacionamentoConsole_BLL;
using EstacionamentoConsole_Class;
using EstacionamentoConsole_Framework;

namespace EstacionamentoConsole_Tests
{
    public class MonthlyPayerTest
    {
        #region ..:: BLL ::..

            #region ..:: Select ::..

                // Select
                [Fact]
                public void Select_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        #region ..:: File ::..

                            string bar;
                            if (isWindows) bar = "\\"; else bar = "//";

                            string baseDirectory = Directory.GetCurrentDirectory();
                            string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "monthlyPayer.txt");

                            if (File.Exists(path)) File.Delete(path);

                        #endregion                        

                        List<MonthlyPayer> lstMonthlyPayerInsert = [];

                        result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                            LicensePlate = "HNA4930", Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, 
                                Value = 100.75 }, [], company, isWindows);

                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstMonthlyPayerInsert = (List<MonthlyPayer>)result.ResultObject;

                        lstMonthlyPayerInsert ??= [];

                    #endregion

                    // Act
                    List<MonthlyPayer> lstMonthlyPayerMethod = [];
                    result = MonthlyPayerBLL.Select(company,  isWindows);

                    #region ..:: Assert ::..

                        Assert.True(result.Success);

                        if (result.ResultObject != null) lstMonthlyPayerMethod = (List<MonthlyPayer>)result.ResultObject;
                    
                        lstMonthlyPayerMethod ??= [];
                    
                        Assert.Single(lstMonthlyPayerInsert);
                        Assert.Single(lstMonthlyPayerMethod);
                    
                        #pragma warning disable CS8602
                        if (lstMonthlyPayerInsert[0].Vehicle == null) lstMonthlyPayerInsert[0].Vehicle = new();
                        if (lstMonthlyPayerInsert[0].Vehicle.VehicleType == null) lstMonthlyPayerInsert[0].Vehicle.VehicleType = new();

                        if (lstMonthlyPayerMethod[0].Vehicle == null) lstMonthlyPayerMethod[0].Vehicle = new();
                        if (lstMonthlyPayerMethod[0].Vehicle.VehicleType == null) lstMonthlyPayerMethod[0].Vehicle.VehicleType = new();

                        Assert.Equal(lstMonthlyPayerInsert.Count, lstMonthlyPayerMethod.Count);
                        Assert.Equal(lstMonthlyPayerInsert[0].Vehicle.VehicleType.Description, lstMonthlyPayerMethod[0].Vehicle.VehicleType.Description);
                        Assert.Equal(lstMonthlyPayerInsert[0].Vehicle.LicensePlate, lstMonthlyPayerMethod[0].Vehicle.LicensePlate);
                        Assert.Equal(lstMonthlyPayerInsert[0].Vehicle.Description, lstMonthlyPayerMethod[0].Vehicle.Description);
                        #pragma warning restore CS8602

                        Assert.Equal(lstMonthlyPayerInsert[0].Name, lstMonthlyPayerMethod[0].Name);
                        Assert.Equal(lstMonthlyPayerInsert[0].EndDate, lstMonthlyPayerMethod[0].EndDate);
                        Assert.Equal(lstMonthlyPayerInsert[0].Value, lstMonthlyPayerMethod[0].Value);
                        Assert.Null(result.Error);

                    #endregion
                }

            #endregion

            #region ..:: Insert ::..

                public static IEnumerable<object[]> MonthlyPayerInsert =>
                [
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = " CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO " }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = " CARRO " }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CÁRRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "carro" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = " HNA4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930 ", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = " HNA4930 ", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNÁ4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "hna4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = " GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5 " }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = " GOL G5 " }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GÓL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "gol G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = " FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO ", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = " FELIPE LATINI GAUDENCIO ", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDÊNCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = "felipe latini gaudencio", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                ];

                // Company null
                [Fact]
                public void Insert_CompanyNull_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(null, null, null, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Empresa não fornecida.", result.Error);
                }

                // Company empty
                [Fact]
                public void Insert_CompanyEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(null, null, new(), isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
                }

                // Company identifier null
                [Fact]
                public void Insert_CompanyIdentifierNull_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(null, null, new() { Identifier = null }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
                }

                // Company identifier empty
                [Fact]
                public void Insert_CompanyIdentifierEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(null, null, new() { Identifier = "" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
                }

                // Company identifier space
                [Fact]
                public void Insert_CompanyIdentifierSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion
                    
                    // Act
                    result = MonthlyPayerBLL.Insert(null, null, new() { Identifier = " " }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
                }

                // Company identifier digits other than 11
                [Fact]
                public void Insert_CompanyIdentifierDigitsOtherThan11_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion
                    
                    // Act
                    result = MonthlyPayerBLL.Insert(null, null, new() { Identifier = "000000000000" }, isWindows);

                    // Assert ::..
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
                }

                // Company identifier invalid CPF
                [Fact]
                public void Insert_CompanyIdentifierInvalidCPF_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(null, null, new() { Identifier = "06829965641" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: CPF da empresa inválido.", result.Error);
                }

                // Company identifier invalid CNPJ
                [Fact]
                public void Insert_CompanyIdentifierInvalidCNPJ_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(null, null, new() { Identifier = "51000811000124" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: CNPJ da empresa inválido.", result.Error);
                }

                // Monthly payer null
                [Fact]
                public void Insert_Null_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(null, null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Mensalista não fornecido.", result.Error);
                }

                // List null
                [Fact]
                public void Insert_ListNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new(), null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Lista de mensalistas não fornecida.", result.Error);
                }

                // Empty
                [Fact]
                public void Insert_Empty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new(), [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Veículo não fornecido.", result.Error);
                }

                // Vehicle null
                [Fact]
                public void Insert_VehicleNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new() { Vehicle = null }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Veículo não fornecido.", result.Error);
                }

                // Vehicle empty
                [Fact]
                public void Insert_VehicleEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new() { Vehicle = new() }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Placa do veículo não fornecida.", result.Error);
                }

                // License plate null
                [Fact]
                public void Insert_LicensePlateNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { LicensePlate = null } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Placa do veículo não fornecida.", result.Error);
                }

                // License plate empty
                [Fact]
                public void Insert_LicensePlateEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { LicensePlate = "" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Placa do veículo não fornecida.", result.Error);
                }

                // License plate space
                [Fact]
                public void Insert_LicensePlateSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { LicensePlate = " " } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Placa do veículo não fornecida.", result.Error);
                }

                // Vehicle type null
                [Fact]
                public void Insert_VehicleTypeNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { VehicleType = null, LicensePlate = "HNA4930" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Tipo do veículo não fornecido.", result.Error);
                }

                // Vehicle type empty
                [Fact]
                public void Insert_VehicleTypeEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { VehicleType = new(), LicensePlate = "HNA4930" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
                }

                // Vehicle type description null
                [Fact]
                public void Insert_VehicleTypeDescriptionNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { VehicleType = new() { Description = null }, LicensePlate = "HNA4930" } }, 
                        [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
                }

                // Vehicle type description empty
                [Fact]
                public void Insert_VehicleTypeDescriptionEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { VehicleType = new() { Description = "" }, LicensePlate = "HNA4930" } }, 
                        [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
                }

                // Vehicle type description space
                [Fact]
                public void Insert_VehicleTypeDescriptionSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { VehicleType = new() { Description = " " }, LicensePlate = "HNA4930" } }, 
                        [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
                }

                // Vehicle description null
                [Fact]
                public void Insert_VehicleDescriptionNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = null } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Descrição do veículo não fornecida.", result.Error);
                }

                // Vehicle description empty
                [Fact]
                public void Insert_VehicleDescriptionEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Descrição do veículo não fornecida.", result.Error);
                }

                // Vehicle description space
                [Fact]
                public void Insert_VehicleDescriptionSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = " " } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Descrição do veículo não fornecida.", result.Error);
                }

                // Customer name null
                [Fact]
                public void Insert_CustomerNameNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = null }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Nome do cliente não fornecido.", result.Error);
                }

                // Customer name empty
                [Fact]
                public void Insert_CustomerNameEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = "" }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Nome do cliente não fornecido.", result.Error);
                }

                // Customer name space
                [Fact]
                public void Insert_CustomerNameSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = " " }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Nome do cliente não fornecido.", result.Error);
                }

                // End date null
                [Fact]
                public void Insert_EndDateNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930",
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = new DateTime() }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Data limite não fornecida.", result.Error);
                }

                // End date invalid
                [Fact]
                public void Insert_EndDateInvalid_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = Convert.ToDateTime("01/01/2025") }, [], company, 
                            isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Data limite inválida. (Maior ou igual a hoje)", result.Error);
                }

                // Value null
                [Fact]
                public void Insert_ValueNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930",
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")), 
                            Value = 0 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Valor não fornecido.", result.Error);
                }

                // End date invalid
                [Fact]
                public void Insert_ValueInvalid_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")), 
                            Value = -1 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Valor inválido.", result.Error);
                }

                // Exists
                [Fact]
                public void Insert_Exists_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        #region ..:: File ::..

                            string bar;
                            if (isWindows) bar = "\\"; else bar = "//";

                            string baseDirectory = Directory.GetCurrentDirectory();
                            string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "monthlyPayer.txt");

                            if (File.Exists(path)) File.Delete(path);

                        #endregion

                        List<MonthlyPayer> lstMonthlyPayerInsert = [];

                        result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                            LicensePlate = "HNA4930", Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, 
                            Value = 100.75 }, [], company, isWindows);

                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstMonthlyPayerInsert = (List<MonthlyPayer>)result.ResultObject;

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")), 
                            Value = 100.75 }, lstMonthlyPayerInsert, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o mensalista. Motivo: Já existe esse mensalista cadastrado!!!", result.Error);
                }

                // Insert
                [Theory]
                [MemberData(nameof(MonthlyPayerInsert))]
                public void Insert_BLL(MonthlyPayer monthlyPayer)
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        #region ..:: File ::..

                            string bar;
                            if (isWindows) bar = "\\"; else bar = "//";

                            string baseDirectory = Directory.GetCurrentDirectory();
                            string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "monthlyPayer.txt");

                        #endregion
                   
                        List<MonthlyPayer> lstMonthlyPayerSelect = [];

                        if (File.Exists(path))
                        {
                            File.Delete(path);

                            bool bFileOpen = true;
                            while (bFileOpen) {
                                if (!Functions.FileOpen(path)) bFileOpen = false;
                                else Thread.Sleep(160);
                            }
                        }                

                        monthlyPayer ??= new();
                        monthlyPayer.Vehicle ??= new();
                        monthlyPayer.Vehicle.VehicleType ??= new();

                    #endregion

                    // Act
                    List<MonthlyPayer> lstMonthlyPayerMethod = [];
                    result = MonthlyPayerBLL.Insert(monthlyPayer, lstMonthlyPayerSelect, company, isWindows);

                    #region ..:: Assert ::..

                        #region ..:: Method ::..
                    
                            Assert.True(result.Success);

                            if (result.ResultObject != null) lstMonthlyPayerMethod = (List<MonthlyPayer>)result.ResultObject;

                            bool bExist = false;
                            foreach(MonthlyPayer mon in lstMonthlyPayerMethod)
                            { 
                                mon.Vehicle ??= new();
                                mon.Vehicle.VehicleType ??= new();

                                if (((((((monthlyPayer.Vehicle.VehicleType.Description == mon.Vehicle.VehicleType.Description)) &&
                                    (monthlyPayer.Vehicle.LicensePlate == mon.Vehicle.LicensePlate)) && 
                                        (monthlyPayer.Vehicle.Description == mon.Vehicle.Description)) &&
                                            (monthlyPayer.Name == mon.Name)) && (monthlyPayer.EndDate == mon.EndDate)) &&
                                                (monthlyPayer.Value == mon.Value)) bExist = true; 
                            }

                            Assert.True(bExist);
                            Assert.Null(result.Error);

                        #endregion

                        #region ..:: Select ::..

                            result = MonthlyPayerBLL.Select(company, isWindows);

                            Assert.True(result.Success);
                    
                            if (result.ResultObject != null) lstMonthlyPayerSelect = (List<MonthlyPayer>)result.ResultObject;

                            bExist = false;
                            foreach(MonthlyPayer mon in lstMonthlyPayerSelect)
                            { 
                                mon.Vehicle ??= new();
                                mon.Vehicle.VehicleType ??= new();

                                if (((((((monthlyPayer.Vehicle.VehicleType.Description == mon.Vehicle.VehicleType.Description)) &&
                                    (monthlyPayer.Vehicle.LicensePlate == mon.Vehicle.LicensePlate)) &&
                                        (monthlyPayer.Vehicle.Description == mon.Vehicle.Description)) &&
                                            (monthlyPayer.Name == mon.Name)) && (monthlyPayer.EndDate == mon.EndDate)) &&
                                                (monthlyPayer.Value == mon.Value)) bExist = true; 
                            }

                            Assert.True(bExist);
                            Assert.Null(result.Error);

                        #endregion

                    #endregion
                }

            #endregion

            #region ..:: Update ::..

                public static IEnumerable<object[]> MonthlyPayerUpdate =>
                [
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = " CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO " }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = " CARRO " }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CÁRRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "carro" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = " HNA4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930 ", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = " HNA4930 ", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNÁ4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "hna4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = " GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5 " }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = " GOL G5 " }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930",
                        Description = "GÓL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "gol G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = " FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO ", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = " FELIPE LATINI GAUDENCIO ", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDÊNCIO", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = "felipe latini gaudencio", EndDate = DateTime.Now, Value = 100.75 }],
                    [ new MonthlyPayer { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", 
                        Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, Value = 100.75 }],
                ];

                // Company null
                [Fact]
                public void Update_CompanyNull_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, null, null, null, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Empresa não fornecida.", result.Error);
                }

                // Company empty
                [Fact]
                public void Update_CompanyEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, null, null, new(), isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
                }

                // Company identifier null
                [Fact]
                public void Update_CompanyIdentifierNull_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, null, null, new() { Identifier = null }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
                }

                // Company identifier empty
                [Fact]
                public void Update_CompanyIdentifierEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, null, null, new() { Identifier = "" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
                }

                // Company identifier space
                [Fact]
                public void Update_CompanyIdentifierSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion
                    
                    // Act
                    result = MonthlyPayerBLL.Update(null, null, null, new() { Identifier = " " }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
                }

                // Company identifier digits other than 11
                [Fact]
                public void Update_CompanyIdentifierDigitsOtherThan11_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion
                    
                    // Act
                    result = MonthlyPayerBLL.Update(null, null, null, new() { Identifier = "000000000000" }, isWindows);

                    // Assert ::..
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
                }

                // Company identifier invalid CPF
                [Fact]
                public void Update_CompanyIdentifierInvalidCPF_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, null, null, new() { Identifier = "06829965641" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: CPF da empresa inválido.", result.Error);
                }

                // Company identifier invalid CNPJ
                [Fact]
                public void Update_CompanyIdentifierInvalidCNPJ_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, null, null, new() { Identifier = "51000811000124" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: CNPJ da empresa inválido.", result.Error);
                }

                // Monthly payer null
                [Fact]
                public void Update_Null_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, null, null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Mensalista não fornecido.", result.Error);
                }

                // List null
                [Fact]
                public void Update_ListNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new(), null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Lista de mensalistas não fornecida.", result.Error);
                }

                // Empty
                [Fact]
                public void Update_Empty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new(), [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Veículo não fornecido.", result.Error);
                }

                // Vehicle null
                [Fact]
                public void Update_VehicleNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new() { Vehicle = null }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Veículo não fornecido.", result.Error);
                }

                // Vehicle empty
                [Fact]
                public void Update_VehicleEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new() { Vehicle = new() }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Placa do veículo não fornecida.", result.Error);
                }

                // License plate null
                [Fact]
                public void Update_LicensePlateNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new() { Vehicle = new() { LicensePlate = null } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Placa do veículo não fornecida.", result.Error);
                }

                // License plate empty
                [Fact]
                public void Update_LicensePlateEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new() { Vehicle = new() { LicensePlate = "" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Placa do veículo não fornecida.", result.Error);
                }

                // License plate space
                [Fact]
                public void Update_LicensePlateSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new() { Vehicle = new() { LicensePlate = " " } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Placa do veículo não fornecida.", result.Error);
                }

                // Vehicle type null
                [Fact]
                public void Update_VehicleTypeNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new() { Vehicle = new() { VehicleType = null, LicensePlate = "HNA4930" } }, [], company, 
                        isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Tipo do veículo não fornecido.", result.Error);
                }

                // Vehicle type empty
                [Fact]
                public void Update_VehicleTypeEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new() { Vehicle = new() { VehicleType = new(), LicensePlate = "HNA4930" } }, [], company, 
                        isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
                }

                // Vehicle type description null
                [Fact]
                public void Update_VehicleTypeDescriptionNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new() { Vehicle = new() { VehicleType = new() { Description = null }, 
                        LicensePlate = "HNA4930" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
                }

                // Vehicle type description empty
                [Fact]
                public void Update_VehicleTypeDescriptionEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new() { Vehicle = new() { VehicleType = new() { Description = "" }, 
                        LicensePlate = "HNA4930" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
                }

                // Vehicle type description space
                [Fact]
                public void Update_VehicleTypeDescriptionSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new() { Vehicle = new() { VehicleType = new() { Description = " " }, 
                        LicensePlate = "HNA4930" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
                }

                // Vehicle description null
                [Fact]
                public void Update_VehicleDescriptionNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = null } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Descrição do veículo não fornecida.", result.Error);
                }

                // Vehicle description empty
                [Fact]
                public void Update_VehicleDescriptionEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = "" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Descrição do veículo não fornecida.", result.Error);
                }

                // Vehicle description space
                [Fact]
                public void Update_VehicleDescriptionSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = " " } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Descrição do veículo não fornecida.", result.Error);
                }

                // Customer name null
                [Fact]
                public void Update_CustomerNameNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = "GOL G5" }, Name = null }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Nome do cliente não fornecido.", result.Error);
                }

                // Customer name empty
                [Fact]
                public void Update_CustomerNameEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = "GOL G5" }, Name = "" }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Nome do cliente não fornecido.", result.Error);
                }

                // Customer name space
                [Fact]
                public void Update_CustomerNameSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = "GOL G5" }, Name = " " }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Nome do cliente não fornecido.", result.Error);
                }

                // End date null
                [Fact]
                public void Update_EndDateNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = new DateTime() }, [], company, 
                            isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Data limite não fornecida.", result.Error);
                }

                // End date invalid
                [Fact]
                public void Update_EndDateInvalid_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930",  Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", 
                            EndDate = Convert.ToDateTime("01/01/2025") }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Data limite inválida. (Maior ou igual a hoje)", result.Error);
                }

                // Value null
                [Fact]
                public void Update_ValueNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO",
                            EndDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")), Value = 0 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Valor não fornecido.", result.Error);
                }

                // End date invalid
                [Fact]
                public void Update_ValueInvalid_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", 
                            EndDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")), Value = -1 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Valor inválido.", result.Error);
                }

                // Monthly payer old null
                [Fact]
                public void Update_OldNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(null, new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", 
                            EndDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")), Value = 100.75 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Mensalista antigo não fornecido.", result.Error);
                }

                // Update - old empty
                [Fact]
                public void Update_OldEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(new(), new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", 
                            EndDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")), Value = 100.75 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Veículo antigo não fornecido.", result.Error);
                }

                // Update - vehicle old null
                [Fact]
                public void Update_VehicleOldNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(new() { Vehicle = null }, new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", 
                            EndDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")), Value = 100.75 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Veículo antigo não fornecido.", result.Error);
                }

                // Update - vehicle old empty
                [Fact]
                public void Update_VehicleOldEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(new() { Vehicle = new() }, new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = "GOL G5" },  Name = "FELIPE LATINI GAUDENCIO", 
                            EndDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")), Value = 100.75 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Placa do veículo antigo não fornecida.", result.Error);
                }

                // Update - license plate old null
                [Fact]
                public void Update_LicensePlateOldNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(new() { Vehicle = new() { LicensePlate = null } }, new() { Vehicle = new() { VehicleType = new() { 
                        Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", 
                            EndDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")), Value = 100.75 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Placa do veículo antigo não fornecida.", result.Error);
                }

                // Update - license plate old empty
                [Fact]
                public void Update_LicensePlateOldEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(new() { Vehicle = new() { LicensePlate = "" } }, new() { Vehicle = new() { VehicleType = new() { 
                        Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", 
                            EndDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")), Value = 100.75 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Placa do veículo antigo não fornecida.", result.Error);
                }

                // Update - license plate old space
                [Fact]
                public void Update_LicensePlateOldSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(new() { Vehicle = new() { LicensePlate = " " } }, new() { Vehicle = new() { VehicleType = new() { 
                        Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", 
                            EndDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")), Value = 100.75 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Placa do veículo antigo não fornecida.", result.Error);
                }

                // Update - Does not exist
                [Fact]
                public void Update_DoesNotExist_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        #region ..:: File ::..

                            string bar;
                            if (isWindows) bar = "\\"; else bar = "//";

                            string baseDirectory = Directory.GetCurrentDirectory();
                            string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "monthlyPayer.txt");

                        #endregion

                        if (File.Exists(path))
                        {
                            File.Delete(path);

                            bool bFileOpen = true;
                            while (bFileOpen) {
                                if (!Functions.FileOpen(path)) bFileOpen = false;
                                else Thread.Sleep(160);
                            }
                        }

                        List<MonthlyPayer> lstMonthlyPayerInsert = [];

                        result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                            LicensePlate = "HNA4930", Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, 
                                Value = 100.75 }, [], company, isWindows);

                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstMonthlyPayerInsert = (List<MonthlyPayer>)result.ResultObject;

                    #endregion

                    // Act
                    result = MonthlyPayerBLL.Update(new() { Vehicle = new() { LicensePlate = "HNA4929" } }, new() { Vehicle = new() { 
                        VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" }, 
                            Name = "FELIPE LATINI GAUDENCIO", EndDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")), Value = 100.75 }, 
                                lstMonthlyPayerInsert, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o mensalista. Motivo: Mensalista não encontrado!!!", result.Error);
                }

                // Update
                [Theory]
                [MemberData(nameof(MonthlyPayerUpdate))]
                public void Update_BLL(MonthlyPayer monthlyPayer)
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        #region ..:: File ::..

                            string bar;
                            if (isWindows) bar = "\\"; else bar = "//";

                            string baseDirectory = Directory.GetCurrentDirectory();
                            string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "monthlyPayer.txt");

                        #endregion

                        if (File.Exists(path))
                        {
                            File.Delete(path);

                            bool bFileOpen = true;
                            while (bFileOpen) {
                                if (!Functions.FileOpen(path)) bFileOpen = false;
                                else Thread.Sleep(160);
                            }
                        }

                        monthlyPayer ??= new();
                        monthlyPayer.Vehicle ??= new();
                        monthlyPayer.Vehicle.VehicleType ??= new();

                        string sCustomerNameNew = string.Empty;
                        if (monthlyPayer.Name == " FELIPE LATINI GAUDENCIO") sCustomerNameNew = " FELIPE";
                        else if (monthlyPayer.Name == "FELIPE LATINI GAUDENCIO ") sCustomerNameNew = "FELIPE ";
                        else if (monthlyPayer.Name == " FELIPE LATINI GAUDENCIO ") sCustomerNameNew = " FELIPE ";
                        else if (monthlyPayer.Name == "FELIPE LATINI GAUDÊNCIO") sCustomerNameNew = "FÉLIPE";
                        else if (monthlyPayer.Name == "felipe latini gaudencio") sCustomerNameNew = "felipe";
                        else if (monthlyPayer.Name == "FELIPE LATINI GAUDENCIO") sCustomerNameNew = "FELIPE";

                        List<MonthlyPayer> lstMonthlyPayerInsert = [];

                        result = MonthlyPayerBLL.Insert(new() { Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                            LicensePlate = "HNA4930", Description = "GOL G5" }, Name = "FELIPE LATINI GAUDENCIO", EndDate = DateTime.Now, 
                                Value = 100.75 }, [], company, isWindows);

                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstMonthlyPayerInsert = (List<MonthlyPayer>)result.ResultObject;

                        double dValueNew = 200.65;
                        DateTime dEndDateNew = Convert.ToDateTime(DateTime.Now.AddDays(1).ToString("dd/MM/yyyy"));

                    #endregion

                    // Act
                    List<MonthlyPayer> lstMonthlyPayerMethod = [];

                    result = MonthlyPayerBLL.Update(monthlyPayer, new() { Vehicle = monthlyPayer.Vehicle, Name = sCustomerNameNew, EndDate = dEndDateNew, 
                        Value = dValueNew }, lstMonthlyPayerInsert, company, isWindows);

                    #region ..:: Arrange ::..

                        #region ..:: Method ::..
                    
                            Assert.True(result.Success);

                            if (result.ResultObject != null) lstMonthlyPayerMethod = (List<MonthlyPayer>)result.ResultObject;

                            bool bExist = false;
                            foreach(MonthlyPayer mon in lstMonthlyPayerMethod)
                            { 
                                mon.Vehicle ??= new();
                                mon.Vehicle.VehicleType ??= new();

                                if (((((((monthlyPayer.Vehicle.VehicleType.Description == mon.Vehicle.VehicleType.Description)) &&
                                    (monthlyPayer.Vehicle.LicensePlate == mon.Vehicle.LicensePlate)) && 
                                        (monthlyPayer.Vehicle.Description == mon.Vehicle.Description)) && 
                                            (Functions.RemoveSpecialCharacter(sCustomerNameNew.Trim().ToUpper()) == mon.Name)) && 
                                                (dEndDateNew == mon.EndDate)) && (dValueNew == mon.Value)) bExist = true;
                            }

                            Assert.True(bExist);
                            Assert.Null(result.Error);

                        #endregion

                        #region ..:: Select ::..

                            List<MonthlyPayer> lstMonthlyPayerSelect = [];
                            result = MonthlyPayerBLL.Select(company, isWindows);

                            Assert.True(result.Success);
                    
                            if (result.ResultObject != null) lstMonthlyPayerSelect = (List<MonthlyPayer>)result.ResultObject;

                            bExist = false;
                            foreach(MonthlyPayer mon in lstMonthlyPayerSelect)
                            { 
                                mon.Vehicle ??= new();
                                mon.Vehicle.VehicleType ??= new();

                                if ((((((((monthlyPayer.Vehicle.VehicleType.Description == mon.Vehicle.VehicleType.Description)) &&
                                    (monthlyPayer.Vehicle.LicensePlate == mon.Vehicle.LicensePlate)) && 
                                        (monthlyPayer.Vehicle.Description == mon.Vehicle.Description)) && 
                                            (monthlyPayer.Vehicle.Description == mon.Vehicle.Description)) &&
                                                (Functions.RemoveSpecialCharacter(sCustomerNameNew.Trim().ToUpper()) == mon.Name)) && 
                                                    (dEndDateNew == mon.EndDate)) && (dValueNew == mon.Value)) bExist = true;
                            }

                            Assert.True(bExist);
                            Assert.Null(result.Error);

                        #endregion

                    #endregion
                }

            #endregion

        #endregion
    }
}