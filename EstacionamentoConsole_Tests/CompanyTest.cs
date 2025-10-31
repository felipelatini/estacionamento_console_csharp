using EstacionamentoConsole_BLL;
using EstacionamentoConsole_Class;
using EstacionamentoConsole_Framework;
using System.Xml.Linq;

namespace EstacionamentoConsole_Tests
{
    public class CompanyTest
    {
        #region ..:: BLL ::..

            #region ..:: Standard ::..

                // Standard
                [Fact]
                public void Standard_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        string bar;
                        if (isWindows) bar = "\\"; else bar = "//";

                        List<Company> lstCompanyStandard = [];
                        List<Company> lstCompanySelect = [];

                    #endregion

                    // Act
                    result = CompanyBLL.Standard(isWindows);

                    if (Directory.Exists(Directory.GetCurrentDirectory() + bar + "files" + bar + "51000811000123"))
                        Directory.Delete(Directory.GetCurrentDirectory() + bar + "files" + bar + "51000811000123");

                    // Assert
                    Assert.True(result.Success);
                    if (result.ResultObject != null) lstCompanyStandard = (List<Company>)result.ResultObject;
        
                    result = CompanyBLL.Select(isWindows);
                    Assert.True(result.Success);

                    if (result.ResultObject != null) lstCompanySelect = (List<Company>)result.ResultObject;

                    Assert.Equal(lstCompanyStandard.Count, lstCompanySelect.Count);
                    Assert.Equal(lstCompanyStandard[0].Identifier, lstCompanySelect[0].Identifier);
                    Assert.Equal(lstCompanyStandard[0].Name, lstCompanySelect[0].Name);
                    Assert.Null(result.Error);
                }

            #endregion

            #region ..:: Select ::..

                // Select
                [Fact]
                public void Select_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        List<Company> lstCompanyStandard = [];

                        result = CompanyBLL.Standard(isWindows);
                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstCompanyStandard = (List<Company>)result.ResultObject;

                        string bar;
                        if (isWindows) bar = "\\"; else bar = "//";

                        if (Directory.Exists(Directory.GetCurrentDirectory() + bar + "files" + bar + "51000811000123"))
                            Directory.Delete(Directory.GetCurrentDirectory() + bar + "files" + bar + "51000811000123");

                    #endregion

                    // Act
                    List<Company> lstCompanyMethod = [];
                    result = CompanyBLL.Select(isWindows);

                    // Assert
                    Assert.True(result.Success);

                    if (result.ResultObject != null) lstCompanyMethod = (List<Company>)result.ResultObject;

                    Assert.Equal(lstCompanyStandard.Count, lstCompanyMethod.Count);
                    Assert.Equal(lstCompanyStandard[0].Identifier, lstCompanyMethod[0].Identifier);
                    Assert.Equal(lstCompanyStandard[0].Name, lstCompanyMethod[0].Name);
                    Assert.Null(result.Error);
                }

            #endregion

            #region ..:: Delete ::..

                public static IEnumerable<object[]> CompanyDelete =>
                [
                    [ new Company { Identifier = "51000811000123", Name = " TESTE EXCLUSAO" }],
                    [ new Company { Identifier = "51000811000123", Name = "TESTE EXCLUSAO " }],
                    [ new Company { Identifier = "51000811000123", Name = " TESTE EXCLUSAO " }],
                    [ new Company { Identifier = "51000811000123", Name = "TESTE EXCLUSÃO" }],
                    [ new Company { Identifier = "51000811000123", Name = "teste exclusao" }],
                    [ new Company { Identifier = "51000811000123", Name = "TESTE EXCLUSAO" }]
                ];

                // Delete - null
                [Fact]
                public void Delete_Null_BLL()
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
                    result = CompanyBLL.Delete(null, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a empresa. Motivo: Empresa não fornecida.", result.Error);
                }

                // Delete - empty
                [Fact]
                public void Delete_Empty_BLL()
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
                    result = CompanyBLL.Delete(new(), [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a empresa. Motivo: CNPJ/CPF não fornecido.", result.Error);
                }

                // Identifier null
                [Fact]
                public void Delete_IdentifierNull_BLL()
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
                    result = CompanyBLL.Delete(new() { Identifier = null }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a empresa. Motivo: CNPJ/CPF não fornecido.", result.Error);
                }

                // Identifier empty
                [Fact]
                public void Delete_IdentifierEmpty_BLL()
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
                    result = CompanyBLL.Delete(new() { Identifier = "" }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a empresa. Motivo: CNPJ/CPF não fornecido.", result.Error);
                }

                // Identifier space
                [Fact]
                public void Delete_IdentifierSpace_BLL()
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
                    result = CompanyBLL.Delete(new() { Identifier = " " }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a empresa. Motivo: CNPJ/CPF não fornecido.", result.Error);
                }

                // Identifier digits other than 11
                [Fact]
                public void Delete_IdentifierDigitsOtherThan11_BLL()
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
                    result = CompanyBLL.Delete(new() { Identifier = "000000000000" }, [], isWindows);

                    // Assert ::..
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a empresa. Motivo: CNPJ/CPF inválido.", result.Error);
                }

                // Identifier invalid CPF
                [Fact]
                public void Delete_IdentifierInvalidCPF_BLL()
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
                    result = CompanyBLL.Delete(new() { Identifier = "06829965641" }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a empresa. Motivo: CPF inválido.", result.Error);
                }

                // Identifier invalid CNPJ
                [Fact]
                public void Delete_IdentifierInvalidCNPJ_BLL()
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
                    result = CompanyBLL.Delete(new() { Identifier = "51000811000124" }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a empresa. Motivo: CNPJ inválido.", result.Error);
                }

                // Delete - list null
                [Fact]
                public void Delete_ListNull_BLL()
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
                    result = CompanyBLL.Delete(new() { Identifier = "51000811000123", Name = "TESTE EXCLUSAO" }, null, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a empresa. Motivo: Lista de empresas não fornecida.", result.Error);
                }

                // Delete - Does not exist
                [Fact]
                public void Delete_DoesNotExist_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        List<Company> lstCompanyStandard = [];

                        result = CompanyBLL.Standard(isWindows);
                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstCompanyStandard = (List<Company>)result.ResultObject;

                        string bar;
                        if (isWindows) bar = "\\"; else bar = "//";

                        if (Directory.Exists(Directory.GetCurrentDirectory() + bar + "files" + bar + "51000811000123"))
                            Directory.Delete(Directory.GetCurrentDirectory() + bar + "files" + bar + "51000811000123");

                    #endregion

                    // Act
                    result = CompanyBLL.Delete(new() { Identifier = "50406723000163", Name = "TESTE EXCLUSAO" }, lstCompanyStandard, true);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a empresa. Motivo: Empresa não encontrada!!!", result.Error);
                }

                // Delete
                [Theory]
                [MemberData(nameof(CompanyDelete))]
                public void Delete_BLL(Company company)
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        List<Company> lstCompanyStandard = [];

                        result = CompanyBLL.Standard(isWindows);
                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstCompanyStandard = (List<Company>)result.ResultObject;

                        string bar;
                        if (isWindows) bar = "\\"; else bar = "//";

                        if (Directory.Exists(Directory.GetCurrentDirectory() + bar + "files" + bar + "51000811000123"))
                            Directory.Delete(Directory.GetCurrentDirectory() + bar + "files" + bar + "51000811000123", true);

                        result = CompanyBLL.Insert(new() { Identifier = "51000811000123", Name = "TESTE EXCLUSAO" }, lstCompanyStandard, isWindows);
                        if (!result.Success) throw new Exception(result.Error);

                    #endregion

                    // Act
                    List<Company> lstCompanyMethod = [];
                    result = CompanyBLL.Delete(company, lstCompanyStandard, isWindows);

                    #region ..:: Assert ::..

                        #region ..:: Method ::..

                            Assert.True(result.Success);

                            if (result.ResultObject != null) lstCompanyMethod = (List<Company>)result.ResultObject;

                            Assert.Equal(lstCompanyStandard.Count, lstCompanyMethod.Count);
                            Assert.Equal(lstCompanyStandard[0].Identifier, lstCompanyMethod[0].Identifier);
                            Assert.Equal(lstCompanyStandard[0].Name, lstCompanyMethod[0].Name);
                            Assert.Null(result.Error);

                        #endregion

                        #region ..:: Select ::..

                            List<Company> lstCompanySelect = [];
                            result = CompanyBLL.Select(isWindows);

                            Assert.True(result.Success);
                    
                            if (result.ResultObject != null) lstCompanySelect = (List<Company>)result.ResultObject;

                            Assert.Equal(lstCompanyStandard.Count, lstCompanySelect.Count);
                            Assert.Equal(lstCompanyStandard[0].Identifier, lstCompanySelect[0].Identifier);
                            Assert.Equal(lstCompanyStandard[0].Name, lstCompanySelect[0].Name);
                            Assert.Null(result.Error);

                        #endregion

                    #endregion
                }

            #endregion

            #region ..:: Insert ::..

                public static IEnumerable<object[]> CompanyInsert =>
                [
                    [ new Company { Identifier = "51000811000123", Name = " TESTE INSERCAO" }],
                    [ new Company { Identifier = "51000811000123", Name = "TESTE INSERCAO " }],
                    [ new Company { Identifier = "51000811000123", Name = " TESTE INSERCAO " }],
                    [ new Company { Identifier = "51000811000123", Name = "TESTE INSERÇÃO" }],
                    [ new Company { Identifier = "51000811000123", Name = "teste insercao" }],
                    [ new Company { Identifier = "51000811000123", Name = "TESTE INSERCAO" }]
                ];

                // Insert - null
                [Fact]
                public void Insert_Null_BLL()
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
                    result = CompanyBLL.Insert(null, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a empresa. Motivo: Empresa não fornecida.", result.Error);
                }

                // Insert - empty
                [Fact]
                public void Insert_Empty_BLL()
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
                    result = CompanyBLL.Insert(new(), [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a empresa. Motivo: CNPJ/CPF não fornecido.", result.Error);
                }

                // Identifier null
                [Fact]
                public void Insert_IdentifierNull_BLL()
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
                    result = CompanyBLL.Insert(new() { Identifier = null }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a empresa. Motivo: CNPJ/CPF não fornecido.", result.Error);
                }

                // Identifier empty
                [Fact]
                public void Insert_IdentifierEmpty_BLL()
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
                    result = CompanyBLL.Insert(new() { Identifier = "" }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a empresa. Motivo: CNPJ/CPF não fornecido.", result.Error);
                }

                // Identifier space
                [Fact]
                public void Insert_IdentifierSpace_BLL()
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
                    result = CompanyBLL.Insert(new() { Identifier = " " }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a empresa. Motivo: CNPJ/CPF não fornecido.", result.Error);
                }

                // Identifier digits other than 11
                [Fact]
                public void Insert_IdentifierDigitsOtherThan11_BLL()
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
                    result = CompanyBLL.Insert(new() { Identifier = "000000000000" }, [], isWindows);

                    // Assert ::..
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a empresa. Motivo: CNPJ/CPF inválido.", result.Error);
                }

                // Identifier invalid CPF
                [Fact]
                public void Insert_IdentifierInvalidCPF_BLL()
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
                    result = CompanyBLL.Insert(new() { Identifier = "06829965641" }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a empresa. Motivo: CPF inválido.", result.Error);
                }

                // Identifier invalid CNPJ
                [Fact]
                public void Insert_IdentifierInvalidCNPJ_BLL()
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
                    result = CompanyBLL.Insert(new() { Identifier = "51000811000124" }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a empresa. Motivo: CNPJ inválido.", result.Error);
                }

                // Name null
                [Fact]
                public void Insert_NameNull_BLL()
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
                    result = CompanyBLL.Insert(new() { Identifier = "51000811000123", Name = null }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a empresa. Motivo: Nome não fornecido.", result.Error);
                }

                // Name empty
                [Fact]
                public void Insert_NameEmpty_BLL()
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
                    result = CompanyBLL.Insert(new() { Identifier = "51000811000123", Name = "" }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a empresa. Motivo: Nome não fornecido.", result.Error);
                }

                // Name space
                [Fact]
                public void Insert_NameSpace_BLL()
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
                    result = CompanyBLL.Insert(new() { Identifier = "51000811000123", Name = " " }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a empresa. Motivo: Nome não fornecido.", result.Error);
                }

                // List null
                [Fact]
                public void Insert_ListNull_BLL()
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
                    result = CompanyBLL.Insert(new() { Identifier = "51000811000123", Name = "TESTE INSERCAO" }, null, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a empresa. Motivo: Lista de empresas não fornecida.", result.Error);
                }

                // Exists
                [Fact]
                public void Insert_Exists_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        List<Company> lstCompanyStandard = [];

                        result = CompanyBLL.Standard(isWindows);
                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstCompanyStandard = (List<Company>)result.ResultObject;

                        string bar;
                        if (isWindows) bar = "\\"; else bar = "//";

                        if (Directory.Exists(Directory.GetCurrentDirectory() + bar + "files" + bar + "51000811000123"))
                            Directory.Delete(Directory.GetCurrentDirectory() + bar + "files" + bar + "51000811000123", true);

                    #endregion

                    // Act
                    result = CompanyBLL.Insert(new() { Identifier = "00000000000000", Name = "ESTACIONAMENTO PARKSYS" }, lstCompanyStandard, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a empresa. Motivo: Já existe essa empresa cadastrada!!!", result.Error);
                }

                // Insert
                [Theory]
                [MemberData(nameof(CompanyInsert))]
                public void Insert_BLL(Company company)
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        #region ..:: Delete file users ::..

                            string bar;
                            if (isWindows) bar = "\\"; else bar = "//";

                            string baseDirectory = Directory.GetCurrentDirectory();
                            string pathUser = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "user.txt");

                            if (File.Exists(pathUser))
                            {
                                File.Delete(pathUser);

                                bool bFileOpen = true;
                                while (bFileOpen) {
                                    if (!Functions.FileOpen(pathUser)) bFileOpen = false;
                                    else Thread.Sleep(160);
                                }
                            }

                        #endregion

                        List<Company> lstCompanySelect = [];

                        result = CompanyBLL.Standard(isWindows);
                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstCompanySelect = (List<Company>)result.ResultObject;

                        if (Directory.Exists(Directory.GetCurrentDirectory() + bar + "files" + bar + "51000811000123"))
                            Directory.Delete(Directory.GetCurrentDirectory() + bar + "files" + bar + "51000811000123", true);

                    #endregion

                    // Act
                    List<Company> lstCompanyMethod = [];
                    result = CompanyBLL.Insert(company, lstCompanySelect, isWindows);

                    #region ..:: Assert ::..

                        #region ..:: Method ::..
                    
                            Assert.True(result.Success);

                            if (result.ResultObject != null) lstCompanyMethod = (List<Company>)result.ResultObject;

                            bool bExist = false;
                            foreach(Company com in lstCompanyMethod)
                            { if (company.Identifier == com.Identifier) bExist = true; }

                            Assert.True(bExist);
                            Assert.Null(result.Error);

                        #endregion

                        #region ..:: Select ::..

                            result = CompanyBLL.Select(isWindows);

                            Assert.True(result.Success);
                    
                            if (result.ResultObject != null) lstCompanySelect = (List<Company>)result.ResultObject;

                            bExist = false;
                            foreach(Company com in lstCompanySelect)
                            { if (company.Identifier == com.Identifier) bExist = true; }

                            Assert.True(bExist);
                            Assert.Null(result.Error);

                        #endregion

                    #endregion
                }

            #endregion

            #region ..:: Update ::..

                public static IEnumerable<object[]> CompanyUpdate =>
                [
                    [ new Company { Identifier = "51000811000123", Name = " TESTE ALTERACAO" }],
                    [ new Company { Identifier = "51000811000123", Name = "TESTE ALTERACAO " }],
                    [ new Company { Identifier = "51000811000123", Name = " TESTE ALTERACAO " }],
                    [ new Company { Identifier = "51000811000123", Name = "TESTE ALTERAÇÃO" }],
                    [ new Company { Identifier = "51000811000123", Name = "teste alteracao" }],
                    [ new Company { Identifier = "51000811000123", Name = "TESTE ALTERACAO" }]
                ];

                // CompanyNew null
                [Fact]
                public void Update_CompanyNewNull_BLL()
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
                    result = CompanyBLL.Update(new(), null, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a empresa. Motivo: Empresa não fornecida.", result.Error);
                }

                // CompanyNew empty
                [Fact]
                public void Update_Empty_BLL()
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
                    result = CompanyBLL.Update(new(), new(), [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a empresa. Motivo: CNPJ/CPF não fornecido.", result.Error);
                }

                // Identifier null
                [Fact]
                public void Update_IdentifierNull_BLL()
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
                    result = CompanyBLL.Update(new(), new() { Identifier = null }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a empresa. Motivo: CNPJ/CPF não fornecido.", result.Error);
                }

                // Identifier empty
                [Fact]
                public void Update_IdentifierEmpty_BLL()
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
                    result = CompanyBLL.Update(new(), new() { Identifier = "" }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a empresa. Motivo: CNPJ/CPF não fornecido.", result.Error);
                }

                // Identifier space
                [Fact]
                public void Update_IdentifierSpace_BLL()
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
                    result = CompanyBLL.Update(new(), new() { Identifier = " " }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a empresa. Motivo: CNPJ/CPF não fornecido.", result.Error);
                }

                // Identifier digits other than 11
                [Fact]
                public void Update_IdentifierDigitsOtherThan11_BLL()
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
                    result = CompanyBLL.Update(new(), new() { Identifier = "000000000000" }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a empresa. Motivo: CNPJ/CPF inválido.", result.Error);
                }

                // Identifier invalid CPF
                [Fact]
                public void Update_IdentifierInvalidCPF_BLL()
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
                    result = CompanyBLL.Update(new(), new() { Identifier = "06829965641" }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a empresa. Motivo: CPF inválido.", result.Error);
                }

                // Identifier invalid CNPJ
                [Fact]
                public void Update_IdentifierInvalidCNPJ_BLL()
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
                    result = CompanyBLL.Update(new(), new() { Identifier = "51000811000124" }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a empresa. Motivo: CNPJ inválido.", result.Error);
                }

                // Name null
                [Fact]
                public void Update_NameNull_BLL()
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
                    result = CompanyBLL.Update(new(), new() { Identifier = "51000811000123", Name = null }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a empresa. Motivo: Nome não fornecido.", result.Error);
                }

                // Name empty
                [Fact]
                public void Update_NameEmpty_BLL()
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
                    result = CompanyBLL.Insert(new() { Identifier = "51000811000123", Name = "" }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a empresa. Motivo: Nome não fornecido.", result.Error);
                }

                // Update - name space
                [Fact]
                public void Update_NameSpace_BLL()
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
                    result = CompanyBLL.Update(new(), new() { Identifier = "51000811000123", Name = " " }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a empresa. Motivo: Nome não fornecido.", result.Error);
                }

                // Update - list null
                [Fact]
                public void Update_ListNull_BLL()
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
                    result = CompanyBLL.Update(new(), new(), null, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a empresa. Motivo: Lista de empresas não fornecida.", result.Error);
                }

                // Update - CompanyOld null
                [Fact]
                public void Update_CompanyOldNull_BLL()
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
                    result = CompanyBLL.Update(null, new() { Identifier = "51000811000123", Name = "TESTE ALTERACAO" }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a empresa. Motivo: Empresa antiga não fornecida.", result.Error);
                }

                // Update - CompanyOld new
                [Fact]
                public void Update_Old_New_BLL()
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
                    result = CompanyBLL.Update(new(), new() { Identifier = "51000811000123", Name = "TESTE ALTERACAO" }, [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a empresa. Motivo: CNPJ/CPF antigo não fornecido.", result.Error);
                }

                // Identifier old null
                [Fact]
                public void Update_IdentifierOldNull_BLL()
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
                    result = CompanyBLL.Update(new() { Identifier = null }, new() { Identifier = "51000811000123", Name = "TESTE ALTERACAO" }, [], 
                        isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a empresa. Motivo: CNPJ/CPF antigo não fornecido.", result.Error);
                }

                // Identifier old empty
                [Fact]
                public void Update_IdentifierOldEmpty_BLL()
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
                    result = CompanyBLL.Update(new() { Identifier = "" }, new() { Identifier = "51000811000123", Name = "TESTE ALTERACAO" }, [], 
                        isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a empresa. Motivo: CNPJ/CPF antigo não fornecido.", result.Error);
                }

                // Identifier old space
                [Fact]
                public void Update_IdentifierOldSpace_BLL()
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
                    result = CompanyBLL.Update(new() { Identifier = " " }, new() { Identifier = "51000811000123", Name = "TESTE ALTERACAO" }, [], 
                        isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a empresa. Motivo: CNPJ/CPF antigo não fornecido.", result.Error);
                }

                // Identifier old digits other than 11
                [Fact]
                public void Update_IdentifierOldDigitsOtherThan11_BLL()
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
                    result = CompanyBLL.Update(new() { Identifier = "000000000000" }, new() { Identifier = "51000811000123", Name = "TESTE ALTERACAO" }, 
                        [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a empresa. Motivo: CNPJ/CPF antigo inválido.", result.Error);
                }

                // Identifier old invalid CPF
                [Fact]
                public void Update_IdentifierOldInvalidCPF_BLL()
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
                    result = CompanyBLL.Update(new() { Identifier = "06829965641" }, new() { Identifier = "51000811000123", Name = "TESTE ALTERACAO" }, 
                        [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a empresa. Motivo: CPF antigo inválido.", result.Error);
                }

                // Identifier invalid CNPJ
                [Fact]
                public void Update_IdentifierOldInvalidCNPJ_BLL()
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
                    result = CompanyBLL.Update(new() { Identifier = "51000811000124" }, new() { Identifier = "51000811000123", Name = "TESTE ALTERACAO" }, 
                        [], isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a empresa. Motivo: CNPJ antigo inválido.", result.Error);
                }

                // Update - Does not exist
                [Fact]
                public void Update_DoesNotExist_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        List<Company> lstCompanyStandard = [];

                        result = CompanyBLL.Standard(isWindows);
                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstCompanyStandard = (List<Company>)result.ResultObject;

                        string bar;
                        if (isWindows) bar = "\\"; else bar = "//";

                        if (Directory.Exists(Directory.GetCurrentDirectory() + bar + "files" + bar + "51000811000123"))
                            Directory.Delete(Directory.GetCurrentDirectory() + bar + "files" + bar + "51000811000123");

                    #endregion

                    // Act
                    result = CompanyBLL.Update(new() { Identifier = "50406723000163", Name = "TESTE ALTERACAO" }, new() { Identifier = "50406723000163", 
                        Name = "TESTE ALT" }, lstCompanyStandard, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a empresa. Motivo: Empresa não encontrada!!!", result.Error);
                }

                // Update
                [Theory]
                [MemberData(nameof(CompanyUpdate))]
                public void Update_BLL(Company company)
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        List<Company> lstCompanyStandard = [];

                        result = CompanyBLL.Standard(isWindows);
                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstCompanyStandard = (List<Company>)result.ResultObject;

                        string bar;
                        if (isWindows) bar = "\\"; else bar = "//";

                        if (Directory.Exists(Directory.GetCurrentDirectory() + bar + "files" + bar + "51000811000123"))
                            Directory.Delete(Directory.GetCurrentDirectory() + bar + "files" + bar + "51000811000123", true);

                        result = CompanyBLL.Insert(new() { Identifier = "51000811000123", Name = "TESTE ALTERACAO" }, lstCompanyStandard, isWindows);
                        if (!result.Success) throw new Exception(result.Error);

                        string sNameNew = string.Empty;
                        if (company.Name == " TESTE ALTERACAO") sNameNew = " TESTE";
                        else if (company.Name == "TESTE ALTERACAO ") sNameNew = "TESTE ";
                        else if (company.Name == " TESTE ALTERACAO ") sNameNew = " TESTE ";
                        else if (company.Name == "TESTE ALTERAÇÃO") sNameNew = "TESTE";
                        else if (company.Name == "teste alteracao") sNameNew = "teste";
                        else if (company.Name == "TESTE ALTERACAO") sNameNew = "TESTE";

                    #endregion

                    // Act
                    List<Company> lstCompanyMethod = [];
                    result = CompanyBLL.Update(company, new() { Identifier = "51000811000123", Name = sNameNew }, lstCompanyStandard, isWindows);

                    #region ..:: Arrange ::..

                        #region ..:: Method ::..
                    
                            Assert.True(result.Success);

                            if (result.ResultObject != null) lstCompanyMethod = (List<Company>)result.ResultObject;

                            bool bExist = false;
                            foreach(Company com in lstCompanyMethod)
                            { 
                                if ((company.Identifier == com.Identifier) && (Functions.RemoveSpecialCharacter(sNameNew.Trim().ToUpper()) == com.Name)) 
                                    bExist = true;
                            }

                            Assert.True(bExist);
                            Assert.Null(result.Error);

                        #endregion

                        #region ..:: Select ::..

                            List<Company> lstCompanySelect = [];
                            result = CompanyBLL.Select(isWindows);

                            Assert.True(result.Success);
                    
                            if (result.ResultObject != null) lstCompanySelect = (List<Company>)result.ResultObject;

                            bExist = false;
                            foreach(Company com in lstCompanySelect)
                            { 
                                if ((company.Identifier == com.Identifier) && (Functions.RemoveSpecialCharacter(sNameNew.Trim().ToUpper()) == com.Name)) 
                                    bExist = true;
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