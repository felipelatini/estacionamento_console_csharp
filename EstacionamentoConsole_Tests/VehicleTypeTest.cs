using EstacionamentoConsole_BLL;
using EstacionamentoConsole_Class;
using EstacionamentoConsole_Framework;

namespace EstacionamentoConsole_Tests
{
    public class VehicleTypeTest
    {
        #region ..:: BLL ::..

            #region ..:: Standard ::..

                // Standard
                [Fact]
                public void Standard_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        List<VehicleType> lstVehicleTypeStandard = [];
                        List<VehicleType> lstVehicleTypeSelect = [];

                    #endregion

                    // Act
                    result = VehicleTypeBLL.Standard(company, isWindows);

                    // Assert
                    Assert.True(result.Success);
                    if (result.ResultObject != null) lstVehicleTypeStandard = (List<VehicleType>)result.ResultObject;
                    
                    result = VehicleTypeBLL.Select(company, isWindows);
                    Assert.True(result.Success);

                    if (result.ResultObject != null) lstVehicleTypeSelect = (List<VehicleType>)result.ResultObject;

                    Assert.Equal(lstVehicleTypeStandard.Count, lstVehicleTypeSelect.Count);
                    Assert.Null(result.Error);
                }

            #endregion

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

                        List<VehicleType> lstVehicleTypeStandard = [];

                        result = VehicleTypeBLL.Standard(company, isWindows);
                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstVehicleTypeStandard = (List<VehicleType>)result.ResultObject;

                    #endregion

                    // Act
                    List<VehicleType> lstVehicleTypeMethod = [];
                    result = VehicleTypeBLL.Select(company, isWindows);

                    // Assert
                    Assert.True(result.Success);

                    if (result.ResultObject != null) lstVehicleTypeMethod = (List<VehicleType>)result.ResultObject;

                    Assert.Equal(lstVehicleTypeStandard.Count, lstVehicleTypeMethod.Count);
                    Assert.Null(result.Error);
                }

            #endregion

            #region ..:: Delete ::..

                public static IEnumerable<object[]> VehicleTypeDelete =>
                [
                    [ new VehicleType { Description = " TESTE EXCLUSAO", NumberParkingSpaces = 1 }],
                    [ new VehicleType { Description = "TESTE EXCLUSAO ", NumberParkingSpaces = 1 }],
                    [ new VehicleType { Description = " TESTE EXCLUSAO ", NumberParkingSpaces = 1 }],
                    [ new VehicleType { Description = "TESTE EXCLUSÃO", NumberParkingSpaces = 1 }],
                    [ new VehicleType { Description = "teste exclusao", NumberParkingSpaces = 1 }],
                    [ new VehicleType { Description = "TESTE EXCLUSAO", NumberParkingSpaces = 1 }],
                ];

                // Company null
                [Fact]
                public void Delete_CompanyNull_BLL()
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
                    result = VehicleTypeBLL.Delete(null, null, null, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o tipo do veículo. Motivo: Empresa não fornecida.", result.Error);
                }

                // Company empty
                [Fact]
                public void Delete_CompanyEmpty_BLL()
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
                    result = VehicleTypeBLL.Delete(null, null, new(), isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o tipo do veículo. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
                }

                // Company identifier null
                [Fact]
                public void Delete_CompanyIdentifierNull_BLL()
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
                    result = VehicleTypeBLL.Delete(null, null, new() { Identifier = null }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o tipo do veículo. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
                }

                // Company identifier empty
                [Fact]
                public void Delete_CompanyIdentifierEmpty_BLL()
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
                    result = VehicleTypeBLL.Delete(null, null, new() { Identifier = "" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o tipo do veículo. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
                }

                // Company identifier space
                [Fact]
                public void Delete_CompanyIdentifierSpace_BLL()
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
                    result = VehicleTypeBLL.Delete(null, null, new() { Identifier = " " }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o tipo do veículo. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
                }

                // Company identifier digits other than 11
                [Fact]
                public void Delete_CompanyIdentifierDigitsOtherThan11_BLL()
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
                    result = VehicleTypeBLL.Delete(null, null, new() { Identifier = "000000000000" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o tipo do veículo. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
                }

                // Company identifier invalid CPF
                [Fact]
                public void Delete_CompanyIdentifierInvalidCPF_BLL()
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
                    result = VehicleTypeBLL.Delete(null, null, new() { Identifier = "06829965641" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o tipo do veículo. Motivo: CPF da empresa inválido.", result.Error);
                }

                // Company identifier invalid CNPJ
                [Fact]
                public void Delete_CompanyIdentifierInvalidCNPJ_BLL()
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
                    result = VehicleTypeBLL.Delete(null, null, new() { Identifier = "51000811000124" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o tipo do veículo. Motivo: CNPJ da empresa inválido.", result.Error);
                }

                // User null
                [Fact]
                public void Delete_Null_BLL()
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
                    result = VehicleTypeBLL.Delete(null, null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o tipo do veículo. Motivo: Tipo do veículo não fornecido.", result.Error);
                }

                // List null
                [Fact]
                public void Delete_ListNull_BLL()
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
                    result = VehicleTypeBLL.Delete(new(), null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o tipo do veículo. Motivo: Lista de tipos de veículos não fornecida.", result.Error);
                }

                // Empty
                [Fact]
                public void Delete_Empty_BLL()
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
                    result = VehicleTypeBLL.Delete(new(), [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o tipo do veículo. Motivo: Descrição não fornecida.", result.Error);
                }

                // Description null
                [Fact]
                public void Delete_DescriptionNull_BLL()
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
                    result = VehicleTypeBLL.Delete(new() { Description = null }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o tipo do veículo. Motivo: Descrição não fornecida.", result.Error);
                }

                // Description empty
                [Fact]
                public void Delete_DescriptionEmpty_BLL()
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
                    result = VehicleTypeBLL.Delete(new() { Description = "" }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o tipo do veículo. Motivo: Descrição não fornecida.", result.Error);
                }

                // Description space
                [Fact]
                public void Delete_DescriptionSpace_BLL()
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
                    result = VehicleTypeBLL.Delete(new() { Description = " " }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o tipo do veículo. Motivo: Descrição não fornecida.", result.Error);
                }

                // Does not exist
                [Fact]
                public void Delete_DoesNotExist_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        List<VehicleType> lstVehicleTypeStandard = [];

                        result = VehicleTypeBLL.Standard(company, isWindows);
                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstVehicleTypeStandard = (List<VehicleType>)result.ResultObject;

                    #endregion

                    // Act
                    result = VehicleTypeBLL.Delete(new() { Description = "TESTE EXCLUSAO", NumberParkingSpaces = 1 }, lstVehicleTypeStandard, company,
                        true);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o tipo do veículo. Motivo: Tipo do veículo não encontrado!!!", result.Error);
                }

                // Delete
                [Theory]
                [MemberData(nameof(VehicleTypeDelete))]
                public void Delete_BLL(VehicleType vehicleType)
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        List<VehicleType> lstVehicleTypeStandard = [];

                        result = VehicleTypeBLL.Standard(company, isWindows);
                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstVehicleTypeStandard = (List<VehicleType>)result.ResultObject;

                        result = VehicleTypeBLL.Insert(new() { Description = "TESTE EXCLUSAO", NumberParkingSpaces = 1 }, lstVehicleTypeStandard, 
                            company, isWindows);

                        if (!result.Success) throw new Exception(result.Error);

                    #endregion

                    // Act
                    List<VehicleType> lstVehicleTypeMethod = [];
                    result = VehicleTypeBLL.Delete(vehicleType, lstVehicleTypeStandard, company, isWindows);

                    #region ..:: Assert ::..

                        #region ..:: Method ::..

                            Assert.True(result.Success);

                            if (result.ResultObject != null) lstVehicleTypeMethod = (List<VehicleType>)result.ResultObject;

                            Assert.Equal(lstVehicleTypeStandard.Count, lstVehicleTypeMethod.Count);
                            Assert.Equal(lstVehicleTypeStandard[0].Description, lstVehicleTypeMethod[0].Description);
                            Assert.Equal(lstVehicleTypeStandard[0].NumberParkingSpaces, lstVehicleTypeMethod[0].NumberParkingSpaces);
                            Assert.Null(result.Error);

                        #endregion

                        #region ..:: Select ::..

                            List<VehicleType> lstVehicleTypeSelect = [];
                            result = VehicleTypeBLL.Select(company, isWindows);

                            Assert.True(result.Success);
                    
                            if (result.ResultObject != null) lstVehicleTypeSelect = (List<VehicleType>)result.ResultObject;

                            Assert.Equal(lstVehicleTypeStandard.Count, lstVehicleTypeSelect.Count);
                            Assert.Equal(lstVehicleTypeStandard[0].Description, lstVehicleTypeSelect[0].Description);
                            Assert.Equal(lstVehicleTypeStandard[0].NumberParkingSpaces, lstVehicleTypeSelect[0].NumberParkingSpaces);
                            Assert.Null(result.Error);

                        #endregion

                    #endregion
                }

            #endregion

            #region ..:: Insert ::..

                public static IEnumerable<object[]> VehicleTypeInsert =>
                [
                    [ new VehicleType { Description = " TESTE INSERCAO", NumberParkingSpaces = 1 }],
                    [ new VehicleType { Description = "TESTE INSERCAO ", NumberParkingSpaces = 1 }],
                    [ new VehicleType { Description = " TESTE INSERCAO ", NumberParkingSpaces = 1 }],
                    [ new VehicleType { Description = "TESTE INSERÇÃO", NumberParkingSpaces = 1 }],
                    [ new VehicleType { Description = "teste insercao", NumberParkingSpaces = 1 }],
                    [ new VehicleType { Description = "TESTE INSERCAO", NumberParkingSpaces = 1 }]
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
                    result = VehicleTypeBLL.Insert(null, null, null, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o tipo do veículo. Motivo: Empresa não fornecida.", result.Error);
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
                    result = VehicleTypeBLL.Insert(null, null, new(), isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o tipo do veículo. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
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
                    result = VehicleTypeBLL.Insert(null, null, new() { Identifier = null }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o tipo do veículo. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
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
                    result = VehicleTypeBLL.Insert(null, null, new() { Identifier = "" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o tipo do veículo. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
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
                    result = VehicleTypeBLL.Insert(null, null, new() { Identifier = " " }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o tipo do veículo. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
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
                    result = VehicleTypeBLL.Insert(null, null, new() { Identifier = "000000000000" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o tipo do veículo. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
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
                    result = VehicleTypeBLL.Insert(null, null, new() { Identifier = "06829965641" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o tipo do veículo. Motivo: CPF da empresa inválido.", result.Error);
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
                    result = VehicleTypeBLL.Insert(null, null, new() { Identifier = "51000811000124" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o tipo do veículo. Motivo: CNPJ da empresa inválido.", result.Error);
                }

                // User null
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
                    result = VehicleTypeBLL.Insert(null, null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o tipo do veículo. Motivo: Tipo do veículo não fornecido.", result.Error);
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
                    result = VehicleTypeBLL.Insert(new(), null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o tipo do veículo. Motivo: Lista de tipos de veículos não fornecida.", result.Error);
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
                    result = VehicleTypeBLL.Insert(new(), [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o tipo do veículo. Motivo: Descrição não fornecida.", result.Error);
                }












                // Insert - description null
                [Fact]
                public void Insert_DescriptionNull_BLL()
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
                    result = VehicleTypeBLL.Insert(new() { Description = null }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o tipo do veículo. Motivo: Descrição não fornecida.", result.Error);
                }

                // Insert - description empty
                [Fact]
                public void Insert_DescriptionEmpty_BLL()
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
                    result = VehicleTypeBLL.Insert(new() { Description = "" }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o tipo do veículo. Motivo: Descrição não fornecida.", result.Error);
                }

                // Insert - description space
                [Fact]
                public void Insert_DescriptionSpace_BLL()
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
                    result = VehicleTypeBLL.Insert(new() { Description = " " }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o tipo do veículo. Motivo: Descrição não fornecida.", result.Error);
                }

                // Insert - number parking spaces 0
                [Fact]
                public void Insert_NumberParkingSpaces0_BLL()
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
                    result = VehicleTypeBLL.Insert(new() { Description = "TESTE INSERCAO", NumberParkingSpaces = 0 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o tipo do veículo. Motivo: Número de vagas não fornecido.", result.Error);
                }

                // Insert - number parking spaces invalid
                [Fact]
                public void Insert_NumberParkingSpacesInvalid_BLL()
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
                    result = VehicleTypeBLL.Insert(new() { Description = "TESTE INSERCAO", NumberParkingSpaces = -1 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o tipo do veículo. Motivo: Número de vagas inválido.", result.Error);
                }

                // Insert - Exists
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

                        List<VehicleType> lstVehicleTypeStandard = [];

                        result = VehicleTypeBLL.Standard(company, isWindows);
                        if (!result.Success) throw new Exception(result.Error);                    
                        if (result.ResultObject != null) lstVehicleTypeStandard = (List<VehicleType>)result.ResultObject;

                    #endregion

                    // Act
                    result = VehicleTypeBLL.Insert(new() { Description = "CARRO", NumberParkingSpaces = 1 }, lstVehicleTypeStandard, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o tipo do veículo. Motivo: Já existe esse tipo do veículo cadastrado!!!", result.Error);
                }

                // Insert
                [Theory]
                [MemberData(nameof(VehicleTypeInsert))]
                public void Insert_BLL(VehicleType vehicleType)
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        List<VehicleType> lstVehicleTypeSelect = [];

                        result = VehicleTypeBLL.Standard(company, isWindows);
                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstVehicleTypeSelect = (List<VehicleType>)result.ResultObject;

                    #endregion

                    // Act
                    List<VehicleType> lstVehicleTypeMethod = [];
                    result = VehicleTypeBLL.Insert(vehicleType, lstVehicleTypeSelect, company, isWindows);

                    #region ..:: Assert ::..
                    
                        #region ..:: Method ::..
                    
                            Assert.True(result.Success);

                            if (result.ResultObject != null) lstVehicleTypeMethod = (List<VehicleType>)result.ResultObject;

                            bool bExist = false;
                            foreach(VehicleType veh in lstVehicleTypeMethod)
                            { 
                                if ((vehicleType.Description == veh.Description) && (vehicleType.NumberParkingSpaces == veh.NumberParkingSpaces))
                                    bExist = true; 
                            }

                            Assert.True(bExist);
                            Assert.Null(result.Error);

                        #endregion

                        #region ..:: Select ::..

                            result = VehicleTypeBLL.Select(company, isWindows);

                            Assert.True(result.Success);
                    
                            if (result.ResultObject != null) lstVehicleTypeSelect = (List<VehicleType>)result.ResultObject;

                            bExist = false;
                            foreach(VehicleType veh in lstVehicleTypeSelect)
                            { 
                                if ((vehicleType.Description == veh.Description) && (vehicleType.NumberParkingSpaces == veh.NumberParkingSpaces))
                                    bExist = true;
                            }

                            Assert.True(bExist);
                            Assert.Null(result.Error);

                        #endregion

                    #endregion
                }

            #endregion

            #region ..:: Update ::..

                public static IEnumerable<object[]> VehicleTypeUpdate =>
                [
                    [ new VehicleType { Description = " TESTE ALTERACAO", NumberParkingSpaces = 1 }],
                    [ new VehicleType { Description = "TESTE ALTERACAO ", NumberParkingSpaces = 1 }],
                    [ new VehicleType { Description = " TESTE ALTERACAO ", NumberParkingSpaces = 1 }],
                    [ new VehicleType { Description = "TESTE ALTERAÇÃO", NumberParkingSpaces = 1 }],
                    [ new VehicleType { Description = "teste alteracao", NumberParkingSpaces = 1 }],
                    [ new VehicleType { Description = "TESTE ALTERACAO", NumberParkingSpaces = 1 }],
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
                    result = VehicleTypeBLL.Update(null, null, null, null, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o tipo do veículo. Motivo: Empresa não fornecida.", result.Error);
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
                    result = VehicleTypeBLL.Update(null, null, null, new(), isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o tipo do veículo. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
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
                    result = VehicleTypeBLL.Update(null, null, null, new() { Identifier = null }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o tipo do veículo. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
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
                    result = VehicleTypeBLL.Update(null, null, null, new() { Identifier = "" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o tipo do veículo. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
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
                    result = VehicleTypeBLL.Update(null, null, null, new() { Identifier = " " }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o tipo do veículo. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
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
                    result = VehicleTypeBLL.Update(null, null, null, new() { Identifier = "000000000000" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o tipo do veículo. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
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
                    result = VehicleTypeBLL.Update(null, null, null, new() { Identifier = "06829965641" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o tipo do veículo. Motivo: CPF da empresa inválido.", result.Error);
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
                    result = VehicleTypeBLL.Update(null, null, null, new() { Identifier = "51000811000124" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o tipo do veículo. Motivo: CNPJ da empresa inválido.", result.Error);
                }

                // Vehicle type null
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
                    result = VehicleTypeBLL.Update(null, null, null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o tipo do veículo. Motivo: Tipo do veículo não fornecido.", result.Error);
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
                    result = VehicleTypeBLL.Update(null, new(), null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o tipo do veículo. Motivo: Lista de tipos de veículos não fornecida.", result.Error);
                }

                // Vehicle type empty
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
                    result = VehicleTypeBLL.Update(null, new(), [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o tipo do veículo. Motivo: Descrição não fornecida.", result.Error);
                }

                // Description null
                [Fact]
                public void Update_DescriptionNull_BLL()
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
                    result = VehicleTypeBLL.Update(new(), new() { Description = null }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o tipo do veículo. Motivo: Descrição não fornecida.", result.Error);
                }

                // Description empty
                [Fact]
                public void Update_DescriptionEmpty_BLL()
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
                    result = VehicleTypeBLL.Update(new(), new() { Description = "" }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o tipo do veículo. Motivo: Descrição não fornecida.", result.Error);
                }

                // Description space
                [Fact]
                public void Update_DescriptionSpace_BLL()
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
                    result = VehicleTypeBLL.Update(new(), new() { Description = " " }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o tipo do veículo. Motivo: Descrição não fornecida.", result.Error);
                }

                // Number parking spaces 0
                [Fact]
                public void Update_NumberParkingSpaces0_BLL()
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
                    result = VehicleTypeBLL.Update(new(), new() { Description = "TESTE ALTERACAO", NumberParkingSpaces = 0 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o tipo do veículo. Motivo: Número de vagas não fornecido.", result.Error);
                }

                // Number parking spaces invalid
                [Fact]
                public void Update_NumberParkingSpacesInvalid_BLL()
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
                    result = VehicleTypeBLL.Update(new(), new() { Description = "TESTE ALTERACAO", NumberParkingSpaces = -1 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o tipo do veículo. Motivo: Número de vagas inválido.", result.Error);
                }

                // VehicleTypeOld null
                [Fact]
                public void Update_VehicleTypeOldNull_BLL()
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
                    result = VehicleTypeBLL.Update(null, new() { Description = "TESTE ALTERACAO", NumberParkingSpaces = 1 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o tipo do veículo. Motivo: Tipo do veículo antigo não fornecido.", result.Error);
                }

                // UserOld new
                [Fact]
                public void Update_Old_New_BLL()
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
                    result = VehicleTypeBLL.Update(new(), new() { Description = "TESTE ALTERACAO", NumberParkingSpaces = 1 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o tipo do veículo. Motivo: Descrição antiga não fornecida.", result.Error);
                }

                // VehicleTypeOld description null
                [Fact]
                public void Update_DescriptionOldNull_BLL()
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
                    result = VehicleTypeBLL.Update(new() { Description = null }, new() { Description = "TESTE ALTERACAO", NumberParkingSpaces = 1 }, [], 
                        company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o tipo do veículo. Motivo: Descrição antiga não fornecida.", result.Error);
                }

                // VehicleTypeOld description empty
                [Fact]
                public void Update_DescriptionOldEmpty_BLL()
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
                    result = VehicleTypeBLL.Update(new() { Description = "" }, new() { Description = "TESTE ALTERACAO", NumberParkingSpaces = 1 }, [], 
                        company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o tipo do veículo. Motivo: Descrição antiga não fornecida.", result.Error);
                }

                // VehicleTypeOld description space
                [Fact]
                public void Update_DescriptionOldSpace_BLL()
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
                    result = VehicleTypeBLL.Update(new() { Description = " " }, new() { Description = "TESTE ALTERACAO", NumberParkingSpaces = 1 }, [], 
                        company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o tipo do veículo. Motivo: Descrição antiga não fornecida.", result.Error);
                }

                // Does not exist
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

                        List<VehicleType> lstVehicleTypeStandard = [];

                        result = VehicleTypeBLL.Standard(company, isWindows);
                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstVehicleTypeStandard = (List<VehicleType>)result.ResultObject;

                    #endregion

                    // Act
                    result = VehicleTypeBLL.Update(new() { Description = "TESTE ALTERACAO", NumberParkingSpaces = 1 }, new() { Description = "TESTE ALT", 
                        NumberParkingSpaces = 1 }, lstVehicleTypeStandard, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o tipo do veículo. Motivo: Tipo do veículo não encontrado!!!", result.Error);
                }

                // Update
                [Theory]
                [MemberData(nameof(VehicleTypeUpdate))]
                public void Update_BLL(VehicleType vehicleType)
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        List<VehicleType> lstVehicleTypeStandard = [];

                        result = VehicleTypeBLL.Standard(company, isWindows);
                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstVehicleTypeStandard = (List<VehicleType>)result.ResultObject;

                        result = VehicleTypeBLL.Insert(new() { Description = "TESTE ALTERACAO", NumberParkingSpaces = 1 }, lstVehicleTypeStandard, 
                            company, isWindows);

                        if (!result.Success) throw new Exception(result.Error);

                        string sDescriptionNew = string.Empty;
                        if (vehicleType.Description == " TESTE ALTERACAO") sDescriptionNew = " TESTE";
                        else if (vehicleType.Description == "TESTE ALTERACAO ") sDescriptionNew = "TESTE ";
                        else if (vehicleType.Description == " TESTE ALTERACAO ") sDescriptionNew = " TESTE ";
                        else if (vehicleType.Description == "TESTE ALTERAÇÃO") sDescriptionNew = "TESTÉ";
                        else if (vehicleType.Description == "teste alteracao") sDescriptionNew = "teste";
                        else if (vehicleType.Description == "TESTE ALTERACAO") sDescriptionNew = "TESTE";

                    #endregion

                    // Act
                    List<VehicleType> lstVehicleTypeMethod = [];

                    result = VehicleTypeBLL.Update(vehicleType, new() { Description = sDescriptionNew, 
                        NumberParkingSpaces = vehicleType.NumberParkingSpaces }, lstVehicleTypeStandard, company, isWindows);

                    #region ..:: Assert ::..

                        #region ..:: Method ::..
                    
                            Assert.True(result.Success);

                            if (result.ResultObject != null) lstVehicleTypeMethod = (List<VehicleType>)result.ResultObject;

                            bool bExist = false;
                            foreach(VehicleType veh in lstVehicleTypeMethod)
                            { 
                                if ((Functions.RemoveSpecialCharacter(sDescriptionNew.Trim().ToUpper()) == veh.Description) && 
                                    (vehicleType.NumberParkingSpaces == veh.NumberParkingSpaces)) bExist = true;
                            }

                            Assert.True(bExist);
                            Assert.Null(result.Error);

                        #endregion

                        #region ..:: Select ::..

                            List<VehicleType> lstVehicleTypeSelect = [];
                            result = VehicleTypeBLL.Select(company, isWindows);

                            Assert.True(result.Success);
                    
                            if (result.ResultObject != null) lstVehicleTypeSelect = (List<VehicleType>)result.ResultObject;

                            bExist = false;
                            foreach(VehicleType veh in lstVehicleTypeSelect)
                            { 
                                if ((Functions.RemoveSpecialCharacter(sDescriptionNew.Trim().ToUpper()) == veh.Description) && 
                                    (vehicleType.NumberParkingSpaces == veh.NumberParkingSpaces)) bExist = true;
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