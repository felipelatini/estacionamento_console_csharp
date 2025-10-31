using EstacionamentoConsole_BLL;
using EstacionamentoConsole_Class;
using EstacionamentoConsole_Class.Enum;
using EstacionamentoConsole_Framework;

namespace EstacionamentoConsole_Tests
{
    public class RegistrationTest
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

                        #region ..:: Reset File ::..

                            string bar;
                            if (isWindows) bar = "\\"; else bar = "//";

                            string baseDirectory = Directory.GetCurrentDirectory();
                            string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "registration.txt");

                            // Arrange
                            if (File.Exists(path))
                            {
                                File.Delete(path);

                                bool bFileOpen = true;
                                while (bFileOpen) {
                                    if (!Functions.FileOpen(path)) bFileOpen = false;
                                    else Thread.Sleep(160);
                                }
                            }

                        #endregion

                        List<Registration> lstRegistrationInsert = [];

                        result = RegistrationBLL.Insert(new() { User = new() { Name = "ADMINISTRADOR" },  Vehicle = new() { VehicleType = new() { 
                            Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" }, EntryDate = DateTime.Now, 
                                DepartureDate = new DateTime(), Value = 0, Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }, [], company,
                                    isWindows);

                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstRegistrationInsert = (List<Registration>)result.ResultObject;

                    #endregion
                    
                    // Act
                    List<Registration> lstRegistrationMethod = [];
                    result = RegistrationBLL.Select(company, isWindows);

                    #region ..:: Assert ::..

                        Assert.True(result.Success);

                        if (result.ResultObject != null) lstRegistrationMethod = (List<Registration>)result.ResultObject;

                        Assert.Equal(lstRegistrationInsert.Count, lstRegistrationMethod.Count);
                    
                        lstRegistrationInsert[0].User ??= new();
                        lstRegistrationInsert[0].Vehicle ??= new();
                    
                        lstRegistrationMethod[0].User ??= new();
                        lstRegistrationMethod[0].Vehicle ??= new();
                    
                        #pragma warning disable CS8602
                        lstRegistrationInsert[0].Vehicle.VehicleType ??= new();
                        lstRegistrationMethod[0].Vehicle.VehicleType ??= new();

                        Assert.Equal(lstRegistrationInsert[0].User.Name, lstRegistrationMethod[0].User.Name);
                        Assert.Equal(lstRegistrationInsert[0].Vehicle.VehicleType.Description, lstRegistrationMethod[0].Vehicle.VehicleType.Description);
                        Assert.Equal(lstRegistrationInsert[0].Vehicle.LicensePlate, lstRegistrationMethod[0].Vehicle.LicensePlate);
                        Assert.Equal(lstRegistrationInsert[0].Vehicle.Description, lstRegistrationMethod[0].Vehicle.Description);
                        #pragma warning restore CS8602

                        Assert.Equal(lstRegistrationInsert[0].EntryDate, lstRegistrationMethod[0].EntryDate);
                        Assert.Equal(lstRegistrationInsert[0].DepartureDate, lstRegistrationMethod[0].DepartureDate);
                        Assert.Equal(lstRegistrationInsert[0].Value, lstRegistrationMethod[0].Value);
                        Assert.Equal(lstRegistrationInsert[0].Situation, lstRegistrationMethod[0].Situation);
                        Assert.Null(result.Error);

                    #endregion
                }

            #endregion

            #region ..:: Insert ::..

                public static IEnumerable<object[]> RegistrationInsert =>
                [
                    [ new Registration { User = new() { Name = " ADMINISTRADOR" },
                        Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" },
                        EntryDate = DateTime.Now, DepartureDate = new DateTime(), Value = 0,
                            Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR " },
                        Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" },
                        EntryDate = DateTime.Now, DepartureDate = new DateTime(), Value = 0,
                            Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = " ADMINISTRADOR " },
                        Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" },
                        EntryDate = DateTime.Now, DepartureDate = new DateTime(), Value = 0,
                            Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ÁDMINISTRADOR" },
                        Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" },
                        EntryDate = DateTime.Now, DepartureDate = new DateTime(), Value = 0,
                            Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "administrador" },
                        Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" },
                        EntryDate = DateTime.Now, DepartureDate = new DateTime(), Value = 0,
                            Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" },
                        Vehicle = new() { VehicleType = new() { Description = " CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" },
                        EntryDate = DateTime.Now, DepartureDate = new DateTime(), Value = 0,
                            Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" },
                        Vehicle = new() { VehicleType = new() { Description = "CARRO " }, LicensePlate = "HNA4930", Description = "GOL G5" },
                        EntryDate = DateTime.Now, DepartureDate = new DateTime(), Value = 0,
                            Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" },
                        Vehicle = new() { VehicleType = new() { Description = " CARRO " }, LicensePlate = "HNA4930", Description = "GOL G5" },
                        EntryDate = DateTime.Now, DepartureDate = new DateTime(), Value = 0,
                            Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" },
                        Vehicle = new() { VehicleType = new() { Description = "CÁRRO" }, LicensePlate = "HNA4930", Description = "GOL G5" },
                        EntryDate = DateTime.Now, DepartureDate = new DateTime(), Value = 0,
                            Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" },
                        Vehicle = new() { VehicleType = new() { Description = "carro" }, LicensePlate = "HNA4930", Description = "GOL G5" },
                        EntryDate = DateTime.Now, DepartureDate = new DateTime(), Value = 0,
                            Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" },
                        Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = " HNA4930", Description = "GOL G5" },
                        EntryDate = DateTime.Now, DepartureDate = new DateTime(), Value = 0,
                            Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" },
                        Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930 ", Description = "GOL G5" },
                        EntryDate = DateTime.Now, DepartureDate = new DateTime(), Value = 0,
                            Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" },
                        Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = " HNA4930 ", Description = "GOL G5" },
                        EntryDate = DateTime.Now, DepartureDate = new DateTime(), Value = 0,
                            Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" },
                        Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNÁ4930", Description = "GOL G5" },
                        EntryDate = DateTime.Now, DepartureDate = new DateTime(), Value = 0,
                            Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" },
                        Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "hna4930", Description = "GOL G5" },
                        EntryDate = DateTime.Now, DepartureDate = new DateTime(), Value = 0,
                            Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" },
                        Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", Description = " GOL G5" },
                        EntryDate = DateTime.Now, DepartureDate = new DateTime(), Value = 0,
                            Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" },
                        Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5 " },
                        EntryDate = DateTime.Now, DepartureDate = new DateTime(), Value = 0,
                            Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" },
                        Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", Description = " GOL G5 " },
                        EntryDate = DateTime.Now, DepartureDate = new DateTime(), Value = 0,
                            Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" },
                        Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GÓL G5" },
                        EntryDate = DateTime.Now, DepartureDate = new DateTime(), Value = 0,
                            Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" },
                        Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", Description = "gol g5" },
                        EntryDate = DateTime.Now, DepartureDate = new DateTime(), Value = 0,
                            Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" },
                        Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" },
                        EntryDate = DateTime.Now, DepartureDate = new DateTime(), Value = 0,
                            Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }]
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
                    result = RegistrationBLL.Insert(null, null, null, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: Empresa não fornecida.", result.Error);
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
                    result = RegistrationBLL.Insert(null, null, new(), isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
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
                    result = RegistrationBLL.Insert(null, null, new() { Identifier = null }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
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
                    result = RegistrationBLL.Insert(null, null, new() { Identifier = "" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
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
                    result = RegistrationBLL.Insert(null, null, new() { Identifier = " " }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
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
                    result = RegistrationBLL.Insert(null, null, new() { Identifier = "000000000000" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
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
                    result = RegistrationBLL.Insert(null, null, new() { Identifier = "06829965641" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: CPF da empresa inválido.", result.Error);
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
                    result = RegistrationBLL.Insert(null, null, new() { Identifier = "51000811000124" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: CNPJ da empresa inválido.", result.Error);
                }

                // Price table null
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
                    result = RegistrationBLL.Insert(null, null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: Registro não fornecido.", result.Error);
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
                    result = RegistrationBLL.Insert(new(), null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: Lista de registros não fornecida.", result.Error);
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
                    result = RegistrationBLL.Insert(new(), [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: Veículo não fornecido.", result.Error);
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
                    result = RegistrationBLL.Insert(new() { Vehicle = null }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: Veículo não fornecido.", result.Error);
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
                    result = RegistrationBLL.Insert(new() { Vehicle = new() { LicensePlate = null } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: Placa do veículo não fornecida.", result.Error);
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
                    result = RegistrationBLL.Insert(new() { Vehicle = new() { LicensePlate = "" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: Placa do veículo não fornecida.", result.Error);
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
                    result = RegistrationBLL.Insert(new() { Vehicle = new() { LicensePlate = " " } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: Placa do veículo não fornecida.", result.Error);
                }

                // User null
                [Fact]
                public void Insert_UserNull_BLL()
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
                    result = RegistrationBLL.Insert(new() { User = null, Vehicle = new() { LicensePlate = "HNA4930" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: Usuário não fornecido.", result.Error);
                }

                // User name null
                [Fact]
                public void Insert_UserNameNull_BLL()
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
                    result = RegistrationBLL.Insert(new() { User = new() { Name = null }, Vehicle = new() { LicensePlate = "HNA4930" } }, [], company, 
                        isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: Nome do usuário não fornecido.", result.Error);
                }

                // User name empty
                [Fact]
                public void Insert_UserNameEmpty_BLL()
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
                    result = RegistrationBLL.Insert(new() { User = new() { Name = "" }, Vehicle = new() { LicensePlate = "HNA4930" } }, [], company, 
                        isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: Nome do usuário não fornecido.", result.Error);
                }

                // User name space
                [Fact]
                public void Insert_UserNameSpace_BLL()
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
                    result = RegistrationBLL.Insert(new() { User = new() { Name = " " }, Vehicle = new() { LicensePlate = "HNA4930" } }, [], company, 
                        isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: Nome do usuário não fornecido.", result.Error);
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
                    result = RegistrationBLL.Insert(new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = null, 
                        LicensePlate = "HNA4930" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: Tipo do veículo não fornecido.", result.Error);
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
                    result = RegistrationBLL.Insert(new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { 
                        Description = null }, LicensePlate = "HNA4930" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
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
                    result = RegistrationBLL.Insert(new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { 
                        Description = "" }, LicensePlate = "HNA4930" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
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
                    result = RegistrationBLL.Insert(new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { 
                        Description = " " }, LicensePlate = "HNA4930" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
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
                    result = RegistrationBLL.Insert(new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { 
                        Description = "CARRO" }, LicensePlate = "HNA4930", Description = null } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: Descrição do veículo não fornecida.", result.Error);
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
                    result = RegistrationBLL.Insert(new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { 
                        Description = "CARRO" }, LicensePlate = "HNA4930", Description = "" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: Descrição do veículo não fornecida.", result.Error);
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
                    result = RegistrationBLL.Insert(new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { 
                        Description = "CARRO" }, LicensePlate = "HNA4930", Description = " " } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: Descrição do veículo não fornecida.", result.Error);
                }

                // EntryDate empty
                [Fact]
                public void Insert_EntryDateEmpty_BLL()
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
                    result = RegistrationBLL.Insert(new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { 
                        Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: Data da entrada não fornecida.", result.Error);
                }

                // EntryDate invalid
                [Fact]
                public void Insert_EntryDateInvalid_BLL()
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
                    result = RegistrationBLL.Insert(new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { 
                        Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" }, EntryDate = DateTime.Now.AddDays(1), 
                            Situation = ESituation.Open }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: Data de entrada não pode ser diferente que a atual.", result.Error);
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
                            string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "registration.txt");

                            if (File.Exists(path)) File.Delete(path);

                        #endregion

                        List<Registration> lstRegistrationInsert = [];

                        result = RegistrationBLL.Insert(new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { 
                            Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" }, EntryDate = DateTime.Now }, [], company,
                                isWindows);

                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstRegistrationInsert = (List<Registration>)result.ResultObject;

                    #endregion

                    // Act
                    result = RegistrationBLL.Insert(new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { 
                        Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" }, EntryDate = DateTime.Now }, lstRegistrationInsert, 
                            company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o registro. Motivo: Já existe um veículo estacionado com essa placa!!!", result.Error);
                }

                // Insert
                [Theory]
                [MemberData(nameof(RegistrationInsert))]
                public void Insert_BLL(Registration registration)
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        #region ..:: Reset File ::..

                            string bar;
                            if (isWindows) bar = "\\"; else bar = "//";

                            string baseDirectory = Directory.GetCurrentDirectory();
                            string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "registration.txt");

                            // Arrange
                            if (File.Exists(path))
                            {
                                File.Delete(path);

                                bool bFileOpen = true;
                                while (bFileOpen) {
                                    if (!Functions.FileOpen(path)) bFileOpen = false;
                                    else Thread.Sleep(160);
                                }
                            }                

                        #endregion

                    #endregion

                    // Act
                    List<Registration> lstRegistrationMethod = [];
                    result = RegistrationBLL.Insert(registration, [], company, isWindows);

                    registration.User ??= new();
                    registration.Vehicle ??= new();
                    registration.Vehicle.VehicleType ??= new();

                    #region ..:: Arrange ::..

                        #region ..:: Method ::..
                    
                            Assert.True(result.Success);

                            if (result.ResultObject != null) lstRegistrationMethod = (List<Registration>)result.ResultObject;

                            bool bExist = false;
                            foreach(Registration reg in lstRegistrationMethod)
                            {
                                reg.User ??= new();
                                reg.Vehicle ??= new();
                                reg.Vehicle.VehicleType ??= new();

                                if (((((((((registration.User.Name == reg.User.Name)) && 
                                        (registration.Vehicle.VehicleType.Description == reg.Vehicle.VehicleType.Description)) &&
                                        (registration.Vehicle.LicensePlate == reg.Vehicle.LicensePlate)) &&
                                            (registration.Vehicle.Description == reg.Vehicle.Description)) &&
                                                (registration.EntryDate == reg.EntryDate)) && (registration.DepartureDate == reg.DepartureDate)) &&
                                                        (registration.Value == reg.Value)) && (registration.Situation == reg.Situation)) bExist = true; 
                            }

                            Assert.True(bExist);
                            Assert.Null(result.Error);

                        #endregion

                        #region ..:: Select ::..

                            List<Registration> lstRegistrationSelect = [];
                            result = RegistrationBLL.Select(company, isWindows);

                            Assert.True(result.Success);

                            if (result.ResultObject != null) lstRegistrationSelect = (List<Registration>)result.ResultObject;

                            bExist = false;
                            foreach(Registration reg in lstRegistrationSelect)
                            { 
                                reg.User ??= new();
                                reg.Vehicle ??= new();
                                reg.Vehicle.VehicleType ??= new();

                                if (((((((((registration.User.Name == reg.User.Name)) && 
                                        (registration.Vehicle.VehicleType.Description == reg.Vehicle.VehicleType.Description)) &&
                                        (registration.Vehicle.LicensePlate == reg.Vehicle.LicensePlate)) && 
                                            (registration.Vehicle.Description == reg.Vehicle.Description)) &&
                                                (registration.EntryDate == reg.EntryDate)) && (registration.DepartureDate == reg.DepartureDate)) &&
                                                        (registration.Value == reg.Value)) && (registration.Situation == reg.Situation)) bExist = true; 
                            }

                            Assert.True(bExist);
                            Assert.Null(result.Error);

                        #endregion

                    #endregion
                }

            #endregion

            #region ..:: Update ::..

                public static IEnumerable<object[]> RegistrationUpdate =>
                [
                    [ new Registration { User = new() { Name = " ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = "GOL G5" }, EntryDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), 
                            DepartureDate = new DateTime(), Value = 0, Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR " }, Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = "GOL G5" }, EntryDate =Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), 
                            DepartureDate = new DateTime(), Value = 0, Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = " ADMINISTRADOR " }, Vehicle = new() { VehicleType = new() { Description = "CARRO" },
                        LicensePlate = "HNA4930", Description = "GOL G5" }, EntryDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), 
                            DepartureDate = new DateTime(), Value = 0, Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ÁDMINISTRADOR" }, Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = "GOL G5" }, EntryDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), 
                        DepartureDate = new DateTime(), Value = 0, Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration {  User = new() { Name = "administrador" }, Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = "GOL G5" }, EntryDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), 
                            DepartureDate = new DateTime(), Value = 0, Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { Description = " CARRO" },
                        LicensePlate = "HNA4930", Description = "GOL G5" }, EntryDate = DateTime.Now, DepartureDate = new DateTime(), Value = 0,
                            Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { Description = "CARRO " }, 
                        LicensePlate = "HNA4930", Description = "GOL G5" }, EntryDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), 
                            DepartureDate = new DateTime(), Value = 0, Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { Description = " CARRO " }, 
                        LicensePlate = "HNA4930", Description = "GOL G5" }, EntryDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), 
                            DepartureDate = new DateTime(), Value = 0, Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { Description = "CÁRRO" }, 
                        LicensePlate = "HNA4930", Description = "GOL G5" }, EntryDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), 
                            DepartureDate = new DateTime(), Value = 0, Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { Description = "carro" }, 
                        LicensePlate = "HNA4930", Description = "GOL G5" }, EntryDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), 
                            DepartureDate = new DateTime(), Value = 0, Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = " HNA4930", Description = "GOL G5" }, EntryDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), 
                            DepartureDate = new DateTime(), Value = 0, Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930 ", Description = "GOL G5" }, EntryDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), 
                            DepartureDate = new DateTime(), Value = 0, Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = " HNA4930 ", Description = "GOL G5" }, EntryDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), 
                            DepartureDate = new DateTime(), Value = 0, Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNÁ4930", Description = "GOL G5" }, EntryDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), 
                            DepartureDate = new DateTime(), Value = 0, Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { Description = "CARRO" },
                        LicensePlate = "hna4930", Description = "GOL G5" }, EntryDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), 
                            DepartureDate = new DateTime(), Value = 0, Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = " GOL G5" }, 
                            EntryDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), DepartureDate = new DateTime(), Value = 0,
                                Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = "GOL G5 " }, 
                            EntryDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), DepartureDate = new DateTime(), Value = 0,
                                Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = " GOL G5 " }, 
                            EntryDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), DepartureDate = new DateTime(), Value = 0,
                                Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = "GÓL G5" }, EntryDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), 
                            DepartureDate = new DateTime(), Value = 0, Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = "gol g5" }, EntryDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), 
                            DepartureDate = new DateTime(), Value = 0, Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }],

                    [ new Registration { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { Description = "CARRO" }, 
                        LicensePlate = "HNA4930", Description = "GOL G5" }, EntryDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), 
                            DepartureDate = new DateTime(), Value = 0, Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }]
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
                    result = RegistrationBLL.Update(null, null, null, null, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Empresa não fornecida.", result.Error);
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
                    result = RegistrationBLL.Update(null, null, null, new(), isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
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
                    result = RegistrationBLL.Update(null, null, null, new() { Identifier = null }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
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
                    result = RegistrationBLL.Update(null, null, null, new() { Identifier = "" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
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
                    result = RegistrationBLL.Update(null, null, null, new() { Identifier = " " }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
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
                    result = RegistrationBLL.Update(null, null, null, new() { Identifier = "000000000000" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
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
                    result = RegistrationBLL.Update(null, null, null, new() { Identifier = "06829965641" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: CPF da empresa inválido.", result.Error);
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
                    result = RegistrationBLL.Update(null, null, null, new() { Identifier = "51000811000124" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: CNPJ da empresa inválido.", result.Error);
                }

                // Price table null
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
                    result = RegistrationBLL.Update(null, null, null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Registro não fornecido.", result.Error);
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
                    result = RegistrationBLL.Update(null, new(), null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Lista de registros não fornecida.", result.Error);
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
                    result = RegistrationBLL.Update(null, new(), [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Veículo não fornecido.", result.Error);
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
                    result = RegistrationBLL.Update(new(), new() { Vehicle = null }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Veículo não fornecido.", result.Error);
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
                    result = RegistrationBLL.Update(new(), new() { Vehicle = new() { LicensePlate = null } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Placa do veículo não fornecida.", result.Error);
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
                    result = RegistrationBLL.Update(new(), new() { Vehicle = new() { LicensePlate = "" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Placa do veículo não fornecida.", result.Error);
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
                    result = RegistrationBLL.Update(new(), new() { Vehicle = new() { LicensePlate = " " } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Placa do veículo não fornecida.", result.Error);
                }

                // User null
                [Fact]
                public void Update_UserNull_BLL()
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
                    result = RegistrationBLL.Update(new(), new() { User = null, Vehicle = new() { LicensePlate = "HNA4930" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Usuário não fornecido.", result.Error);
                }

                // User name null
                [Fact]
                public void Update_UserNameNull_BLL()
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
                    result = RegistrationBLL.Update(new(), new() { User = new() { Name = null }, Vehicle = new() { LicensePlate = "HNA4930" } }, [],
                        company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Nome do usuário não fornecido.", result.Error);
                }

                // User name empty
                [Fact]
                public void Update_UserNameEmpty_BLL()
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
                    result = RegistrationBLL.Update(new(), new() { User = new() { Name = "" }, Vehicle = new() { LicensePlate = "HNA4930" } }, [],
                        company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Nome do usuário não fornecido.", result.Error);
                }

                // User name space
                [Fact]
                public void Update_UserNameSpace_BLL()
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
                    result = RegistrationBLL.Update(new(), new() { User = new() { Name = " " }, Vehicle = new() { LicensePlate = "HNA4930" } }, [], 
                        company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Nome do usuário não fornecido.", result.Error);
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
                    result = RegistrationBLL.Update(new(), new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = null, 
                        LicensePlate = "HNA4930" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Tipo do veículo não fornecido.", result.Error);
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
                    result = RegistrationBLL.Update(new(), new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { 
                        Description = null }, LicensePlate = "HNA4930" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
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
                    result = RegistrationBLL.Update(new(), new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { 
                        Description = "" }, LicensePlate = "HNA4930" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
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
                    result = RegistrationBLL.Update(new(), new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() {
                        Description = " " }, LicensePlate = "HNA4930" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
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
                    result = RegistrationBLL.Update(new(), new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { 
                        Description = "CARRO" }, LicensePlate = "HNA4930", Description = null } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Descrição do veículo não fornecida.", result.Error);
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
                    result = RegistrationBLL.Update(new(), new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { 
                        Description = "CARRO" }, LicensePlate = "HNA4930", Description = "" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Descrição do veículo não fornecida.", result.Error);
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
                    result = RegistrationBLL.Update(new(), new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() {
                        Description = "CARRO" }, LicensePlate = "HNA4930", Description = " " } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Descrição do veículo não fornecida.", result.Error);
                }

                // EntryDate empty
                [Fact]
                public void Update_EntryDateEmpty_BLL()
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
                    result = RegistrationBLL.Update(new(), new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { 
                        Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Data da entrada não fornecida.", result.Error);
                }

                // EntryDate invalid
                [Fact]
                public void Update_EntryDateInvalid_BLL()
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
                    result = RegistrationBLL.Update(new(), new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { 
                        Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" },  EntryDate = DateTime.Now.AddDays(1), 
                            Situation = ESituation.Open }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Data de entrada não pode ser diferente que a atual.", result.Error);
                }


















                // Registration old null
                [Fact]
                public void Update_RegistrationOldNull_BLL()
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
                    result = RegistrationBLL.Update(null, new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { 
                        Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" },  EntryDate = DateTime.Now }, [], company, 
                            isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Registro antigo não fornecido.", result.Error);
                }

                // Registration old empty
                [Fact]
                public void Update_RegistrationEmpty_BLL()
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
                    result = RegistrationBLL.Update(new(), new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { VehicleType = new() { 
                        Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" },  EntryDate = DateTime.Now }, [], 
                            company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Veículo antigo não fornecido.", result.Error);
                }


         
        
        
                

                // Vehicle old null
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
                    result = RegistrationBLL.Update(new() { Vehicle = null }, new() { User = new() { Name = "ADMINISTRADOR" }, Vehicle = new() { 
                        VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" }, EntryDate = DateTime.Now },
                        [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Veículo antigo não fornecido.", result.Error);
                }

                // License plate old null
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
                    result = RegistrationBLL.Update(new() { Vehicle = new() { LicensePlate = null } }, new() { User = new() { Name = "ADMINISTRADOR" }, 
                        Vehicle = new() { VehicleType = new() { Description = "CARRO" },  LicensePlate = "HNA4930", Description = "GOL G5" }, 
                            EntryDate = DateTime.Now }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Placa do veículo antigo não fornecida.", result.Error);
                }

                // License plate empty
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
                    result = RegistrationBLL.Update(new() { Vehicle = new() { LicensePlate = "" } }, new() { User = new() { Name = "ADMINISTRADOR" }, 
                        Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" }, 
                            EntryDate = DateTime.Now }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Placa do veículo antigo não fornecida.", result.Error);
                }

                // License plate space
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
                    result = RegistrationBLL.Update(new() { Vehicle = new() { LicensePlate = " " } }, new() { User = new() { Name = "ADMINISTRADOR" }, 
                        Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" }, 
                            EntryDate = DateTime.Now }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Placa do veículo antigo não fornecida.", result.Error);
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

                        #region ..:: Reset File ::..

                            string bar;
                            if (isWindows) bar = "\\"; else bar = "//";

                            string baseDirectory = Directory.GetCurrentDirectory();
                            string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "registration.txt");

                            // Arrange
                            if (File.Exists(path))
                            {
                                File.Delete(path);

                                bool bFileOpen = true;
                                while (bFileOpen) {
                                    if (!Functions.FileOpen(path)) bFileOpen = false;
                                    else Thread.Sleep(160);
                                }
                            }

                        #endregion

                        List<Registration> lstRegistrationInsert = [];

                        result = RegistrationBLL.Insert(new() { User = new() { Name = "ADMINISTRADOR" },  Vehicle = new() { VehicleType = new() { 
                            Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" },  EntryDate = DateTime.Now, 
                                DepartureDate = new DateTime(), Value = 0, Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }, [], company,
                                    isWindows);

                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstRegistrationInsert = (List<Registration>)result.ResultObject;

                    #endregion

                    // Act
                    result = RegistrationBLL.Update(new() { Vehicle = new() { LicensePlate = "HNA4931" } }, new() { User = new() { 
                        Name = "ADMINISTRADOR" },  Vehicle = new() { VehicleType = new() { Description = "CARRO" }, LicensePlate = "HNA4931",
                            Description = "GOL G5" }, EntryDate = DateTime.Now, DepartureDate = DateTime.Now, Value = 100, 
                                Situation = EstacionamentoConsole_Class.Enum.ESituation.Closed }, lstRegistrationInsert, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o registro. Motivo: Registro não encontrado!!!", result.Error);
                }

                // Update
                [Theory]
                [MemberData(nameof(RegistrationUpdate))]
                public void Update_BLL(Registration registration)
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion   

                        #region ..:: Reset File ::..

                        string bar;
                        if (isWindows) bar = "\\"; else bar = "//";

                        string baseDirectory = Directory.GetCurrentDirectory();
                        string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "registration.txt");

                        // Arrange
                        if (File.Exists(path))
                        {
                            File.Delete(path);

                            bool bFileOpen = true;
                            while (bFileOpen) {
                                if (!Functions.FileOpen(path)) bFileOpen = false;
                                else Thread.Sleep(160);
                            }
                        }

                    #endregion

                        List<Registration> lstRegistrationInsert = [];

                        result = RegistrationBLL.Insert(new() { User = new() { Name = "ADMINISTRADOR" },  Vehicle = new() { VehicleType = new() { 
                            Description = "CARRO" }, LicensePlate = "HNA4930", Description = "GOL G5" }, EntryDate = registration.EntryDate, 
                                DepartureDate = new DateTime(), Value = 0, Situation = EstacionamentoConsole_Class.Enum.ESituation.Open }, [], company,
                                    isWindows);

                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstRegistrationInsert = (List<Registration>)result.ResultObject;

                        registration.User ??= new();
                        registration.Vehicle ??= new();
                        registration.Vehicle.VehicleType ??= new();

                        double dValorNew = 100.99;
                        DateTime dDepartureDateNew = DateTime.Now;
                        ESituation eSituationNew = ESituation.Closed;

                    #endregion

                    // Act
                    List<Registration> lstRegistrationMethod = [];

                    result = RegistrationBLL.Update(registration, new() { User = registration.User, Vehicle = registration.Vehicle, 
                        EntryDate = registration.EntryDate, DepartureDate = dDepartureDateNew, Value = dValorNew, Situation = eSituationNew }, 
                            lstRegistrationInsert, company, isWindows);

                    #region ..:: Assert ::..

                        #region ..:: Method ::..
                    
                            Assert.True(result.Success);

                            if (result.ResultObject != null) lstRegistrationMethod = (List<Registration>)result.ResultObject;

                            bool bExist = false;
                            foreach(Registration reg in lstRegistrationMethod)
                            { 
                                reg.User ??= new();
                                reg.Vehicle ??= new();
                                reg.Vehicle.VehicleType ??= new();

                                if (((((((((registration.User.Name == reg.User.Name)) && 
                                        (registration.Vehicle.VehicleType.Description == reg.Vehicle.VehicleType.Description)) &&
                                        (registration.Vehicle.LicensePlate == reg.Vehicle.LicensePlate)) &&
                                            (registration.Vehicle.Description == reg.Vehicle.Description)) &&
                                                (registration.EntryDate.ToString("dd/MM/yyyy HH:mm:ss") == reg.EntryDate.ToString("dd/MM/yyyy HH:mm:ss"))) &&
                                                    (dDepartureDateNew.ToString("dd/MM/yyyy HH:mm:ss") == reg.DepartureDate.ToString("dd/MM/yyyy HH:mm:ss"))) &&
                                                        (dValorNew == reg.Value)) && (eSituationNew == reg.Situation)) bExist = true;
                            }

                            Assert.True(bExist);
                            Assert.Null(result.Error);

                        #endregion

                        #region ..:: Select ::..

                            List<Registration> lstRegistrationSelect = [];
                            result = RegistrationBLL.Select(company, isWindows);

                            Assert.True(result.Success);
                    
                            if (result.ResultObject != null) lstRegistrationSelect = (List<Registration>)result.ResultObject;

                            bExist = false;
                            foreach(Registration reg in lstRegistrationSelect)
                            {
                                reg.User ??= new();
                                reg.Vehicle ??= new();
                                reg.Vehicle.VehicleType ??= new();

                                if (((((((((registration.User.Name == reg.User.Name)) && 
                                        (registration.Vehicle.VehicleType.Description == reg.Vehicle.VehicleType.Description)) &&
                                        (registration.Vehicle.LicensePlate == reg.Vehicle.LicensePlate)) &&
                                            (registration.Vehicle.Description == reg.Vehicle.Description)) &&
                                                (registration.EntryDate.ToString("dd/MM/yyyy HH:mm:ss") == reg.EntryDate.ToString("dd/MM/yyyy HH:mm:ss"))) &&
                                                    (dDepartureDateNew.ToString("dd/MM/yyyy HH:mm:ss") == reg.DepartureDate.ToString("dd/MM/yyyy HH:mm:ss"))) &&
                                                        (dValorNew == reg.Value)) && (eSituationNew == reg.Situation)) bExist = true;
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