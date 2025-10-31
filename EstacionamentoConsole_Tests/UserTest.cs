using EstacionamentoConsole_BLL;
using EstacionamentoConsole_Class;
using EstacionamentoConsole_Framework;

namespace EstacionamentoConsole_Tests
{
    public class UserTest
    {
        #region ..:: BLL ::..

            #region ..:: Standard ::..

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

                        List<User> lstUserStandard = [];
                        List<User> lstUserSelect = [];                        

                    #endregion

                    // Act
                    result = UserBLL.Standard(company, isWindows);

                    #region ..:: Assert ::..

                        #region ..:: Standard ::..

                            Assert.True(result.Success);
                            if (result.ResultObject != null) lstUserStandard = (List<User>)result.ResultObject;                            

                        #endregion

                        #region ..:: Select ::..

                            result = UserBLL.Select(company, isWindows);

                            Assert.True(result.Success);
                            if (result.ResultObject != null) lstUserSelect = (List<User>)result.ResultObject;

                            Assert.Equal(lstUserStandard.Count, lstUserSelect.Count);
                            Assert.Equal(lstUserStandard[0].Identifier, lstUserSelect[0].Identifier);
                            Assert.Equal(lstUserStandard[0].Name, lstUserSelect[0].Name);
                            Assert.Equal(lstUserStandard[0].Password, lstUserSelect[0].Password);
                            Assert.Null(result.Error);

                        #endregion

                    #endregion
                }

            #endregion

            #region ..:: Select ::..

                [Fact]
                public void Select_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        #region ..:: Get the User ::..

                            List<User> lstUserStandard = [];

                            result = UserBLL.Standard(company, isWindows);
                            if (!result.Success) throw new Exception(result.Error);
                            if (result.ResultObject != null) lstUserStandard = (List<User>)result.ResultObject;

                        #endregion                        

                    #endregion

                    // Act
                    List<User> lstUserMethod = [];
                    result = UserBLL.Select(company, isWindows);

                    #region ..:: Assert ::..

                        Assert.True(result.Success);
                        if (result.ResultObject != null) lstUserMethod = (List<User>)result.ResultObject;

                        Assert.Equal(lstUserStandard.Count, lstUserMethod.Count);
                        Assert.Equal(lstUserStandard[0].Identifier, lstUserMethod[0].Identifier);
                        Assert.Equal(lstUserStandard[0].Name, lstUserMethod[0].Name);
                        Assert.Equal(lstUserStandard[0].Password, lstUserMethod[0].Password);
                        Assert.Null(result.Error);

                    #endregion
                }

            #endregion

            #region ..:: Delete ::..

                public static IEnumerable<object[]> UserDelete =>
                [
                    [ new User { Identifier = "11111111111", Name = " TESTE EXCLUSAO", Password = "123" }],
                    [ new User { Identifier = "11111111111", Name = "TESTE EXCLUSAO ", Password = "123" }],
                    [ new User { Identifier = "11111111111", Name = " TESTE EXCLUSAO ", Password = "123" }],
                    [ new User { Identifier = "11111111111", Name = "TESTE EXCLUSÃO", Password = "123" }],
                    [ new User { Identifier = "11111111111", Name = "teste exclusao", Password = "123" }],
                    [ new User { Identifier = "11111111111", Name = "TESTE EXCLUSAO", Password = " 123" }],
                    [ new User { Identifier = "11111111111", Name = "TESTE EXCLUSAO", Password = "123 " }],
                    [ new User { Identifier = "11111111111", Name = "TESTE EXCLUSAO", Password = " 123 " }],
                    [ new User { Identifier = "11111111111", Name = "TESTE EXCLUSAO", Password = "123" }]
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
                    result = UserBLL.Delete(null, null, null, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o usuário. Motivo: Empresa não fornecida.", result.Error);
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
                    result = UserBLL.Delete(null, null, new(), isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o usuário. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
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
                    result = UserBLL.Delete(null, null, new() { Identifier = null }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o usuário. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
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
                    result = UserBLL.Delete(null, null, new() { Identifier = "" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o usuário. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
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
                    result = UserBLL.Delete(null, null, new() { Identifier = " " }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o usuário. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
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
                    result = UserBLL.Delete(null, null, new() { Identifier = "000000000000" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o usuário. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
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
                    result = UserBLL.Delete(null, null, new() { Identifier = "06829965641" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o usuário. Motivo: CPF da empresa inválido.", result.Error);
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
                    result = UserBLL.Delete(null, null, new() { Identifier = "51000811000124" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o usuário. Motivo: CNPJ da empresa inválido.", result.Error);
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
                    result = UserBLL.Delete(null, null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o usuário. Motivo: Usuário não fornecido.", result.Error);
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
                    result = UserBLL.Delete(new(), null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o usuário. Motivo: Lista de usuários não fornecida.", result.Error);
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
                    result = UserBLL.Delete(new(), [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o usuário. Motivo: CPF não fornecido.", result.Error);
                }

                // Identifier null
                [Fact]
                public void Delete_IdentifierNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Delete(new() { Identifier = null }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o usuário. Motivo: CPF não fornecido.", result.Error);
                }

                // Identifier empty
                [Fact]
                public void Delete_IdentifierEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Delete(new() { Identifier = "" }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o usuário. Motivo: CPF não fornecido.", result.Error);
                }

                // Identifier space
                [Fact]
                public void Delete_IdentifierSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion
                    
                    // Act
                    result = UserBLL.Delete(new() { Identifier = " " }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o usuário. Motivo: CPF não fornecido.", result.Error);
                }

                // Identifier digits other than 11
                [Fact]
                public void Delete_IdentifierDigitsOtherThan11_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion
                    
                    // Act
                    result = UserBLL.Delete(new() { Identifier = "000000000000" }, [], company, isWindows);

                    // Assert ::..
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o usuário. Motivo: CPF inválido.", result.Error);
                }

                // Identifier invalid
                [Fact]
                public void Delete_IdentifierInvalid_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Delete(new() { Identifier = "06829965641" }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o usuário. Motivo: CPF inválido.", result.Error);
                }

                // Does not exist
                [Fact]
                public void Delete_DoesNotExist_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        #region ..:: Get the User ::..

                            List<User> lstUserStandard = [];

                            result = UserBLL.Standard(company, isWindows);
                            if (!result.Success) throw new Exception(result.Error);
                            if (result.ResultObject != null) lstUserStandard = (List<User>)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Delete(new() { Identifier = "11111111111" }, lstUserStandard, company, true);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir o usuário. Motivo: Usuário não encontrado!!!", result.Error);
                }

                // Delete
                [Theory]
                [MemberData(nameof(UserDelete))]
                public void Delete_BLL(User user)
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        #region ..:: Get the User ::..

                            List<User> lstUserStandard = [];

                            result = UserBLL.Standard(company, isWindows);
                            if (!result.Success) throw new Exception(result.Error);
                            if (result.ResultObject != null) lstUserStandard = (List<User>)result.ResultObject;

                            result = UserBLL.Insert(new() { Identifier = "11111111111", Name = "TESTE EXCLUSAO", Password = "123" }, lstUserStandard, 
                                company, isWindows);

                            if (!result.Success) throw new Exception(result.Error);

                        #endregion

                    #endregion

                    // Act
                    List<User> lstUserMethod = [];
                    result = UserBLL.Delete(user, lstUserStandard, company, isWindows);

                    #region ..:: Assert ::..

                        #region ..:: Method ::..

                            Assert.True(result.Success);

                            if (result.ResultObject != null) lstUserMethod = (List<User>)result.ResultObject;

                            Assert.Equal(lstUserStandard.Count, lstUserMethod.Count);
                            Assert.Equal(lstUserStandard[0].Identifier, lstUserMethod[0].Identifier);
                            Assert.Equal(lstUserStandard[0].Name, lstUserMethod[0].Name);
                            Assert.Equal(lstUserStandard[0].Password, lstUserMethod[0].Password);
                            Assert.Null(result.Error);

                        #endregion

                        #region ..:: Select ::..

                            List<User> lstUserSelect = [];
                            result = UserBLL.Select(company, isWindows);

                            Assert.True(result.Success);
                    
                            if (result.ResultObject != null) lstUserSelect = (List<User>)result.ResultObject;

                            Assert.Equal(lstUserStandard.Count, lstUserSelect.Count);
                            Assert.Equal(lstUserStandard[0].Identifier, lstUserSelect[0].Identifier);
                            Assert.Equal(lstUserStandard[0].Name, lstUserSelect[0].Name);
                            Assert.Equal(lstUserStandard[0].Password, lstUserSelect[0].Password);
                            Assert.Null(result.Error);

                        #endregion

                    #endregion
                }

            #endregion

            #region ..:: Insert ::..

                public static IEnumerable<object[]> UserInsert =>
                [
                    [ new User { Identifier = "11111111111", Name = " TESTE INSERCAO", Password = "123" }],
                    [ new User { Identifier = "11111111111", Name = "TESTE INSERCAO ", Password = "123" }],
                    [ new User { Identifier = "11111111111", Name = " TESTE INSERCAO ", Password = "123" }],
                    [ new User { Identifier = "11111111111", Name = "TESTE INSERÇÃO", Password = "123" }],
                    [ new User { Identifier = "11111111111", Name = "teste insercao", Password = "123" }],
                    [ new User { Identifier = "11111111111", Name = "TESTE INSERCAO", Password = " 123" }],
                    [ new User { Identifier = "11111111111", Name = "TESTE INSERCAO", Password = "123 " }],
                    [ new User { Identifier = "11111111111", Name = "TESTE INSERCAO", Password = " 123 " }],
                    [ new User { Identifier = "11111111111", Name = "TESTE INSERCAO", Password = "123" }]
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
                    result = UserBLL.Insert(null, null, null, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: Empresa não fornecida.", result.Error);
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
                    result = UserBLL.Insert(null, null, new(), isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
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
                    result = UserBLL.Insert(null, null, new() { Identifier = null }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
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
                    result = UserBLL.Insert(null, null, new() { Identifier = "" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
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
                    result = UserBLL.Insert(null, null, new() { Identifier = " " }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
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
                    result = UserBLL.Insert(null, null, new() { Identifier = "000000000000" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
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
                    result = UserBLL.Insert(null, null, new() { Identifier = "06829965641" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: CPF da empresa inválido.", result.Error);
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
                    result = UserBLL.Insert(null, null, new() { Identifier = "51000811000124" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: CNPJ da empresa inválido.", result.Error);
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
                    result = UserBLL.Insert(null, null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: Usuário não fornecido.", result.Error);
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
                    result = UserBLL.Insert(new(), null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: Lista de usuários não fornecida.", result.Error);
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
                    result = UserBLL.Insert(new(), [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: CPF não fornecido.", result.Error);
                }

                // Identifier null
                [Fact]
                public void Insert_IdentifierNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Insert(new() { Identifier = null }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: CPF não fornecido.", result.Error);
                }

                // Identifier empty
                [Fact]
                public void Insert_IdentifierEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Insert(new() { Identifier = "" }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: CPF não fornecido.", result.Error);
                }

                // Identifier space
                [Fact]
                public void Insert_IdentifierSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Insert(new() { Identifier = " " }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: CPF não fornecido.", result.Error);
                }

                // Identifier digits other than 11
                [Fact]
                public void Insert_IdentifierDigitsOtherThan11_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Insert(new() { Identifier = "000000000000" }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: CPF inválido.", result.Error);
                }

                // Identifier invalid
                [Fact]
                public void Insert_IdentifierInvalid_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Insert(new() { Identifier = "06829965641" }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: CPF inválido.", result.Error);
                }

                // Name null
                [Fact]
                public void Insert_NameNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Insert(new() { Identifier = "00000000000", Name = null }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: Nome não fornecido.", result.Error);
                }

                // Name empty
                [Fact]
                public void Insert_NameEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Insert(new() { Identifier = "00000000000", Name = "" }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: Nome não fornecido.", result.Error);
                }

                // Name space
                [Fact]
                public void Insert_NameSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Insert(new() { Identifier = "00000000000", Name = " " }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: Nome não fornecido.", result.Error);
                }

                // Password null
                [Fact]
                public void Insert_PasswordNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Insert(new() { Identifier = "00000000000", Name = "TESTE INSERCAO", Password = null }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: Senha não fornecida.", result.Error);
                }

                // Password empty
                [Fact]
                public void Insert_PasswordEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Insert(new() { Identifier = "00000000000", Name = "TESTE INSERCAO", Password = "" }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: Senha não fornecida.", result.Error);
                }

                // Password space
                [Fact]
                public void Insert_PasswordSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Insert(new() { Identifier = "00000000000", Name = "TESTE INSERCAO", Password = " " }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: Senha não fornecida.", result.Error);
                }

                // Exists
                [Fact]
                public void Insert_Exists_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        #region ..:: Get the User ::..

                            List<User> lstUserStandard = [];

                            result = UserBLL.Standard(company, isWindows);
                            if (!result.Success) throw new Exception(result.Error);
                            if (result.ResultObject != null) lstUserStandard = (List<User>)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Insert(new() { Identifier = "00000000000", Name = "ADMINISTRADOR", Password = "123" }, lstUserStandard, company, 
                        isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir o usuário. Motivo: Já existe esse usuário cadastrado!!!", result.Error);
                }

                // Insert
                [Theory]
                [MemberData(nameof(UserInsert))]
                public void Insert_BLL(User user)
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        #region ..:: Get the User ::..

                            List<User> lstUserStandard = [];

                            result = UserBLL.Standard(company, isWindows);
                            if (!result.Success) throw new Exception(result.Error);
                            if (result.ResultObject != null) lstUserStandard = (List<User>)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    List<User> lstUserMethod = [];
                    result = UserBLL.Insert(user, lstUserStandard, company, isWindows);

                    #region ..:: Assert ::..

                        #region ..:: Method ::..
                    
                            Assert.True(result.Success);

                            if (result.ResultObject != null) lstUserMethod = (List<User>)result.ResultObject;

                            bool bExist = false;
                            foreach(User use in lstUserMethod)
                            { 
                                if ((((user.Identifier == use.Identifier)) && (user.Name == use.Name)) && (user.Password == use.Password)) 
                                    bExist = true; 
                            }

                            Assert.True(bExist);
                            Assert.Null(result.Error);

                        #endregion

                        #region ..:: Select ::..

                            List<User> lstUserSelect = [];
                            result = UserBLL.Select(company, isWindows);

                            Assert.True(result.Success);
                    
                            if (result.ResultObject != null) lstUserSelect = (List<User>)result.ResultObject;

                            bExist = false;
                            foreach(User use in lstUserSelect)
                            { 

                                if ((((user.Identifier == use.Identifier)) && (user.Name == use.Name)) && (user.Password == use.Password)) 
                                    bExist = true; 
                            }

                            Assert.True(bExist);
                            Assert.Null(result.Error);

                        #endregion

                    #endregion
                }

            #endregion

            #region ..:: Update ::..

                public static IEnumerable<object[]> UserUpdate =>
                [
                    [ new User { Identifier = "11111111111", Name = " TESTE ALTERACAO", Password = "123" }],
                    [ new User { Identifier = "11111111111", Name = "TESTE ALTERACAO ", Password = "123" }],
                    [ new User { Identifier = "11111111111", Name = " TESTE ALTERACAO ", Password = "123" }],
                    [ new User { Identifier = "11111111111", Name = "TESTE ALTERAÇÃO", Password = "123" }],
                    [ new User { Identifier = "11111111111", Name = "teste alteracao", Password = "123" }],
                    [ new User { Identifier = "11111111111", Name = "TESTE ALTERACAO", Password = "123" }],
                    [ new User { Identifier = "11111111111", Name = "TESTE ALTERACAO", Password = " 123" }],
                    [ new User { Identifier = "11111111111", Name = "TESTE ALTERACAO", Password = "123 " }],
                    [ new User { Identifier = "11111111111", Name = "TESTE ALTERACAO", Password = " 123 " }]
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
                    result = UserBLL.Update(null, null, null, null, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: Empresa não fornecida.", result.Error);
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
                    result = UserBLL.Update(null, null, null, new(), isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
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
                    result = UserBLL.Update(null, null, null, new() { Identifier = null }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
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
                    result = UserBLL.Update(null, null, null, new() { Identifier = "" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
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
                    result = UserBLL.Update(null, null, null, new() { Identifier = " " }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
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
                    result = UserBLL.Update(null, null, null, new() { Identifier = "000000000000" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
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
                    result = UserBLL.Update(null, null, null, new() { Identifier = "06829965641" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: CPF da empresa inválido.", result.Error);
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
                    result = UserBLL.Update(null, null, null, new() { Identifier = "51000811000124" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: CNPJ da empresa inválido.", result.Error);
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
                    result = UserBLL.Update(null, null, null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: Usuário não fornecido.", result.Error);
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
                    result = UserBLL.Update(null, new(), null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: Lista de usuários não fornecida.", result.Error);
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
                    result = UserBLL.Update(null, new(), [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: CPF não fornecido.", result.Error);
                }

                // Identifier null
                [Fact]
                public void Update_IdentifierNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Update(new(), new() { Identifier = null }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: CPF não fornecido.", result.Error);
                }

                // Identifier empty
                [Fact]
                public void Update_IdentifierEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Update(new(), new() { Identifier = "" }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: CPF não fornecido.", result.Error);
                }

                // Identifier space
                [Fact]
                public void Update_IdentifierSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Update(new(), new() { Identifier = " " }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: CPF não fornecido.", result.Error);
                }

                // Identifier digits other than 11
                [Fact]
                public void Update_IdentifierDigitsOtherThan11_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Update(new(), new() { Identifier = "000000000000" }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: CPF inválido.", result.Error);
                }

                // Identifier invalid
                [Fact]
                public void Update_IdentifierInvalid_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Update(new(), new() { Identifier = "06829965641" }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: CPF inválido.", result.Error);
                }

                // Name null
                [Fact]
                public void Update_NameNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Update(new(), new() { Identifier = "00000000000", Name = null }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: Nome não fornecido.", result.Error);
                }

                // Name empty
                [Fact]
                public void Update_NameEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Update(new(), new() { Identifier = "00000000000", Name = "" }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: Nome não fornecido.", result.Error);
                }

                // Name space
                [Fact]
                public void Update_NameSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Update(new(), new() { Identifier = "00000000000", Name = " " }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: Nome não fornecido.", result.Error);
                }

                // Password null
                [Fact]
                public void Update_PasswordNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Update(new(), new() { Identifier = "00000000000", Name = "TESTE ALTERACAO", Password = null }, [], company, 
                        isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: Senha não fornecida.", result.Error);
                }

                // Password empty
                [Fact]
                public void Update_PasswordEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Update(new(), new() { Identifier = "00000000000", Name = "TESTE ALTERACAO", Password = "" }, [], company, 
                        isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: Senha não fornecida.", result.Error);
                }

                // Password space
                [Fact]
                public void Update_PasswordSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Update(new(), new() { Identifier = "00000000000", Name = "TESTE ALTERACAO", Password = " " }, [], company, 
                        isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: Senha não fornecida.", result.Error);
                }

                // UserOld null
                [Fact]
                public void Update_UserOldNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Update(null, new() { Identifier = "00000000000", Name = "TESTE ALTERACAO", Password = "123" }, [], company,
                        isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: Usuário antigo não fornecido.", result.Error);
                }

                // UserOld new
                [Fact]
                public void Update_Old_New_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Update(new(), new() { Identifier = "00000000000", Name = "TESTE ALTERACAO", Password = "123" }, [], company,
                        isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: CPF antigo não fornecido.", result.Error);
                }

                // UserOld identifier null
                [Fact]
                public void Update_IdentifierOldNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Update(new() { Identifier = null }, new() { Identifier = "00000000000", Name = "TESTE ALTERACAO", 
                        Password = "123" }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: CPF antigo não fornecido.", result.Error);
                }

                // UserOld identifier empty
                [Fact]
                public void Update_IdentifierOldEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Update(new() { Identifier = "" }, new() { Identifier = "00000000000", Name = "TESTE ALTERACAO", Password = "123" }, 
                        [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: CPF antigo não fornecido.", result.Error);
                }

                // UserOld identifier space
                [Fact]
                public void Update_IdentifierOldSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Update(new() { Identifier = " " }, new() { Identifier = "00000000000", Name = "TESTE ALTERACAO",
                        Password = "123" }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: CPF antigo não fornecido.", result.Error);
                }

                // UserOld identifier digits other than 11
                [Fact]
                public void Update_IdentifierOldDigitsOtherThan11_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Update(new() { Identifier = "000000000000" }, new() { Identifier = "00000000000", Name = "TESTE ALTERACAO", 
                        Password = "123" }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: CPF antigo inválido.", result.Error);
                }

                // UserOld identifier invalid
                [Fact]
                public void Update_IdentifierOldInvalid_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Update(new() { Identifier = "06829965641" }, new() { Identifier = "00000000000", Name = "TESTE ALTERACAO", 
                        Password = "123" }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: CPF antigo inválido.", result.Error);
                }

                // Update - Does not exist
                [Fact]
                public void Update_DoesNotExist_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        #region ..:: Get the User ::..

                            List<User> lstUserStandard = [];

                            result = UserBLL.Standard(company, isWindows);
                            if (!result.Success) throw new Exception(result.Error);
                            if (result.ResultObject != null) lstUserStandard = (List<User>)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = UserBLL.Update(new() { Identifier = "11111111111" }, new() { Identifier = "11111111111", Name = "TESTE ALT", 
                        Password = "123" }, lstUserStandard, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar o usuário. Motivo: Usuário não encontrado!!!", result.Error);
                }

                // Update - Exists
                [Theory]
                [MemberData(nameof(UserUpdate))]
                public void Update_Exists_BLL(User user)
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        #region ..:: Get the User ::..

                            List<User> lstUserStandard = [];

                            result = UserBLL.Standard(company, isWindows);
                            if (!result.Success) throw new Exception(result.Error);
                            if (result.ResultObject != null) lstUserStandard = (List<User>)result.ResultObject;

                            result = UserBLL.Insert(new() { Identifier = "11111111111", Name = "TESTE ALTERACAO", Password = "123" }, lstUserStandard, 
                                company, isWindows);

                            if (!result.Success) throw new Exception(result.Error);

                        #endregion

                        string sNameNew = string.Empty;
                        string sPasswordNew = string.Empty;
                        if (user.Name == " TESTE ALTERACAO")
                        {
                            sNameNew = " TESTE";
                            sPasswordNew = " 123";
                        }
                        else if (user.Name == "TESTE ALTERACAO ")
                        {
                            sNameNew = "TESTE ";
                            sPasswordNew = "123 ";
                        }
                        else if (user.Name == " TESTE ALTERACAO ")
                        {
                            sNameNew = " TESTE ";
                            sPasswordNew = " 123 ";
                        }
                        else if (user.Name == "TESTE ALTERAÇÃO")
                        {
                            sNameNew = "TESTE";
                            sPasswordNew = "123";
                        }
                        else if (user.Name == "teste alteracao")
                        {
                            sNameNew = "teste";
                            sPasswordNew = "123";
                        }
                        else if (user.Name == "TESTE ALTERACAO")
                        {
                            sNameNew = "TESTE";
                            sPasswordNew = "123";
                        }       

                    #endregion

                    // Act
                    List<User> lstUserMethod = [];
                    result = UserBLL.Update(user, new() { Identifier = user.Identifier, Name = sNameNew, Password = sPasswordNew }, lstUserStandard, 
                        company, isWindows);

                    #region ..:: Assert ::..

                        #region ..:: Method ::..
                    
                            Assert.True(result.Success);

                            if (result.ResultObject != null) lstUserMethod = (List<User>)result.ResultObject;

                            user.Password ??= "";

                            bool bExist = false;
                            foreach(User use in lstUserMethod)
                            { 
                                if ((((user.Identifier == use.Identifier)) && 
                                    (Functions.RemoveSpecialCharacter(sNameNew.Trim().ToUpper()) == use.Name)) &&
                                        (user.Password.Trim() == use.Password)) bExist = true;
                            }

                            Assert.True(bExist);
                            Assert.Null(result.Error);

                        #endregion

                        #region ..:: Select ::..

                            List<User> lstUserSelect = [];
                            result = UserBLL.Select(company, isWindows);

                            Assert.True(result.Success);
                    
                            if (result.ResultObject != null) lstUserSelect = (List<User>)result.ResultObject;

                            bExist = false;
                            foreach(User use in lstUserSelect)
                            { 
                                if ((((user.Identifier == use.Identifier)) && 
                                    (Functions.RemoveSpecialCharacter(sNameNew.Trim().ToUpper()) == use.Name)) &&
                                        (user.Password.Trim() == use.Password)) bExist = true;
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
